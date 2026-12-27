using StrikeEleven.Core;
using UnityEngine;

namespace StrikeEleven.Player
{
    public class ArticulatedPlayerAnimator : MonoBehaviour
    {
        [SerializeField] private PlayerAgent _agent;
        [SerializeField] private Transform _torsoPivot;
        [SerializeField] private Transform _headPivot;
        [SerializeField] private Transform _leftArmPivot;
        [SerializeField] private Transform _rightArmPivot;
        [SerializeField] private Transform _leftElbowPivot;
        [SerializeField] private Transform _rightElbowPivot;
        [SerializeField] private Transform _leftLegPivot;
        [SerializeField] private Transform _rightLegPivot;
        [SerializeField] private Transform _leftKneePivot;
        [SerializeField] private Transform _rightKneePivot;
        [SerializeField] private float _baseTorsoHeight = 1.00f;

        private float _phase;
        private float _idlePhase;
        private float _smoothedSpeedN;
        private float _kickTimer;
        private float _kickDuration = 0.26f;
        private KickType _kickType = KickType.GroundPass;
        private bool _isCelebrating;
        private bool _inCeremony;
        private bool _isChampion;
        private bool _isCaptain;
        private Vector3 _lastWorldPos;

        public Transform LeftKneePivot => _leftKneePivot;
        public Transform RightKneePivot => _rightKneePivot;
        public Transform LeftElbowPivot => _leftElbowPivot;
        public Transform RightElbowPivot => _rightElbowPivot;

        public void Configure(
            PlayerAgent agent,
            Transform torsoPivot,
            Transform headPivot,
            Transform leftArmPivot,
            Transform rightArmPivot,
            Transform leftLegPivot,
            Transform rightLegPivot)
        {
            Configure(agent, torsoPivot, headPivot, leftArmPivot, rightArmPivot, null, null, leftLegPivot, rightLegPivot, null, null, 1.05f);
        }

        public void Configure(
            PlayerAgent agent,
            Transform torsoPivot,
            Transform headPivot,
            Transform leftArmPivot,
            Transform rightArmPivot,
            Transform leftElbowPivot,
            Transform rightElbowPivot,
            Transform leftLegPivot,
            Transform rightLegPivot,
            Transform leftKneePivot,
            Transform rightKneePivot,
            float baseTorsoHeight = 1.00f)
        {
            _agent = agent;
            _torsoPivot = torsoPivot;
            _headPivot = headPivot;
            _leftArmPivot = leftArmPivot;
            _rightArmPivot = rightArmPivot;
            _leftElbowPivot = leftElbowPivot;
            _rightElbowPivot = rightElbowPivot;
            _leftLegPivot = leftLegPivot;
            _rightLegPivot = rightLegPivot;
            _leftKneePivot = leftKneePivot;
            _rightKneePivot = rightKneePivot;
            _baseTorsoHeight = baseTorsoHeight;
        }

        public void TriggerKickAnim()
        {
            TriggerKickAnim(KickType.GroundPass);
        }

        public void TriggerKickAnim(KickType type)
        {
            _kickType = type;
            _kickDuration = type == KickType.PowerDriveFD ? 0.34f
                : type == KickType.FinesseShot ? 0.30f
                : 0.24f;
            _kickTimer = _kickDuration;
        }

        public void SetCelebrating(bool celebrating)
        {
            _isCelebrating = celebrating;
        }

        public void SetTrophyCeremonyPose(bool active, bool isChampion, bool isCaptain)
        {
            _inCeremony = active;
            _isChampion = isChampion;
            _isCaptain = isCaptain;
            if (!active) _phase = 0f;
        }

        private void Awake()
        {
            if (_agent == null) _agent = GetComponent<PlayerAgent>();
            _lastWorldPos = transform.position;
        }

