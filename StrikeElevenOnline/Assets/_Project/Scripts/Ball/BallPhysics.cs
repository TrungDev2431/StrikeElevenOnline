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
        private Vector3 _lastValidPitchPos;

        public PlayerAgent CurrentOwner { get; private set; }
        public PlayerAgent LastKicker { get; private set; }
        public PlayerAgent IntendedReceiver { get; private set; }
        public Rigidbody Body => _rb != null ? _rb : (_rb = GetComponent<Rigidbody>());
        public BallPhysicsConfigSO Config => _config;
        public bool HasOwner => CurrentOwner != null;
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

            if (CurrentOwner != null)
            {
                ApplySoftSpringDribble();
                _rb.linearDamping = _config.GroundDamping;
            }
            else
            {
                _rb.linearDamping = IsAirborne ? _config.AirDamping : _config.GroundDamping;
                ApplyMagnusForce();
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

        private void ApplySoftSpringDribble()
        {
            if (CurrentOwner == null) return;

            Vector3 forward = CurrentOwner.transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.001f) forward = Vector3.right;
            forward.Normalize();

            float ballY = CurrentOwner.IsHoldingBallInHands ? 1.05f : _config.Radius + 0.02f;
            float offset = CurrentOwner.IsHoldingBallInHands ? 0.55f : _config.DribbleOffsetForward;

            Vector3 anchor = CurrentOwner.transform.position + forward * offset;
            anchor.y = ballY;

            Vector3 toAnchor = anchor - _rb.position;
            if (toAnchor.magnitude > _config.DribbleMaxStretch)
            {
                ReleaseOwner(0.05f);
                return;
            }

            _rb.WakeUp();
            Vector3 targetVel = CurrentOwner.Motor.HorizontalVelocity;
            Vector3 springAccel = (toAnchor * _config.DribbleSpringStiffness)
                                - ((_rb.linearVelocity - targetVel) * _config.DribbleSpringDamping);

            if (!CurrentOwner.IsHoldingBallInHands)
            {
                springAccel.y = (ballY - _rb.position.y) * 45f - _rb.linearVelocity.y * 8f;
            }

            _rb.AddForce(springAccel, ForceMode.Acceleration);

            if (!CurrentOwner.IsHoldingBallInHands && _rb.linearVelocity.sqrMagnitude > 0.1f)
            {
                Vector3 rollAxis = Vector3.Cross(Vector3.up, _rb.linearVelocity);
                _rb.angularVelocity = rollAxis / Mathf.Max(0.08f, _config.Radius);
            }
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
                if (_rb != null)
                {
                    _rb.WakeUp();
                    _rb.angularVelocity = Vector3.zero;
                }
                if (immunityOverride >= 0f)
                {
                    _kickImmunityTimer = immunityOverride;
                }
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
            LastKicker = kicker;
            IntendedReceiver = intendedReceiver;
            _kickImmunityTimer = _config != null ? _config.KickImmunitySeconds : 0.25f;

            if (kicker != null && initialVelocity.sqrMagnitude > 0.01f)
            {
                Vector3 dir = new Vector3(initialVelocity.x, 0f, initialVelocity.z).normalized;
                Vector3 startPos = _rb.position;
                if (Vector3.Distance(startPos, kicker.transform.position) < 0.7f)
                {
                    startPos = kicker.transform.position + dir * 0.75f;
                    startPos.y = Mathf.Max(startPos.y, _config != null ? _config.Radius + 0.05f : 0.25f);
                    _rb.position = startPos;
                }
            }

            float maxSpeed = _config != null ? _config.MaxSpeed : 32f;
            float maxSpin = _config != null ? _config.MaxSpinRadPerSec : 28f;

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
            _kickImmunityTimer = 0f;
            _outOfBoundsTimer = 0f;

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
            _trail.emitting = !HasOwner && _rb.linearVelocity.magnitude >= _config.TrailMinSpeed;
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
