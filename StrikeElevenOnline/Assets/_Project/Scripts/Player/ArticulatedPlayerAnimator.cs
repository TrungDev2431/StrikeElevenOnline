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
        [SerializeField] private Transform _leftLegPivot;
        [SerializeField] private Transform _rightLegPivot;

        private float _phase;
        private float _kickTimer;
        private bool _isCelebrating;
        private Vector3 _lastWorldPos;

        public void Configure(
            PlayerAgent agent,
            Transform torsoPivot,
            Transform headPivot,
            Transform leftArmPivot,
            Transform rightArmPivot,
            Transform leftLegPivot,
            Transform rightLegPivot)
        {
            _agent = agent;
            _torsoPivot = torsoPivot;
            _headPivot = headPivot;
            _leftArmPivot = leftArmPivot;
            _rightArmPivot = rightArmPivot;
            _leftLegPivot = leftLegPivot;
            _rightLegPivot = rightLegPivot;
        }

        public void TriggerKickAnim()
        {
            _kickTimer = 0.25f;
        }

        public void SetCelebrating(bool celebrating)
        {
            _isCelebrating = celebrating;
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
                _kickTimer = Mathf.Max(0f, _kickTimer - dt);
                float kt = 1f - (_kickTimer / 0.25f);
                float legAngle = kt < 0.35f
                    ? Mathf.Lerp(0f, 48f, kt / 0.35f)
                    : Mathf.Lerp(48f, -55f, (kt - 0.35f) / 0.65f);
                SetPitch(_rightLegPivot, legAngle);
                SetPitch(_leftLegPivot, -legAngle * 0.35f);
                SetPitch(_leftArmPivot, -26f);
                SetPitch(_rightArmPivot, 26f);
                SetPitch(_torsoPivot, -8f);
                return;
            }

            if (_isCelebrating)
            {
                _phase += dt * 11f;
                float armRaise = -155f + Mathf.Sin(_phase) * 18f;
                SetPitch(_leftArmPivot, armRaise);
                SetPitch(_rightArmPivot, armRaise);
                SetPitch(_leftLegPivot, Mathf.Sin(_phase) * 18f);
                SetPitch(_rightLegPivot, -Mathf.Sin(_phase) * 18f);
                if (_torsoPivot != null)
                {
                    Vector3 lp = _torsoPivot.localPosition;
                    lp.y = 1.05f + Mathf.Abs(Mathf.Sin(_phase * 0.6f)) * 0.18f;
                    _torsoPivot.localPosition = lp;
                }
                return;
            }

            if (_agent.Motor.IsDiving)
            {
                SetPitch(_leftArmPivot, -155f);
                SetPitch(_rightArmPivot, -155f);
                SetPitch(_leftLegPivot, 16f);
                SetPitch(_rightLegPivot, 16f);
                if (_torsoPivot != null)
                {
                    _torsoPivot.localRotation = Quaternion.Euler(0f, 0f, 65f);
                }
                return;
            }

            if (_agent.IsHoldingBallInHands)
            {
                SetPitch(_leftArmPivot, -78f);
                SetPitch(_rightArmPivot, -78f);
                SetPitch(_leftLegPivot, 0f);
                SetPitch(_rightLegPivot, 0f);
                ResetTorso();
                return;
            }

            if (_agent.Motor.IsTackling)
            {
                SetPitch(_leftLegPivot, -68f);
                SetPitch(_rightLegPivot, -22f);
                SetPitch(_leftArmPivot, 32f);
                SetPitch(_rightArmPivot, -38f);
                SetPitch(_torsoPivot, 24f);
                return;
            }

            ResetTorso();

            float cadence = Mathf.Lerp(1.6f, 11.5f, speedN);
            _phase += dt * cadence;
            float swing = Mathf.Sin(_phase) * Mathf.Lerp(2f, 44f, speedN);

            SetPitch(_leftLegPivot, swing);
            SetPitch(_rightLegPivot, -swing);
            SetPitch(_leftArmPivot, -swing * 0.8f);
            SetPitch(_rightArmPivot, swing * 0.8f);
            SetPitch(_headPivot, Mathf.Sin(_phase * 0.5f) * 3f);
        }

        private void ResetTorso()
        {
            if (_torsoPivot == null) return;
            _torsoPivot.localPosition = Vector3.Lerp(_torsoPivot.localPosition, new Vector3(0f, 1.05f, 0f), Time.deltaTime * 14f);
            _torsoPivot.localRotation = Quaternion.Slerp(_torsoPivot.localRotation, Quaternion.identity, Time.deltaTime * 14f);
        }

        private static void SetPitch(Transform pivot, float angleX)
        {
            if (pivot == null) return;
            pivot.localRotation = Quaternion.Euler(angleX, 0f, 0f);
        }
    }
}
