using System;
using StrikeEleven.Config;
using StrikeEleven.Core;
using StrikeEleven.Player;
using UnityEngine;

namespace StrikeEleven.Ball
{
    [RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
    public class BallPhysics : MonoBehaviour
    {
        [SerializeField] private BallPhysicsConfigSO _config;
        [SerializeField] private PitchConfigSO _pitch;
        [SerializeField] private Transform _groundShadowBlob;
        [SerializeField] private TrailRenderer _trail;

        private Rigidbody _rb;
        private SphereCollider _collider;
        private float _kickImmunityTimer;
        private float _outOfBoundsTimer;
        private float _dribbleTouchTimer;
        private float _knockOnTimer;
        private float _flightAge;
        private Collider _ignoredKickerCollider;
        private float _ignoredKickerTimer;
        private Vector3 _lastValidPitchPos;

        public PlayerAgent CurrentOwner { get; private set; }
        public PlayerAgent LastKicker { get; private set; }
        public PlayerAgent IntendedReceiver { get; private set; }
        public BallControlMode ControlMode { get; private set; } = BallControlMode.FreeBall;
        public KickType LastKickType { get; private set; } = KickType.GroundPass;
        public Rigidbody Body => _rb != null ? _rb : (_rb = GetComponent<Rigidbody>());
        public BallPhysicsConfigSO Config => _config;
        public bool HasOwner => CurrentOwner != null;
        public bool IsKnockOnActive => _knockOnTimer > 0f;
        public bool IsAirborne => transform.position.y > (_config != null ? _config.GroundCheckHeight : 0.3f);
        public Vector3 Position => transform.position;
        public Vector3 Velocity => Body != null ? Body.linearVelocity : Vector3.zero;
        public float KickImmunityRemaining => _kickImmunityTimer;

        public event Action<Vector3, KickType, float> OnBallKicked;
        public event Action<Vector3, float> OnPostHit;
        public event Action<Vector3> OnOutOfBoundsReset;
        public event Action<PlayerAgent, Vector3> OnKnockOnTriggered;

        private void Awake()
        {
            CacheComponents();
            ApplyPhysicsSettings();
            _lastValidPitchPos = transform.position;
        }

        private void OnDestroy()
        {
            RestoreIgnoredKickerCollision();
        }

        private void IgnoreKickerCollision(PlayerAgent kicker, float duration)
        {
            RestoreIgnoredKickerCollision();
            if (kicker == null || _collider == null) return;
            Collider kickerCol = kicker.GetComponent<Collider>();
            if (kickerCol == null) return;
            Physics.IgnoreCollision(_collider, kickerCol, true);
            _ignoredKickerCollider = kickerCol;
            _ignoredKickerTimer = duration;
        }

        private void RestoreIgnoredKickerCollision()
        {
            if (_collider != null && _ignoredKickerCollider != null)
            {
                Physics.IgnoreCollision(_collider, _ignoredKickerCollider, false);
            }
            _ignoredKickerCollider = null;
            _ignoredKickerTimer = 0f;
        }

        private void CacheComponents()
        {
            if (_rb == null) _rb = GetComponent<Rigidbody>();
            if (_collider == null) _collider = GetComponent<SphereCollider>();
        }

        public void Configure(
            BallPhysicsConfigSO config,
            PitchConfigSO pitch,
            Transform groundShadowBlob,
            TrailRenderer trail)
        {
            CacheComponents();
            _config = config;
            _pitch = pitch;
            _groundShadowBlob = groundShadowBlob;
            _trail = trail;
            ApplyPhysicsSettings();
        }

        public static Vector3 ComputeMagnusForce(float coefficient, Vector3 angularVelocity, Vector3 linearVelocity)
        {
            if (angularVelocity.sqrMagnitude < 0.5f || linearVelocity.sqrMagnitude < 4f)
            {
                return Vector3.zero;
            }
            return coefficient * Vector3.Cross(angularVelocity, linearVelocity);
        }

        private void ApplyPhysicsSettings()
        {
            if (_rb == null || _config == null) return;

            _rb.mass = _config.Mass;
            _rb.linearDamping = _config.GroundDamping;
            _rb.angularDamping = _config.AngularDamping;
            _rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
            _rb.maxAngularVelocity = _config.MaxSpinRadPerSec;
            _rb.useGravity = true;

            if (_collider != null)
            {
                _collider.radius = _config.Radius;
            }
        }

        public void SetKinematicProxy(bool isProxy)
        {
            CacheComponents();
            if (_rb != null) _rb.isKinematic = isProxy;
        }

        private void FixedUpdate()
        {
            if (_config == null || _rb == null || _rb.isKinematic) return;

            float dt = Time.fixedDeltaTime;
            if (_kickImmunityTimer > 0f)
            {
                _kickImmunityTimer = Mathf.Max(0f, _kickImmunityTimer - dt);
            }
            if (_knockOnTimer > 0f)
            {
                _knockOnTimer = Mathf.Max(0f, _knockOnTimer - dt);
            }
            if (_dribbleTouchTimer > 0f)
            {
                _dribbleTouchTimer = Mathf.Max(0f, _dribbleTouchTimer - dt);
            }
            if (_ignoredKickerTimer > 0f)
            {
                _ignoredKickerTimer -= dt;
                if (_ignoredKickerTimer <= 0f)
                {
                    RestoreIgnoredKickerCollision();
                }
            }

            if (CurrentOwner != null)
            {
                ApplyTouchBasedDribble(dt);
                _rb.linearDamping = ControlMode == BallControlMode.GkHands ? _config.GroundDamping : (_config.GroundDamping * 0.92f);
            }
            else
            {
                ControlMode = BallControlMode.FreeBall;
                _flightAge += dt;
                _rb.linearDamping = IsAirborne ? _config.AirDamping : _config.GroundDamping;
                ApplyMagnusForce();
                ApplyKnuckleballFlutter();
            }

            if (_rb.linearVelocity.sqrMagnitude > _config.MaxSpeed * _config.MaxSpeed)
            {
                _rb.linearVelocity = _rb.linearVelocity.normalized * _config.MaxSpeed;
            }

            HandleQuickOutMode(dt);
        }

        private void LateUpdate()
        {
            UpdateGroundShadow();
            UpdateTrail();
        }

        public void TriggerKnockOn(PlayerAgent owner, Vector3 direction)
        {
            if (owner == null || CurrentOwner != owner || owner.IsHoldingBallInHands) return;
            CacheComponents();
            if (_rb == null || _config == null) return;

            direction.y = 0f;
            if (direction.sqrMagnitude < 0.01f) direction = owner.transform.forward;
            direction.y = 0f;
            direction.Normalize();

            // Detach cleanly so Knock-On ball travels independently ahead of the player
            CurrentOwner = null;
            ControlMode = BallControlMode.FreeBall;
            LastKicker = owner;
            _kickImmunityTimer = 0.22f;
            _knockOnTimer = 0.55f;
            _dribbleTouchTimer = 0.42f;
            IgnoreKickerCollision(owner, 0.22f);

            float speed = Mathf.Max(owner.Motor != null ? owner.Motor.HorizontalVelocity.magnitude + 6.5f : 13.5f, 13.5f);
            Vector3 desiredVel = direction * speed;
            desiredVel.y = Mathf.Max(_rb.linearVelocity.y, 0.35f);
            _rb.WakeUp();
            _rb.linearVelocity = desiredVel;
            _rb.angularVelocity = Vector3.Cross(Vector3.up, desiredVel) / Mathf.Max(0.08f, _config.Radius);
            OnKnockOnTriggered?.Invoke(owner, direction);
        }

        private void ApplyTouchBasedDribble(float dt)
        {
            if (CurrentOwner == null) return;

            // Goalkeeper catches and holds ball in hands
            if (CurrentOwner.IsHoldingBallInHands)
            {
                ControlMode = BallControlMode.GkHands;
                Vector3 fwd = CurrentOwner.transform.forward;
                fwd.y = 0f;
                if (fwd.sqrMagnitude < 0.001f) fwd = Vector3.right;
                fwd.Normalize();
                Vector3 anchor = CurrentOwner.transform.position + fwd * 0.55f;
                anchor.y = 1.05f;
                Vector3 toAnchor = anchor - _rb.position;
                _rb.WakeUp();
                _rb.AddForce((toAnchor * 65f) - ((_rb.linearVelocity - CurrentOwner.Motor.HorizontalVelocity) * 11f), ForceMode.Acceleration);
                return;
            }

            // True free-ball touch dribbling: NO positional servo magnet!
            ControlMode = BallControlMode.TouchDribble;
            Vector3 ownerPos = CurrentOwner.transform.position;
            Vector3 diff = _rb.position - ownerPos;
            diff.y = 0f;
            float horizDist = diff.magnitude;

            float maxDetach = _config.SoftControlMaxDistance;
            if (horizDist > maxDetach || _rb.position.y > 0.95f)
            {
                ReleaseOwner(0.04f);
                return;
            }

            Vector3 ownerVel = CurrentOwner.Motor != null ? CurrentOwner.Motor.HorizontalVelocity : Vector3.zero;
            float ownerSpeed = ownerVel.magnitude;

            // Walk away from the ball -> genuinely leave it rolling freely behind!
            if (ownerSpeed > 0.45f && horizDist > 0.52f)
            {
                Vector3 moveDirCheck = ownerVel / ownerSpeed;
                if (Vector3.Dot(moveDirCheck, diff / horizDist) < -0.35f)
                {
                    ReleaseOwner(0.10f);
                    return;
                }
            }

            // When standing still, let natural turf friction roll the ball unless actively jockeying close
            if (ownerSpeed <= 0.35f)
            {
                if (CurrentOwner.Motor != null && CurrentOwner.Motor.IsJockeying && horizDist <= 0.85f)
                {
                    Vector3 flat = new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z);
                    Vector3 damped = Vector3.Lerp(flat, Vector3.zero, Mathf.Clamp01(dt * 6f));
                    _rb.linearVelocity = new Vector3(damped.x, _rb.linearVelocity.y, damped.z);
                }
                return;
            }

            // Between foot pushes, the ball rolls 100% freely under real PhysX friction & gravity!
            if (_dribbleTouchTimer > 0f || horizDist > 0.98f || _rb.position.y > 0.62f)
            {
                return;
            }

            _rb.WakeUp();
            Vector3 moveDir = ownerVel / ownerSpeed;
            bool isJockey = CurrentOwner.Motor != null && CurrentOwner.Motor.IsJockeying;
            bool isSprinting = CurrentOwner.Motor != null && CurrentOwner.Motor.IsSprinting;

            // Pure forward boot-push impulse along player's movement direction (no target position snapping)
            float pushSpeed = isJockey ? Mathf.Max(ownerSpeed * 1.06f, 3.2f)
                : isSprinting ? Mathf.Max(ownerSpeed * 1.26f + 2.1f, 9.2f)
                : Mathf.Max(ownerSpeed * 1.18f + 1.1f, 5.2f);
            Vector3 flatVel = new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z);
            Vector3 nextFlat = Vector3.Lerp(flatVel, moveDir * pushSpeed, isJockey ? 0.72f : 0.62f);

            _rb.linearVelocity = new Vector3(nextFlat.x, Mathf.Max(_rb.linearVelocity.y, 0.05f), nextFlat.z);
            if (_rb.linearVelocity.sqrMagnitude > 0.15f)
            {
                _rb.angularVelocity = Vector3.Cross(Vector3.up, _rb.linearVelocity) / Mathf.Max(0.08f, _config.Radius);
            }
            _dribbleTouchTimer = isSprinting ? 0.22f : (isJockey ? 0.20f : 0.26f);
        }

