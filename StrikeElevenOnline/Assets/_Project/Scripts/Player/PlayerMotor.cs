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
        private float _currentYawDeg;
        private float _currentBankRoll;
        private float _prevYawDeg;
        private bool _isSprintingNow;
        private bool _updateFacingRequested = true;
        private bool _jockeyRequested;
        private bool _jockeyFaceTargetEnabled;
        private Vector3 _jockeyFaceTarget;
        private float _jockeySpeedMult = 0.72f;

        public Vector3 HorizontalVelocity => _rb != null ? new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z) : Vector3.zero;
        public float StaminaNormalized => _stats != null && _stats.MaxStamina > 0f ? _stamina / _stats.MaxStamina : 1f;
        public float SpeedNormalized => _stats != null && _stats.SprintSpeed > 0.1f ? Mathf.Clamp01(HorizontalVelocity.magnitude / _stats.SprintSpeed) : 0f;
        public float TurnBankingDeg => _currentBankRoll;
        public bool IsSprinting => _isSprintingNow;
        public bool IsJockeying => _jockeyRequested;
        public bool IsExhausted => _isExhausted;
        public bool IsTackling => _tackleTimer > 0f;
        public bool IsDiving => _diveAnimTimer > 0f;
        public bool IsStunned => _stunTimer > 0f;
        public bool CanTackle => _tackleCooldownTimer <= 0f && _tackleTimer <= 0f && _stunTimer <= 0f;

        private void Awake()
        {
            EnsureBodyConfigured();
            _currentYawDeg = transform.eulerAngles.y;
            _prevYawDeg = _currentYawDeg;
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
                            | RigidbodyConstraints.FreezeRotation;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
            _rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
            if (Application.isPlaying && !_rb.isKinematic)
            {
                _rb.angularVelocity = Vector3.zero;
            }
        }

        public void Configure(PlayerStatsSO stats, Transform visualRoot)
        {
            EnsureBodyConfigured();
            _stats = stats;
            _visualRoot = visualRoot;
            _stamina = _stats != null ? _stats.MaxStamina : 100f;
            _isExhausted = false;
        }

        public void SetMoveInput(Vector3 worldDir, bool sprint, bool hasBall, bool updateFacing = true)
        {
            worldDir.y = 0f;
            _desiredDir = worldDir.sqrMagnitude > 1f ? worldDir.normalized : worldDir;
            _sprintRequested = sprint;
            _hasBallCarryPenalty = hasBall;
            _updateFacingRequested = updateFacing;
        }

        public void SetJockey(bool jockeying, Vector3 faceTargetPos, float speedMultiplier = 0.72f, bool faceTarget = false)
        {
            _jockeyRequested = jockeying;
            _jockeyFaceTarget = faceTargetPos;
            _jockeyFaceTargetEnabled = faceTarget;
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
            _currentYawDeg = Mathf.Atan2(_tackleDir.x, _tackleDir.z) * Mathf.Rad2Deg;
            _prevYawDeg = _currentYawDeg;
            _rb.angularVelocity = Vector3.zero;
            _rb.rotation = Quaternion.Euler(0f, _currentYawDeg, 0f);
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
            transform.SetPositionAndRotation(clamped, worldRot);
            if (Application.isPlaying && _rb != null)
            {
                _rb.position = clamped;
                _rb.rotation = worldRot;
                if (!_rb.isKinematic)
                {
                    _rb.linearVelocity = Vector3.zero;
                    _rb.angularVelocity = Vector3.zero;
                }
            }
            _currentMoveVel = Vector3.zero;
            _desiredDir = Vector3.zero;
            _tackleTimer = 0f;
            _tackleCooldownTimer = 0f;
            _stunTimer = 0f;
            _diveAnimTimer = 0f;
            _jockeyRequested = false;
            _jockeyFaceTargetEnabled = false;
            _updateFacingRequested = true;
            _isSprintingNow = false;
            _isExhausted = false;
            _currentYawDeg = worldRot.eulerAngles.y;
            _currentBankRoll = 0f;
            _prevYawDeg = _currentYawDeg;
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
            _rb.angularVelocity = Vector3.zero;

            if (_tackleCooldownTimer > 0f) _tackleCooldownTimer = Mathf.Max(0f, _tackleCooldownTimer - dt);
            if (_diveAnimTimer > 0f) _diveAnimTimer = Mathf.Max(0f, _diveAnimTimer - dt);

            if (_stunTimer > 0f)
            {
                _stunTimer = Mathf.Max(0f, _stunTimer - dt);
                _rb.linearVelocity = Vector3.Lerp(_rb.linearVelocity, Vector3.zero, dt * 12f);
                _rb.rotation = Quaternion.Euler(0f, _currentYawDeg, 0f);
                return;
            }

            if (_tackleTimer > 0f)
            {
                _tackleTimer = Mathf.Max(0f, _tackleTimer - dt);
                float fade = Mathf.Lerp(0.45f, 1f, _tackleTimer / Mathf.Max(0.01f, _stats.TackleDuration));
                _rb.linearVelocity = _tackleDir * (_stats.TackleSpeed * fade);
                _rb.rotation = Quaternion.Euler(0f, _currentYawDeg, 0f);
                return;
            }

            UpdateStamina(dt);

            bool isSprinting = _sprintRequested && !_jockeyRequested && !_isExhausted && _desiredDir.sqrMagnitude > 0.05f;
            _isSprintingNow = isSprinting;
            float maxSpeed = isSprinting ? _stats.SprintSpeed : _stats.MoveSpeed;
            if (_jockeyRequested) maxSpeed *= _jockeySpeedMult;
            if (_hasBallCarryPenalty) maxSpeed *= _stats.CarrySpeedMultiplier;

            Vector3 targetVel = _desiredDir * maxSpeed;
            bool accelerating = targetVel.sqrMagnitude > _currentMoveVel.sqrMagnitude;
            float baseRate = accelerating ? _stats.Acceleration : _stats.Deceleration;
            // Smooth S-curve acceleration blend (crisp launch + silky settle)
            float blend = 1f - Mathf.Exp(-(baseRate * 0.28f) * dt);
            _currentMoveVel = Vector3.Lerp(_currentMoveVel, targetVel, blend);
            _currentMoveVel = Vector3.MoveTowards(_currentMoveVel, targetVel, baseRate * 0.35f * dt);
            _rb.linearVelocity = _currentMoveVel;

            Vector3 lookDir = Vector3.zero;
            if (_updateFacingRequested && _desiredDir.sqrMagnitude > 0.04f)
            {
                lookDir = _desiredDir.normalized;
            }
            else if (_jockeyRequested && _jockeyFaceTargetEnabled)
            {
                Vector3 toFace = _jockeyFaceTarget - _rb.position;
                toFace.y = 0f;
                if (toFace.sqrMagnitude > 0.04f) lookDir = toFace.normalized;
            }

            if (lookDir.sqrMagnitude > 0.04f)
            {
                float targetYaw = Mathf.Atan2(lookDir.x, lookDir.z) * Mathf.Rad2Deg;
                _currentYawDeg = Mathf.MoveTowardsAngle(_currentYawDeg, targetYaw, _stats.TurnSpeedDeg * dt);
            }

            _rb.rotation = Quaternion.Euler(0f, _currentYawDeg, 0f);

            float yawRate = Mathf.DeltaAngle(_prevYawDeg, _currentYawDeg) / Mathf.Max(0.005f, dt);
            _prevYawDeg = _currentYawDeg;
            float speedN = SpeedNormalized;
            float desiredBank = speedN < 0.05f ? 0f : Mathf.Clamp(-yawRate * 0.045f * speedN, -14f, 14f);
            _currentBankRoll = Mathf.Lerp(_currentBankRoll, desiredBank, dt * 10f);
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

            float freq = Mathf.Lerp(0.9f, 3.3f, speedN);
            _gaitPhase += Time.deltaTime * freq * Mathf.PI * 2f;
            float bobAmp = Mathf.Lerp(0.015f, 0.075f, speedN);
            float bobY = Mathf.Abs(Mathf.Sin(_gaitPhase)) * bobAmp;

            float leanPitch = speedN * (_isSprintingNow ? 12f : 7.5f);
            float swayRoll = Mathf.Sin(_gaitPhase) * Mathf.Lerp(0.3f, 2.2f, speedN) + _currentBankRoll;

            _visualRoot.localPosition = Vector3.Lerp(
                _visualRoot.localPosition,
                new Vector3(0f, bobY, 0f),
                Time.deltaTime * 16f);

            _visualRoot.localRotation = Quaternion.Slerp(
                _visualRoot.localRotation,
                Quaternion.Euler(leanPitch, 0f, swayRoll),
                Time.deltaTime * 14f);
        }
    }
}