        private void LateUpdate()
        {
            if (_agent == null || _agent.Motor == null) return;

            float dt = Time.deltaTime;

            // Trophy Ceremony Pose (10F)
            if (_inCeremony)
            {
                AnimateCeremony(dt);
                return;
            }

            float speed = _agent.Motor.HorizontalVelocity.magnitude;
            if (speed < 0.05f && dt > 0.0001f)
            {
                Vector3 delta = transform.position - _lastWorldPos;
                delta.y = 0f;
                speed = delta.magnitude / dt;
            }
            _lastWorldPos = transform.position;

            float maxSpd = _agent.Stats != null ? Mathf.Max(0.1f, _agent.Stats.SprintSpeed) : 8.9f;
            float speedN = Mathf.Clamp01(speed / maxSpd);

            if (_kickTimer > 0f)
            {
                AnimateKick(dt);
                return;
            }

            if (_isCelebrating)
            {
                _phase += dt * 11f;
                float armRaise = -152f + Mathf.Sin(_phase) * 18f;
                SetEuler(_leftArmPivot, armRaise, 0f, 12f);
                SetEuler(_rightArmPivot, armRaise, 0f, -12f);
                SetPitch(_leftElbowPivot, -22f);
                SetPitch(_rightElbowPivot, -22f);
                float legHop = Mathf.Abs(Mathf.Sin(_phase * 0.6f));
                SetPitch(_leftLegPivot, -legHop * 16f);
                SetPitch(_rightLegPivot, -legHop * 16f);
                SetPitch(_leftKneePivot, legHop * 28f);
                SetPitch(_rightKneePivot, legHop * 28f);
                if (_torsoPivot != null)
                {
                    Vector3 lp = _torsoPivot.localPosition;
                    lp.y = _baseTorsoHeight + legHop * 0.16f;
                    _torsoPivot.localPosition = lp;
                }
                return;
            }

            if (_agent.Motor.IsDiving)
            {
                SetEuler(_leftArmPivot, -155f, 0f, 15f);
                SetEuler(_rightArmPivot, -155f, 0f, -15f);
                SetPitch(_leftElbowPivot, -10f);
                SetPitch(_rightElbowPivot, -10f);
                SetPitch(_leftLegPivot, 14f);
                SetPitch(_rightLegPivot, 18f);
                SetPitch(_leftKneePivot, 16f);
                SetPitch(_rightKneePivot, 22f);
                if (_torsoPivot != null)
                {
                    _torsoPivot.localRotation = Quaternion.Euler(0f, 0f, 65f);
                }
                return;
            }

            if (_agent.IsHoldingBallInHands)
            {
                SetPitch(_leftArmPivot, -68f);
                SetPitch(_rightArmPivot, -68f);
                SetPitch(_leftElbowPivot, -35f);
                SetPitch(_rightElbowPivot, -35f);
                SetPitch(_leftLegPivot, 0f);
                SetPitch(_rightLegPivot, 0f);
                SetPitch(_leftKneePivot, 10f);
                SetPitch(_rightKneePivot, 10f);
                ResetTorso(dt, 0f);
                return;
            }

            if (_agent.Motor.IsTackling)
            {
                SetPitch(_leftLegPivot, -68f);
                SetPitch(_leftKneePivot, 18f);
                SetPitch(_rightLegPivot, -20f);
                SetPitch(_rightKneePivot, 56f);
                SetPitch(_leftArmPivot, 28f);
                SetPitch(_rightArmPivot, -36f);
                SetPitch(_leftElbowPivot, -35f);
                SetPitch(_rightElbowPivot, -45f);
                SetEuler(_torsoPivot, 24f, 0f, 0f);
                return;
            }

            // Realistic multi-joint human gait cycle with smooth settle & idle breathing
            _smoothedSpeedN = Mathf.MoveTowards(_smoothedSpeedN, speedN, dt * 4.5f);
            if (_smoothedSpeedN < 0.04f)
            {
                _idlePhase += dt * 3.6f;
                float breath = Mathf.Sin(_idlePhase);
                SetPitch(_leftLegPivot, -3.5f);
                SetPitch(_rightLegPivot, -3.5f);
                SetPitch(_leftKneePivot, 7f + breath * 1.5f);
                SetPitch(_rightKneePivot, 7f + breath * 1.5f);
                SetEuler(_leftArmPivot, breath * 2.5f, 0f, 5f);
                SetEuler(_rightArmPivot, -breath * 2.5f, 0f, -5f);
                SetPitch(_leftElbowPivot, -18f);
                SetPitch(_rightElbowPivot, -18f);
                SetEuler(_headPivot, breath * 1.5f, 0f, 0f);
                if (_torsoPivot != null)
                {
                    Vector3 targetPos = new Vector3(0f, _baseTorsoHeight + breath * 0.016f, 0f);
                    _torsoPivot.localPosition = Vector3.Lerp(_torsoPivot.localPosition, targetPos, dt * 10f);
                    _torsoPivot.localRotation = Quaternion.Slerp(_torsoPivot.localRotation, Quaternion.identity, dt * 10f);
                }
                return;
            }

            float g = _smoothedSpeedN;
            float cadence = Mathf.Lerp(1.6f, 12.2f, g);
            _phase += dt * cadence;

            float strideAmp = Mathf.Lerp(2f, 48f, g);
            float legLSin = Mathf.Sin(_phase);
            float legRSin = -legLSin;

            float thighL = legLSin * strideAmp;
            float thighR = legRSin * strideAmp;

            // Real knee flexion: positive X bends lower leg backward during recovery swing!
            float swingFlexMax = Mathf.Lerp(6f, 84f, g);
            float stanceFlex = Mathf.Lerp(3f, 18f, g);
            float kneeL = Mathf.Lerp(stanceFlex, swingFlexMax, Mathf.Clamp01((-legLSin + 0.35f) * 0.85f));
            float kneeR = Mathf.Lerp(stanceFlex, swingFlexMax, Mathf.Clamp01((-legRSin + 0.35f) * 0.85f));

            // Natural elbow bend while pumping opposite arms
            float armAmp = Mathf.Lerp(3f, 42f, g);
            float elbowBend = -Mathf.Lerp(14f, 76f, g);

            SetPitch(_leftLegPivot, thighL);
            SetPitch(_rightLegPivot, thighR);
            SetPitch(_leftKneePivot, kneeL);
            SetPitch(_rightKneePivot, kneeR);

            SetPitch(_leftArmPivot, -legLSin * armAmp);
            SetPitch(_rightArmPivot, -legRSin * armAmp);
            SetPitch(_leftElbowPivot, elbowBend);
            SetPitch(_rightElbowPivot, elbowBend);

            // Counter-rotation: shoulders/chest twist opposite to hip/leg stride
            float counterYaw = legLSin * Mathf.Lerp(0.5f, 9.5f, g);
            ResetTorso(dt, counterYaw);
            SetEuler(_headPivot, Mathf.Sin(_phase * 0.5f) * 2.5f, -counterYaw * 0.65f, 0f);
        }