        private void ApplyKnuckleballFlutter()
        {
            if (LastKickType != KickType.PowerDriveFD || _config.PowerDriveKnuckleStrength <= 0.01f) return;
            float spd = _rb.linearVelocity.magnitude;
            if (spd < 24f) return;

            Vector3 side = Vector3.Cross(Vector3.up, _rb.linearVelocity).normalized;
            float flutter = Mathf.Sin(_flightAge * 19.5f) * _config.PowerDriveKnuckleStrength * Mathf.InverseLerp(24f, 40f, spd);
            _rb.AddForce(side * flutter, ForceMode.Force);
        }

        private void ApplyMagnusForce()
        {
            Vector3 magnusForce = ComputeMagnusForce(_config.MagnusCoefficient, _rb.angularVelocity, _rb.linearVelocity);
            if (magnusForce.sqrMagnitude <= 0.0001f) return;

            _rb.WakeUp();
            _rb.AddForce(magnusForce, ForceMode.Force);
        }

        private void HandleQuickOutMode(float dt)
        {
            if (_pitch == null) return;

            bool insidePitch = Mathf.Abs(transform.position.x) <= _pitch.HalfLength
                            && Mathf.Abs(transform.position.z) <= _pitch.HalfWidth;
            if (insidePitch)
            {
                _lastValidPitchPos = _pitch.ClampToPitch(transform.position, 1.2f);
                _lastValidPitchPos.y = _config.Radius + 0.05f;
                _outOfBoundsTimer = 0f;
                return;
            }

            if (_pitch.BoundsMode != PitchBoundsMode.QuickOutReset) return;

            bool withinGoalMouthZ = Mathf.Abs(transform.position.z) <= _pitch.GoalWidth * 0.5f;
            if (withinGoalMouthZ && transform.position.y <= _pitch.GoalHeight) return;

            _outOfBoundsTimer += dt;
            if (_outOfBoundsTimer >= _pitch.OutResetDelay)
            {
                _outOfBoundsTimer = 0f;
                ResetTo(_lastValidPitchPos);
                OnOutOfBoundsReset?.Invoke(_lastValidPitchPos);
            }
        }

