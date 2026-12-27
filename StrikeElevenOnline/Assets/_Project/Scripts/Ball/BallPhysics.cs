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

        private void Awake()
        {
            CacheComponents();
            ApplyPhysicsSettings();
            _lastValidPitchPos = transform.position;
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

            _knockOnTimer = 0.55f;
            _dribbleTouchTimer = 0.42f;
            float speed = Mathf.Max(owner.Motor.HorizontalVelocity.magnitude + 4.8f, 11.2f);
            Vector3 desiredVel = direction * speed;
            desiredVel.y = Mathf.Max(_rb.linearVelocity.y, 0.35f);
            _rb.WakeUp();
            _rb.linearVelocity = desiredVel;
            _rb.angularVelocity = Vector3.Cross(Vector3.up, desiredVel) / Mathf.Max(0.08f, _config.Radius);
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

            // Outfield decoupled Touch-Based Dribbling (real free Rigidbody between strides!)
            ControlMode = BallControlMode.TouchDribble;
            Vector3 ownerPos = CurrentOwner.transform.position;
            Vector3 diff = _rb.position - ownerPos;
            diff.y = 0f;
            float horizDist = diff.magnitude;

            float maxDetach = IsKnockOnActive ? _config.KnockOnMaxDistance : _config.SoftControlMaxDistance;
            if (horizDist > maxDetach || _rb.position.y > 1.35f)
            {
                ReleaseOwner(0.06f);
                return;
            }

            Vector3 ownerVel = CurrentOwner.Motor.HorizontalVelocity;
            float ownerSpeed = ownerVel.magnitude;

            // Between foot touches, ball rolls freely under real PhysX gravity & friction!
            if (_dribbleTouchTimer > 0f || horizDist > 1.25f || _rb.position.y > 0.65f)
            {
                return;
            }

            _rb.WakeUp();
            if (ownerSpeed <= 0.35f)
            {
                // Natural foot settle when player stops moving
                Vector3 flat = new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z);
                Vector3 damped = Vector3.Lerp(flat, Vector3.zero, Mathf.Clamp01(dt * 12f + 0.35f));
                _rb.linearVelocity = new Vector3(damped.x, _rb.linearVelocity.y, damped.z);
                _dribbleTouchTimer = 0.08f;
                return;
            }

            Vector3 moveDir = ownerVel / ownerSpeed;
            Vector3 flatBallVel = new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z);
            bool sharpReversal = flatBallVel.sqrMagnitude > 12.25f && Vector3.Dot(flatBallVel.normalized, moveDir) < -0.25f;

            if (sharpReversal)
            {
                // Trap/cushion touch before pushing into opposite direction
                Vector3 cushioned = flatBallVel * 0.22f + moveDir * 2.2f;
                _rb.linearVelocity = new Vector3(cushioned.x, _rb.linearVelocity.y, cushioned.z);
                _dribbleTouchTimer = 0.16f;
                return;
            }

            bool isJockey = CurrentOwner.Motor.IsJockeying;
            bool isSprinting = CurrentOwner.Motor.IsSprinting;
            float leadDist = IsKnockOnActive ? _config.TouchLeadKnockOn
                : isJockey ? _config.TouchLeadJockey
                : isSprinting ? _config.TouchLeadSprint
                : _config.TouchLeadJog;
            float strideInterval = isSprinting ? Mathf.Max(0.18f, _config.TouchStrideInterval * 0.78f)
                : isJockey ? Mathf.Max(0.18f, _config.TouchStrideInterval * 0.85f)
                : _config.TouchStrideInterval;

            Vector3 desiredBallPos = ownerPos + moveDir * leadDist;
            Vector3 toTarget = desiredBallPos - _rb.position;
            toTarget.y = 0f;
            Vector3 touchVel = ownerVel + toTarget / Mathf.Max(0.14f, strideInterval * 1.15f);
            float maxTouchSpd = Mathf.Max(ownerSpeed + 4.5f, _config.MaxPassSpeed * 0.65f);
            touchVel = Vector3.ClampMagnitude(touchVel, maxTouchSpd);

            _rb.linearVelocity = new Vector3(touchVel.x, Mathf.Max(_rb.linearVelocity.y, 0.08f), touchVel.z);
            if (_rb.linearVelocity.sqrMagnitude > 0.15f)
            {
                _rb.angularVelocity = Vector3.Cross(Vector3.up, _rb.linearVelocity) / Mathf.Max(0.08f, _config.Radius);
            }
            _dribbleTouchTimer = strideInterval;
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
                            : (_config != null ? _config.FirstTouchDamping : 0.32f);
                        Vector3 incoming = _rb.linearVelocity;
                        Vector3 carry = agent.Motor != null ? agent.Motor.HorizontalVelocity : Vector3.zero;
                        _rb.linearVelocity = new Vector3(
                            incoming.x * damp + carry.x * (1f - damp),
                            incoming.y * 0.45f,
                            incoming.z * damp + carry.z * (1f - damp));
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
            _kickImmunityTimer = _config != null ? _config.KickImmunitySeconds : 0.22f;

            if (kicker != null && initialVelocity.sqrMagnitude > 0.01f)
            {
                Vector3 dir = new Vector3(initialVelocity.x, 0f, initialVelocity.z).normalized;
                Vector3 startPos = _rb.position;
                // Only nudge out if ball is overlapping right inside player's capsule (avoid jarring teleport!)
                if (Vector3.Distance(startPos, kicker.transform.position) < 0.45f)
                {
                    startPos = kicker.transform.position + dir * 0.62f;
                    startPos.y = Mathf.Max(startPos.y, _config != null ? _config.Radius + 0.04f : 0.25f);
                    _rb.position = startPos;
                }
            }

            float maxSpeed = _config != null ? _config.MaxSpeed : 44f;
            float maxSpin = _config != null ? _config.MaxSpinRadPerSec : 32f;

            _rb.WakeUp();
            _rb.linearVelocity = Vector3.ClampMagnitude(initialVelocity, maxSpeed);
            _rb.angularVelocity = Vector3.ClampMagnitude(angularSpinRadPerSec, maxSpin);

            OnBallKicked?.Invoke(_rb.position, kickType, Mathf.Clamp01(power01));
        }

        public void ResetTo(Vector3 worldPosition)
        {
            CacheComponents();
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
                    _trail.startColor = new Color(1f, 0.35f, 0.12f, 0.95f);
                    _trail.endColor = new Color(1f, 0.83f, 0.28f, 0f);
                    _trail.startWidth = 0.28f;
                    break;
                case KickType.FinesseShot:
                    _trail.startColor = new Color(0.16f, 0.94f, 1f, 0.90f);
                    _trail.endColor = new Color(1f, 0.83f, 0.28f, 0f);
                    _trail.startWidth = 0.24f;
                    break;
                case KickType.LowDrivenDD:
                    _trail.startColor = new Color(1f, 0.82f, 0.24f, 0.90f);
                    _trail.endColor = new Color(1f, 1f, 1f, 0f);
                    _trail.startWidth = 0.20f;
                    break;
                default:
                    _trail.startColor = new Color(0.95f, 0.98f, 1f, 0.65f);
                    _trail.endColor = new Color(0.16f, 0.94f, 1f, 0f);
                    _trail.startWidth = 0.18f;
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