        private void AnimateKick(float dt)
        {
            _kickTimer = Mathf.Max(0f, _kickTimer - dt);
            float kt = 1f - (_kickTimer / Mathf.Max(0.01f, _kickDuration));

            if (_kickType == KickType.PowerDriveFD)
            {
                float thigh = kt < 0.40f ? Mathf.Lerp(0f, 62f, kt / 0.40f) : Mathf.Lerp(62f, -68f, (kt - 0.40f) / 0.60f);
                float knee = kt < 0.42f ? Mathf.Lerp(18f, 88f, kt / 0.42f) : Mathf.Lerp(88f, 6f, (kt - 0.42f) / 0.58f);
                SetPitch(_rightLegPivot, thigh);
                SetPitch(_rightKneePivot, knee);
                SetPitch(_leftLegPivot, -thigh * 0.25f);
                SetPitch(_leftKneePivot, 24f);
                SetEuler(_leftArmPivot, -38f, 0f, 22f);
                SetEuler(_rightArmPivot, 32f, 0f, -18f);
                SetPitch(_leftElbowPivot, -45f);
                SetPitch(_rightElbowPivot, -35f);
                SetEuler(_torsoPivot, Mathf.Lerp(-4f, -14f, kt), 8f, -4f);
            }
            else if (_kickType == KickType.FinesseShot)
            {
                float thigh = kt < 0.36f ? Mathf.Lerp(0f, 44f, kt / 0.36f) : Mathf.Lerp(44f, -54f, (kt - 0.36f) / 0.64f);
                float knee = kt < 0.38f ? Mathf.Lerp(14f, 68f, kt / 0.38f) : Mathf.Lerp(68f, 16f, (kt - 0.38f) / 0.62f);
                SetEuler(_rightLegPivot, thigh, -26f * kt, 12f * kt);
                SetPitch(_rightKneePivot, knee);
                SetPitch(_leftLegPivot, -12f);
                SetPitch(_leftKneePivot, 18f);
                SetEuler(_leftArmPivot, -28f, 0f, 28f);
                SetEuler(_rightArmPivot, 22f, 0f, -18f);
                SetEuler(_torsoPivot, -6f, -24f * Mathf.Sin(kt * Mathf.PI), 6f);
            }
            else
            {
                float thigh = kt < 0.34f ? Mathf.Lerp(0f, 42f, kt / 0.34f) : Mathf.Lerp(42f, -48f, (kt - 0.34f) / 0.66f);
                float knee = kt < 0.35f ? Mathf.Lerp(12f, 62f, kt / 0.35f) : Mathf.Lerp(62f, 10f, (kt - 0.35f) / 0.65f);
                SetPitch(_rightLegPivot, thigh);
                SetPitch(_rightKneePivot, knee);
                SetPitch(_leftLegPivot, -thigh * 0.30f);
                SetPitch(_leftKneePivot, 16f);
                SetPitch(_leftArmPivot, -24f);
                SetPitch(_rightArmPivot, 22f);
                SetEuler(_torsoPivot, -6f, 0f, 0f);
            }
        }

