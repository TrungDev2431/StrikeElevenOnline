using StrikeEleven.Core;
using StrikeEleven.Player;
using UnityEngine;

namespace StrikeEleven.AI
{
    public class GoalkeeperAI : MonoBehaviour, IPlayerBrain
    {
        private PlayerAgent _agent;
        private float _diveCooldownTimer;
        private float _holdTimer;
        private bool _holdingToDistribute;

        public bool IsHumanControlled => false;
        public float ChargeNormalized => 0f;
        public bool IsCharging => false;
        public bool IsFinesseModifierHeld => false;

        public void Bind(PlayerAgent agent)
        {
            _agent = agent;
        }

        public void OnActivated() { }

        public void OnDeactivated()
        {
            _holdingToDistribute = false;
            _holdTimer = 0f;
        }

        public void ResetState()
        {
            _diveCooldownTimer = 0f;
            _holdTimer = 0f;
            _holdingToDistribute = false;
        }

        public static bool TryPredictGoalLineIntercept(
            float goalLineX,
            int attackX,
            float goalWidth,
            Vector3 ballPos,
            Vector3 ballVel,
            out float interceptZ,
            out float timeToLine)
        {
            interceptZ = 0f;
            timeToLine = 99f;

            if (ballVel.x * attackX >= -2.5f) return false;

            float dx = goalLineX - ballPos.x;
            timeToLine = dx / ballVel.x;
            if (timeToLine <= 0f || timeToLine > 1.8f) return false;

            interceptZ = ballPos.z + ballVel.z * timeToLine;
            return Mathf.Abs(interceptZ) <= goalWidth * 0.72f;
        }

        public void Tick(float deltaTime)
        {
            if (_agent == null || _agent.Ball == null || _agent.Pitch == null || _agent.Stats == null) return;

            if (_diveCooldownTimer > 0f) _diveCooldownTimer = Mathf.Max(0f, _diveCooldownTimer - deltaTime);

            if (_agent.HasBall)
            {
                HandleDistribution(deltaTime);
                return;
            }

            _holdingToDistribute = false;
            _agent.SetHoldingBallInHands(false);

            Vector3 defendGoal = _agent.Pitch.GetDefendedGoalCenter(_agent.TeamSide);
            int attackX = _agent.Pitch.GetAttackDirectionX(_agent.TeamSide);
            Vector3 ballPos = _agent.Ball.Position;
            Vector3 ballVel = _agent.Ball.Velocity;

            if (!_agent.Ball.HasOwner && TryPredictGoalLineIntercept(
                defendGoal.x,
                attackX,
                _agent.Pitch.GoalWidth,
                ballPos,
                ballVel,
                out float interceptZ,
                out float tImpact))
            {
                float dz = interceptZ - _agent.transform.position.z;
                if (tImpact < 0.72f && Mathf.Abs(dz) > 0.6f && Mathf.Abs(dz) < 4.5f && _diveCooldownTimer <= 0f)
                {
                    _diveCooldownTimer = _agent.Stats.GkDiveCooldown;
                    _agent.Motor.ApplyDiveImpulse(new Vector3(0f, 0f, Mathf.Sign(dz)), _agent.Stats.GkDiveImpulse);
                    TryParryOrCatchBall(ballPos);
                    return;
                }

                Vector3 blockPos = _agent.Pitch.ClampToPenaltyBox(new Vector3(defendGoal.x + attackX * 1.4f, 0f, interceptZ), _agent.TeamSide, 0.55f);
                MoveGkToward(blockPos);
                TryParryOrCatchBall(ballPos);
                return;
            }

            Vector3 toBall = ballPos - defendGoal;
            toBall.y = 0f;
            float standDist = Mathf.Clamp(toBall.magnitude * 0.25f, 1.4f, 4.0f);
            Vector3 desired = defendGoal + toBall.normalized * standDist;
            desired.z = Mathf.Clamp(desired.z, -_agent.Pitch.GoalWidth * 0.48f, _agent.Pitch.GoalWidth * 0.48f);
            desired = _agent.Pitch.ClampToPenaltyBox(desired, _agent.TeamSide, 0.55f);

            MoveGkToward(desired);
            TryParryOrCatchBall(ballPos);
        }

        private void HandleDistribution(float dt)
        {
            if (!_holdingToDistribute)
            {
                _holdingToDistribute = true;
                _holdTimer = _agent.Stats.GkHoldDuration;
                _agent.SetHoldingBallInHands(true);
            }

            _agent.Motor.SetMoveInput(Vector3.zero, false, true);
            _holdTimer -= dt;
            if (_holdTimer > 0f) return;

            _holdingToDistribute = false;
            _agent.SetHoldingBallInHands(false);

            Vector3 forward = new Vector3(_agent.Pitch.GetAttackDirectionX(_agent.TeamSide), 0f, 0f);
            PlayerAgent mate = _agent.Actions.FindBestPassTarget(forward, isThroughBall: false);
            _agent.Actions.ExecuteGkClear(mate);
        }

        private void TryParryOrCatchBall(Vector3 ballPos)
        {
            if (!_agent.Ball.CanBeClaimedBy(_agent)) return;
            float dist = Vector3.Distance(_agent.transform.position, ballPos);
            if (dist > _agent.Stats.GkCatchRadius || ballPos.y > _agent.Pitch.GoalHeight + 0.25f) return;

            float ballSpeed = _agent.Ball.Velocity.magnitude;
            if (ballSpeed < 20f)
            {
                _agent.Ball.SetOwner(_agent, 0.2f);
                if (_agent.Team != null) _agent.Team.NotifyPossessionGained(_agent);
            }
            else
            {
                int attackX = _agent.Pitch.GetAttackDirectionX(_agent.TeamSide);
                float sideZ = ballPos.z >= 0f ? 1f : -1f;
                Vector3 parryDir = new Vector3(attackX * 0.65f, 0.35f, sideZ * 0.8f).normalized;
                _agent.Ball.Kick(_agent, parryDir * 14f, Vector3.zero, KickType.TackleDeflect, 0.5f, null);
            }
        }

        private void MoveGkToward(Vector3 target)
        {
            Vector3 diff = target - _agent.transform.position;
            diff.y = 0f;
            if (diff.magnitude < 0.22f)
            {
                _agent.Motor.SetMoveInput(Vector3.zero, false, false);
                return;
            }
            float speedRatio = Mathf.Clamp01(diff.magnitude / 1.5f);
            _agent.Motor.SetMoveInput(diff.normalized * speedRatio, sprint: true, hasBall: false);
        }
    }
}
