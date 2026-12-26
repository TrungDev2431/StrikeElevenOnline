using StrikeEleven.Config;
using UnityEngine;

namespace StrikeEleven.Player
{
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
    public class PlayerMotor : MonoBehaviour
    {
        [SerializeField] private PlayerStatsSO _stats;
        [SerializeField] private Transform _visualRoot;

        private Rigidbody _rb;
        private Vector3 _currentMoveVel;
        private Vector3 _desiredDir;
        private bool _sprintRequested;
        private bool _hasBallCarryPenalty;

        private float _stamina;
        private bool _isExhausted;

        private float _tackleTimer;
        private float _tackleCooldownTimer;
        private Vector3 _tackleDir;
        private float _stunTimer;
        private float _diveAnimTimer;
        private float _gaitPhase;
        private bool _jockeyRequested;
        private Vector3 _jockeyFaceTarget;
        private float _jockeySpeedMult = 0.72f;

        public Vector3 HorizontalVelocity => _rb != null ? new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z) : Vector3.zero;
        public float StaminaNormalized => _stats != null && _stats.MaxStamina > 0f ? _stamina / _stats.MaxStamina : 1f;
        public bool IsExhausted => _isExhausted;
        public bool IsTackling => _tackleTimer > 0f;
        public bool IsDiving => _diveAnimTimer > 0f;
        public bool IsStunned => _stunTimer > 0f;
        public bool CanTackle => _tackleCooldownTimer <= 0f && _tackleTimer <= 0f && _stunTimer <= 0f;

        private void Awake()
        {
            EnsureBodyConfigured();
            if (_stats != null)
            {
                _stamina = _stats.MaxStamina;
            }
        }

        private void EnsureBodyConfigured()
        {
            if (_rb == null) _rb = GetComponent<Rigidbody>();
            if (_rb == null) return;

            _rb.useGravity = false;
            _rb.constraints = RigidbodyConstraints.FreezePositionY
                            | RigidbodyConstraints.FreezeRotationX
                            | RigidbodyConstraints.FreezeRotationZ;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
            _rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        }

        public void Configure(PlayerStatsSO stats, Transform visualRoot)
        {
            EnsureBodyConfigured();
            _stats = stats;
            _visualRoot = visualRoot;
            _stamina = _stats != null ? _stats.MaxStamina : 100f;
            _isExhausted = false;
        }

        public void SetMoveInput(Vector3 worldDir, bool sprint, bool hasBall)
        {
            worldDir.y = 0f;
            _desiredDir = worldDir.sqrMagnitude > 1f ? worldDir.normalized : worldDir;
            _sprintRequested = sprint;
            _hasBallCarryPenalty = hasBall;
        }

        public void SetJockey(bool jockeying, Vector3 faceTargetPos, float speedMultiplier = 0.72f)
        {
            _jockeyRequested = jockeying;
            _jockeyFaceTarget = faceTargetPos;
            _jockeySpeedMult = Mathf.Clamp(speedMultiplier, 0.35f, 1f);
        }

        public void StepStamina(float dt)
        {
            if (_stats == null) return;
            UpdateStamina(dt);
        }

        public bool TryStartTackle(Vector3 direction)
        {
            if (!CanTackle || _stats == null) return false;
            EnsureBodyConfigured();

            direction.y = 0f;
            if (direction.sqrMagnitude < 0.01f) direction = transform.forward;
            _tackleDir = direction.normalized;
            _tackleTimer = _stats.TackleDuration;
            _tackleCooldownTimer = _stats.TackleCooldown;
            _rb.MoveRotation(Quaternion.LookRotation(_tackleDir, Vector3.up));
            return true;
        }

        public void ApplyStun(float duration)
        {
            _stunTimer = Mathf.Max(_stunTimer, duration);
            _tackleTimer = 0f;
            _currentMoveVel = Vector3.zero;
        }

        public void ApplyDiveImpulse(Vector3 lateralDir, float speed)
        {
            EnsureBodyConfigured();
            lateralDir.y = 0f;
            if (lateralDir.sqrMagnitude < 0.001f) return;
            _diveAnimTimer = 0.45f;
            _rb.WakeUp();
            _rb.linearVelocity = lateralDir.normalized * speed;
            _currentMoveVel = _rb.linearVelocity;
        }

        public void ResetMotor(Vector3 worldPos, Quaternion worldRot)
        {
            EnsureBodyConfigured();
            Vector3 clamped = new Vector3(worldPos.x, 0f, worldPos.z);
            if (_rb != null)
            {
                _rb.position = clamped;
                _rb.linearVelocity = Vector3.zero;
                _rb.angularVelocity = Vector3.zero;
            }
            transform.SetPositionAndRotation(clamped, worldRot);
            _currentMoveVel = Vector3.zero;
            _desiredDir = Vector3.zero;
            _tackleTimer = 0f;
            _tackleCooldownTimer = 0f;
            _stunTimer = 0f;
            _diveAnimTimer = 0f;
            _jockeyRequested = false;
            _isExhausted = false;
            _stamina = _stats != null ? _stats.MaxStamina : 100f;

            if (_visualRoot != null)
            {
                _visualRoot.localPosition = Vector3.zero;
                _visualRoot.localRotation = Quaternion.identity;
            }
        }