        public bool CanBeClaimedBy(PlayerAgent agent)
        {
            if (agent == null || agent.Motor.IsStunned) return false;
            if (CurrentOwner == agent) return false;
            if (_kickImmunityTimer > 0f && LastKicker == agent) return false;
            if (CurrentOwner != null && CurrentOwner.IsHoldingBallInHands) return false;
            return true;
        }

        public void SetOwner(PlayerAgent agent, float immunityOverride = -1f)
        {
            CacheComponents();
            if (CurrentOwner != null && CurrentOwner != agent)
            {
                CurrentOwner.SetHoldingBallInHands(false);
            }

            CurrentOwner = agent;
            if (agent != null)
            {
                IntendedReceiver = null;
                ControlMode = agent.IsHoldingBallInHands ? BallControlMode.GkHands : BallControlMode.TouchDribble;
                _dribbleTouchTimer = 0.06f;
                _knockOnTimer = 0f;
                if (_rb != null)
                {
                    _rb.WakeUp();
                    if (agent.IsHoldingBallInHands)
                    {
                        _rb.angularVelocity = Vector3.zero;
                        _rb.linearVelocity = Vector3.zero;
                    }
                    else
                    {
                        // First-touch cushioning: preserve realistic momentum fraction instead of gluing dead!
                        float damp = agent.Motor != null && agent.Motor.IsJockeying
                            ? 0.12f
                            : (_config != null ? _config.FirstTouchDamping : 0.22f);
                        Vector3 incoming = _rb.linearVelocity;
                        Vector3 carry = agent.Motor != null ? agent.Motor.HorizontalVelocity : Vector3.zero;
                        Vector3 nextFlat = new Vector3(
                            incoming.x * damp + carry.x * (1f - damp),
                            0f,
                            incoming.z * damp + carry.z * (1f - damp));
                        if (carry.sqrMagnitude < 0.25f)
                        {
                            Vector3 toAgent = agent.transform.position - _rb.position;
                            toAgent.y = 0f;
                            bool movingIntoBody = toAgent.sqrMagnitude > 0.01f && Vector3.Dot(nextFlat, toAgent) > 0f;
                            float maxTrapSpeed = movingIntoBody ? 0.55f : 1.25f;
                            if (nextFlat.sqrMagnitude > maxTrapSpeed * maxTrapSpeed)
                            {
                                nextFlat = nextFlat.normalized * maxTrapSpeed;
                            }
                        }
                        _rb.linearVelocity = new Vector3(nextFlat.x, incoming.y * 0.45f, nextFlat.z);
                    }
                }
                if (immunityOverride >= 0f)
                {
                    _kickImmunityTimer = immunityOverride;
                }
            }
            else
            {
                ControlMode = BallControlMode.FreeBall;
            }
        }