        private void AnimateCeremony(float dt)
        {
            _phase += dt * 7.5f;
            if (_isChampion)
            {
                if (_isCaptain)
                {
                    float lift = Mathf.Abs(Mathf.Sin(_phase * 0.55f));
                    SetEuler(_leftArmPivot, -158f, 0f, 8f);
                    SetEuler(_rightArmPivot, -158f, 0f, -8f);
                    SetPitch(_leftElbowPivot, -22f);
                    SetPitch(_rightElbowPivot, -22f);
                    SetPitch(_leftLegPivot, -lift * 10f);
                    SetPitch(_rightLegPivot, -lift * 10f);
                    SetPitch(_leftKneePivot, lift * 18f);
                    SetPitch(_rightKneePivot, lift * 18f);
                    SetEuler(_headPivot, -12f, 0f, 0f);
                    if (_torsoPivot != null)
                    {
                        _torsoPivot.localPosition = new Vector3(0f, _baseTorsoHeight + lift * 0.08f, 0f);
                        _torsoPivot.localRotation = Quaternion.Euler(-4f, 0f, 0f);
                    }
                }
                else
                {
                    float hop = Mathf.Abs(Mathf.Sin(_phase + transform.GetSiblingIndex() * 0.9f));
                    float armWave = -148f + Mathf.Sin(_phase * 1.4f) * 20f;
                    SetEuler(_leftArmPivot, armWave, 0f, 16f);
                    SetEuler(_rightArmPivot, armWave, 0f, -16f);
                    SetPitch(_leftElbowPivot, -28f);
                    SetPitch(_rightElbowPivot, -28f);
                    SetPitch(_leftLegPivot, -hop * 18f);
                    SetPitch(_rightLegPivot, -hop * 18f);
                    SetPitch(_leftKneePivot, hop * 32f);
                    SetPitch(_rightKneePivot, hop * 32f);
                    if (_torsoPivot != null)
                    {
                        _torsoPivot.localPosition = new Vector3(0f, _baseTorsoHeight + hop * 0.19f, 0f);
                        _torsoPivot.localRotation = Quaternion.identity;
                    }
                }
            }
            else
            {
                // Disappointed runner-up posture
                SetPitch(_leftArmPivot, 8f);
                SetPitch(_rightArmPivot, 8f);
                SetPitch(_leftElbowPivot, -35f);
                SetPitch(_rightElbowPivot, -35f);
                SetPitch(_leftLegPivot, 0f);
                SetPitch(_rightLegPivot, 0f);
                SetPitch(_leftKneePivot, 4f);
                SetPitch(_rightKneePivot, 4f);
                SetEuler(_headPivot, 22f, 0f, 0f);
                ResetTorso(dt, 0f);
            }
        }

        private void ResetTorso(float dt, float yawDeg)
        {
            if (_torsoPivot == null) return;
            _torsoPivot.localPosition = Vector3.Lerp(_torsoPivot.localPosition, new Vector3(0f, _baseTorsoHeight, 0f), dt * 14f);
            _torsoPivot.localRotation = Quaternion.Slerp(_torsoPivot.localRotation, Quaternion.Euler(0f, yawDeg, 0f), dt * 14f);
        }

        private static void SetPitch(Transform pivot, float angleX)
        {
            if (pivot == null) return;
            pivot.localRotation = Quaternion.Euler(angleX, 0f, 0f);
        }

        private static void SetEuler(Transform pivot, float x, float y, float z)
        {
            if (pivot == null) return;
            pivot.localRotation = Quaternion.Euler(x, y, z);
        }
    }
}