        public void SetKinematicProxy(bool isProxy)
        {
            EnsureBodyConfigured();
            if (_rb != null) _rb.isKinematic = isProxy;
        }

        private void FixedUpdate()
        {
            if (_stats == null || _rb == null || _rb.isKinematic) return;
            float dt = Time.fixedDeltaTime;

            if (_tackleCooldownTimer > 0f) _tackleCooldownTimer = Mathf.Max(0f, _tackleCooldownTimer - dt);
            if (_diveAnimTimer > 0f) _diveAnimTimer = Mathf.Max(0f, _diveAnimTimer - dt);

            if (_stunTimer > 0f)
            {
                _stunTimer = Mathf.Max(0f, _stunTimer - dt);
                _rb.linearVelocity = Vector3.Lerp(_rb.linearVelocity, Vector3.zero, dt * 12f);
                return;
            }

            if (_tackleTimer > 0f)
            {
                _tackleTimer = Mathf.Max(0f, _tackleTimer - dt);
                float fade = Mathf.Lerp(0.45f, 1f, _tackleTimer / Mathf.Max(0.01f, _stats.TackleDuration));
                _rb.linearVelocity = _tackleDir * (_stats.TackleSpeed * fade);
                return;
            }

            UpdateStamina(dt);

            bool isSprinting = _sprintRequested && !_jockeyRequested && !_isExhausted && _desiredDir.sqrMagnitude > 0.05f;
            float maxSpeed = isSprinting ? _stats.SprintSpeed : _stats.MoveSpeed;
            if (_jockeyRequested) maxSpeed *= _jockeySpeedMult;
            if (_hasBallCarryPenalty) maxSpeed *= _stats.CarrySpeedMultiplier;

            Vector3 targetVel = _desiredDir * maxSpeed;
            float accel = targetVel.sqrMagnitude > _currentMoveVel.sqrMagnitude ? _stats.Acceleration : _stats.Deceleration;
            _currentMoveVel = Vector3.MoveTowards(_currentMoveVel, targetVel, accel * dt);
            _rb.linearVelocity = _currentMoveVel;

            Vector3 lookDir = _desiredDir;
            if (_jockeyRequested)
            {
                Vector3 toFace = _jockeyFaceTarget - _rb.position;
                toFace.y = 0f;
                if (toFace.sqrMagnitude > 0.04f) lookDir = toFace.normalized;
            }

            if (lookDir.sqrMagnitude > 0.02f)
            {
                Quaternion targetRot = Quaternion.LookRotation(lookDir, Vector3.up);
                Quaternion nextRot = Quaternion.RotateTowards(_rb.rotation, targetRot, _stats.TurnSpeedDeg * dt);
                _rb.MoveRotation(nextRot);
            }
        }

        private void UpdateStamina(float dt)
        {
            bool moving = _desiredDir.sqrMagnitude > 0.05f;
            if (_sprintRequested && moving && !_isExhausted)
            {
                _stamina = Mathf.Max(0f, _stamina - _stats.SprintDrainPerSec * dt);
                if (_stamina <= 0.1f) _isExhausted = true;
            }
            else
            {
                float regenScale = moving ? 0.55f : 1.0f;
                _stamina = Mathf.Min(_stats.MaxStamina, _stamina + _stats.RegenPerSec * regenScale * dt);
                if (_isExhausted && _stamina >= _stats.ExhaustedRecoverThreshold)
                {
                    _isExhausted = false;
                }
            }
        }

        private void LateUpdate()
        {
            UpdateProceduralMotion();
        }

        private void UpdateProceduralMotion()
        {
            if (_visualRoot == null || _stats == null) return;

            float speed = HorizontalVelocity.magnitude;
            float speedN = Mathf.Clamp01(speed / Mathf.Max(0.1f, _stats.SprintSpeed));

            if (_tackleTimer > 0f)
            {
                _visualRoot.localPosition = new Vector3(0f, -0.18f, 0f);
                _visualRoot.localRotation = Quaternion.Euler(28f, 0f, 0f);
                return;
            }

            if (_stunTimer > 0f)
            {
                _visualRoot.localPosition = Vector3.zero;
                _visualRoot.localRotation = Quaternion.Euler(-12f, 0f, Mathf.Sin(Time.time * 28f) * 8f);
                return;
            }

            float freq = Mathf.Lerp(0.8f, 3.1f, speedN);
            _gaitPhase += Time.deltaTime * freq * Mathf.PI * 2f;
            float bobAmp = Mathf.Lerp(0.02f, 0.085f, speedN);
            float bobY = Mathf.Abs(Mathf.Sin(_gaitPhase)) * bobAmp;

            float leanPitch = speedN * 9f;
            float swayRoll = Mathf.Sin(_gaitPhase) * Mathf.Lerp(0.5f, 3.5f, speedN);

            _visualRoot.localPosition = Vector3.Lerp(
                _visualRoot.localPosition,
                new Vector3(0f, bobY, 0f),
                Time.deltaTime * 14f);

            _visualRoot.localRotation = Quaternion.Slerp(
                _visualRoot.localRotation,
                Quaternion.Euler(leanPitch, 0f, swayRoll),
                Time.deltaTime * 12f);
        }
    }
}
