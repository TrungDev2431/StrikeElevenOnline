using StrikeEleven.Core;
using StrikeEleven.Player;
using UnityEngine;

namespace StrikeEleven.AI
{
    public class OutfieldAIBrain : MonoBehaviour, IPlayerBrain
    {
        private enum AIState
        {
            HoldFormation = 0,
            SupportCarrier = 1,
            MakingForwardRun = 2,
            PressBallCarrier = 3,
            CoverAndMark = 4,
            CarryAndDecide = 5,
            RecoverStamina = 6
        }

        private PlayerAgent _agent;
        private AIState _state = AIState.HoldFormation;
        private float _forwardRunTimer;
        private float _decisionTimer;
        private float _carryTimer;
        private bool _isRecovering;

        public bool IsHumanControlled => false;
        public float ChargeNormalized => 0f;
        public bool IsCharging => false;
        public bool IsFinesseModifierHeld => false;

        public void Bind(PlayerAgent agent)
        {
            _agent = agent;
        }

        public void OnActivated()
        {
            _decisionTimer = Random.Range(0.15f, 0.35f);
        }

        public void OnDeactivated()
        {
            _forwardRunTimer = 0f;
        }

        public void ResetState()
        {
            _state = AIState.HoldFormation;
            _forwardRunTimer = 0f;
            _decisionTimer = 0.25f;
            _carryTimer = 0f;
            _isRecovering = false;
        }

        public void CommandForwardRun(float duration)
        {
            _forwardRunTimer = Mathf.Max(_forwardRunTimer, duration);
            _state = AIState.MakingForwardRun;
        }

        public void Tick(float deltaTime)
        {
            if (_agent == null || _agent.Ball == null || _agent.Pitch == null) return;

            if (_forwardRunTimer > 0f)
            {
                _forwardRunTimer = Mathf.Max(0f, _forwardRunTimer - deltaTime);
            }

            UpdateRecoveryHysteresis();
            SelectState();
            ExecuteState(deltaTime);
        }

        private void UpdateRecoveryHysteresis()
        {
            float st = _agent.Motor.StaminaNormalized;
            if (!_isRecovering && st < 0.14f) _isRecovering = true;
            else if (_isRecovering && st > 0.36f) _isRecovering = false;
        }

        private void SelectState()
        {
            if (_agent.HasBall)
            {
                _state = AIState.CarryAndDecide;
                return;
            }

            if (_forwardRunTimer > 0f && _agent.Team != null && _agent.Team.BallCarrier != null)
            {
                _state = AIState.MakingForwardRun;
                return;
            }

            if (_isRecovering && _agent.DefensiveRole != DefensiveAssignment.PrimaryPresser)
            {
                _state = AIState.RecoverStamina;
                return;
            }

            if (_agent.Team != null && _agent.Team.BallCarrier != null)
            {
                _state = AIState.SupportCarrier;
                return;
            }

            if (_agent.Ball.IntendedReceiver == _agent)
            {
                _state = AIState.PressBallCarrier;
                return;
            }

            if (_agent.DefensiveRole == DefensiveAssignment.PrimaryPresser)
            {
                _state = AIState.PressBallCarrier;
            }
            else if (_agent.DefensiveRole == DefensiveAssignment.SecondaryCover ||
                     _agent.DefensiveRole == DefensiveAssignment.ZonalMarker)
            {
                _state = AIState.CoverAndMark;
            }
            else
            {
                _state = AIState.HoldFormation;
            }
        }