        public void ReleaseOwner(float immunityDuration = -1f)
        {
            if (CurrentOwner != null)
            {
                CurrentOwner.SetHoldingBallInHands(false);
                LastKicker = CurrentOwner;
                CurrentOwner = null;
            }
            ControlMode = BallControlMode.FreeBall;
            _knockOnTimer = 0f;

            if (immunityDuration >= 0f)
            {
                _kickImmunityTimer = immunityDuration;
            }
        }

        public void Kick(
            PlayerAgent kicker,
            Vector3 initialVelocity,
            Vector3 angularSpinRadPerSec,
            KickType kickType,
            float power01,
            PlayerAgent intendedReceiver = null)
        {
            CacheComponents();
            if (kicker != null)
            {
                kicker.SetHoldingBallInHands(false);
            }

            CurrentOwner = null;
            ControlMode = BallControlMode.FreeBall;
            LastKickType = kickType;
            LastKicker = kicker;
            IntendedReceiver = intendedReceiver;
            _knockOnTimer = 0f;
            _flightAge = 0f;
            _kickImmunityTimer = _config != null ? _config.KickImmunitySeconds : 0.35f;

            // Ignore collision with kicker's own capsule so 360-degree & backward passes never ricochet back!
            IgnoreKickerCollision(kicker, 0.35f);

            if (kicker != null && initialVelocity.sqrMagnitude > 0.01f)
            {
                Vector3 flatVel = new Vector3(initialVelocity.x, 0f, initialVelocity.z);
                if (flatVel.sqrMagnitude > 0.01f)
                {
                    Vector3 dir = flatVel.normalized;
                    Vector3 startPos = _rb.position;
                    Vector3 diffFromKicker = startPos - kicker.transform.position;
                    diffFromKicker.y = 0f;
                    if (diffFromKicker.magnitude < 0.35f)
                    {
                        startPos = kicker.transform.position + dir * 0.48f;
                        startPos.y = Mathf.Max(startPos.y, _config != null ? _config.Radius + 0.04f : 0.25f);
                        _rb.position = startPos;
                        transform.position = startPos;
                    }
                }
            }

            float maxSpeed = _config != null ? _config.MaxSpeed : 44f;
            float maxSpin = _config != null ? _config.MaxSpinRadPerSec : 36f;

            Vector3 clampedVel = Vector3.ClampMagnitude(initialVelocity, maxSpeed);
            Vector3 finalSpin = angularSpinRadPerSec;
            if (finalSpin.sqrMagnitude < 0.01f && clampedVel.sqrMagnitude > 0.5f)
            {
                float radius = _config != null ? Mathf.Max(0.08f, _config.Radius) : 0.22f;
                finalSpin = Vector3.Cross(Vector3.up, clampedVel) / radius * 0.65f;
            }

            _rb.WakeUp();
            _rb.linearVelocity = clampedVel;
            _rb.angularVelocity = Vector3.ClampMagnitude(finalSpin, maxSpin);

            OnBallKicked?.Invoke(_rb.position, kickType, Mathf.Clamp01(power01));
        }