        private void ExecuteState(float dt)
        {
            int attackX = _agent.Pitch.GetAttackDirectionX(_agent.TeamSide);
            Vector3 ballPos = _agent.Ball.Position;
            Vector3 goalTarget = _agent.Pitch.GetTargetGoalCenter(_agent.TeamSide);
            Vector3 defendGoal = _agent.Pitch.GetDefendedGoalCenter(_agent.TeamSide);

            switch (_state)
            {
                case AIState.CarryAndDecide:
                    ExecuteCarryAndDecide(dt, attackX, goalTarget);
                    break;

                case AIState.MakingForwardRun:
                    {
                        Vector3 runTarget = new Vector3(
                            goalTarget.x - attackX * 5.0f,
                            0f,
                            Mathf.Clamp(_agent.FormationAnchor.z * 0.7f, -_agent.Pitch.HalfWidth + 2.5f, _agent.Pitch.HalfWidth - 2.5f));
                        MoveToward(runTarget, sprint: true, stopDist: 1.0f);
                        break;
                    }

                case AIState.SupportCarrier:
                    {
                        Vector3 anchor = _agent.FormationAnchor;
                        float ballShiftX = ballPos.x * 0.35f;
                        Vector3 target = new Vector3(anchor.x + ballShiftX + attackX * 3.5f, 0f, anchor.z + ballPos.z * 0.18f);
                        if (_agent.Role == PlayerRole.Defender)
                        {
                            target.x = Mathf.Lerp(defendGoal.x, ballPos.x, 0.38f);
                        }
                        MoveToward(_agent.Pitch.ClampToPitch(target, 1.8f), sprint: false, stopDist: 1.2f);
                        break;
                    }

                case AIState.PressBallCarrier:
                    {
                        Vector3 intercept = ballPos + _agent.Ball.Velocity * 0.18f;
                        intercept.y = 0f;
                        float dist = Vector3.Distance(_agent.transform.position, intercept);
                        bool shouldSprint = dist > 2.8f && !_isRecovering;
                        MoveToward(_agent.Pitch.ClampToPitch(intercept, 0.8f), shouldSprint, stopDist: 0.4f);

                        if (dist <= _agent.Stats.TackleRadius &&
                            _agent.Ball.CurrentOwner != null &&
                            _agent.Ball.CurrentOwner.TeamSide != _agent.TeamSide &&
                            _agent.Motor.CanTackle)
                        {
                            _agent.Actions.ExecuteStandingTackle(intercept - _agent.transform.position);
                        }
                        break;
                    }

                case AIState.CoverAndMark:
                    {
                        float coverLerp = _agent.DefensiveRole == DefensiveAssignment.SecondaryCover ? 0.52f : 0.35f;
                        Vector3 lane = Vector3.Lerp(defendGoal, ballPos, coverLerp);
                        Vector3 blended = Vector3.Lerp(_agent.FormationAnchor, lane, 0.6f);
                        blended.z = Mathf.Lerp(_agent.FormationAnchor.z, ballPos.z, _agent.DefensiveRole == DefensiveAssignment.SecondaryCover ? 0.45f : 0.2f);
                        MoveToward(_agent.Pitch.ClampToPitch(blended, 1.6f), sprint: false, stopDist: 1.0f);
                        break;
                    }

                case AIState.RecoverStamina:
                    MoveToward(_agent.FormationAnchor, sprint: false, stopDist: 1.8f);
                    break;

                default:
                    MoveToward(_agent.FormationAnchor, sprint: false, stopDist: 1.2f);
                    break;
            }
        }

        private void ExecuteCarryAndDecide(float dt, int attackX, Vector3 goalTarget)
        {
            _carryTimer += dt;
            _decisionTimer -= dt;

            Vector3 toGoal = goalTarget - _agent.transform.position;
            toGoal.y = 0f;
            float distToGoal = toGoal.magnitude;
            Vector3 driveDir = toGoal.sqrMagnitude > 0.01f ? toGoal.normalized : new Vector3(attackX, 0f, 0f);
            _agent.Motor.SetMoveInput(driveDir, sprint: distToGoal > 12f && !_isRecovering, hasBall: true);

            if (_decisionTimer > 0f) return;
            _decisionTimer = Random.Range(0.28f, 0.52f);

            if (distToGoal < 15.5f)
            {
                bool useFinesse = Mathf.Abs(_agent.transform.position.z) > 4.2f && distToGoal > 8.5f;
                if (useFinesse)
                {
                    _agent.Actions.ExecuteFinesseShot(Random.Range(0.55f, 0.85f));
                }
                else
                {
                    float aimZ = Random.Range(-0.85f, 0.85f);
                    _agent.Actions.ExecutePowerShot(new Vector3(attackX, 0f, aimZ), Random.Range(0.55f, 0.9f));
                }
                _carryTimer = 0f;
                return;
            }

            bool underPressure = IsOpponentClose(3.8f);
            if (underPressure || _carryTimer > 1.85f)
            {
                PlayerAgent mate = _agent.Actions.FindBestPassTarget(driveDir, isThroughBall: distToGoal > 18f);
                if (mate != null)
                {
                    float power = Random.Range(0.45f, 0.78f);
                    if ((mate.transform.position.x - _agent.transform.position.x) * attackX > 5f)
                    {
                        _agent.Actions.ExecuteThroughBall(driveDir, power);
                    }
                    else
                    {
                        _agent.Actions.ExecuteGroundPass(driveDir, power);
                    }
                    _carryTimer = 0f;
                }
            }
        }

        private bool IsOpponentClose(float radius)
        {
            if (_agent.OpponentTeam == null) return false;
            var opps = _agent.OpponentTeam.Players;
            for (int i = 0; i < opps.Count; i++)
            {
                if (Vector3.Distance(_agent.transform.position, opps[i].transform.position) <= radius)
                {
                    return true;
                }
            }
            return false;
        }

        private void MoveToward(Vector3 target, bool sprint, float stopDist)
        {
            Vector3 diff = target - _agent.transform.position;
            diff.y = 0f;
            if (diff.magnitude <= stopDist)
            {
                _agent.Motor.SetMoveInput(Vector3.zero, false, false);
                return;
            }
            _agent.Motor.SetMoveInput(diff.normalized, sprint, false);
        }
    }
}