        public void ResetTo(Vector3 worldPosition)
        {
            CacheComponents();
            RestoreIgnoredKickerCollision();
            if (CurrentOwner != null)
            {
                CurrentOwner.SetHoldingBallInHands(false);
            }

            CurrentOwner = null;
            LastKicker = null;
            IntendedReceiver = null;
            ControlMode = BallControlMode.FreeBall;
            LastKickType = KickType.GroundPass;
            _kickImmunityTimer = 0f;
            _outOfBoundsTimer = 0f;
            _dribbleTouchTimer = 0f;
            _knockOnTimer = 0f;
            _flightAge = 0f;

            float y = _config != null ? _config.Radius + 0.02f : 0.24f;
            Vector3 target = new Vector3(worldPosition.x, Mathf.Max(y, worldPosition.y), worldPosition.z);

            if (_rb != null)
            {
                _rb.position = target;
                _rb.linearVelocity = Vector3.zero;
                _rb.angularVelocity = Vector3.zero;
                _rb.WakeUp();
            }
            transform.position = target;

            if (_trail != null) _trail.Clear();
        }

        private void UpdateGroundShadow()
        {
            if (_groundShadowBlob == null) return;

            float height = Mathf.Max(0f, transform.position.y - (_config != null ? _config.Radius : 0.22f));
            _groundShadowBlob.position = new Vector3(transform.position.x, 0.02f, transform.position.z);

            float scale = Mathf.Lerp(0.75f, 0.35f, Mathf.Clamp01(height / 4.5f));
            _groundShadowBlob.localScale = new Vector3(scale, 0.01f, scale);
        }

        private void UpdateTrail()
        {
            if (_trail == null || _config == null || _rb == null) return;
            bool emit = !HasOwner && _rb.linearVelocity.magnitude >= _config.TrailMinSpeed;
            _trail.emitting = emit;
            if (!emit) return;

            switch (LastKickType)
            {
                case KickType.PowerDriveFD:
                    _trail.startColor = new Color(1f, 0.32f, 0.08f, 0.96f);
                    _trail.endColor = new Color(1f, 0.85f, 0.22f, 0f);
                    _trail.startWidth = 0.36f;
                    _trail.time = 0.42f;
                    break;
                case KickType.FinesseShot:
                    _trail.startColor = new Color(0.16f, 0.95f, 1f, 0.94f);
                    _trail.endColor = new Color(1f, 0.84f, 0.28f, 0f);
                    _trail.startWidth = 0.30f;
                    _trail.time = 0.48f;
                    break;
                case KickType.LowDrivenDD:
                    _trail.startColor = new Color(1f, 0.86f, 0.24f, 0.92f);
                    _trail.endColor = new Color(1f, 1f, 1f, 0f);
                    _trail.startWidth = 0.24f;
                    _trail.time = 0.34f;
                    break;
                case KickType.PowerShot:
                    _trail.startColor = new Color(1f, 0.95f, 0.72f, 0.85f);
                    _trail.endColor = new Color(1f, 0.72f, 0.22f, 0f);
                    _trail.startWidth = 0.26f;
                    _trail.time = 0.34f;
                    break;
                default:
                    _trail.startColor = new Color(0.95f, 0.98f, 1f, 0.62f);
                    _trail.endColor = new Color(0.16f, 0.94f, 1f, 0f);
                    _trail.startWidth = 0.16f;
                    _trail.time = 0.24f;
                    break;
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.layer == LayerMask.NameToLayer("GoalNet"))
            {
                float impact = collision.relativeVelocity.magnitude;
                if (impact >= 6f)
                {
                    OnPostHit?.Invoke(collision.GetContact(0).point, Mathf.Clamp01(impact / 28f));
                }
            }
        }
    }
}
