using System.Collections.Generic;
using StrikeEleven.Ball;
using StrikeEleven.Config;
using StrikeEleven.Core;
using UnityEngine;

namespace StrikeEleven.Player
{
    public class BallActions : MonoBehaviour
    {
        [SerializeField] private PitchConfigSO _pitch;
        [SerializeField] private BallPhysicsConfigSO _ballConfig;
        [SerializeField] private PlayerStatsSO _stats;
        [SerializeField] private PlayerAgent _agent;
        [SerializeField] private BallPhysics _ball;

        public static event System.Action<PlayerAgent> OnAnyTackleExecuted;

        private void Awake()
        {
            if (_agent == null) _agent = GetComponent<PlayerAgent>();
            if (_ball == null && _agent != null) _ball = _agent.Ball;
        }

        public void Initialize(
            PlayerAgent agent,
            BallPhysics ball,
            PitchConfigSO pitch,
            BallPhysicsConfigSO ballConfig,
            PlayerStatsSO stats)
        {
            _agent = agent;
            _ball = ball;
            _pitch = pitch;
            _ballConfig = ballConfig;
            _stats = stats;
        }

        public bool HasBall => _ball != null && _ball.CurrentOwner == _agent;

        public static float ComputeInwardFinesseSpinSign(int attackX, float farPostZ)
        {
            float outSignZ = Mathf.Sign(farPostZ);
            if (Mathf.Abs(outSignZ) < 0.01f) outSignZ = 1f;

            Vector3 trialForce = Vector3.Cross(Vector3.up, new Vector3(attackX, 0f, 0f));
            return (Mathf.Sign(trialForce.z) == -outSignZ) ? 1f : -1f;
        }

        public bool ExecuteGroundPass(Vector3 aimDirection, float power01)
        {
            if (!HasBall) return false;

            aimDirection = SanitizeAimDirection(aimDirection);
            PlayerAgent target = FindBestPassTarget(aimDirection, isThroughBall: false);

            Vector3 dir;
            float dist = 12f;
            if (target != null)
            {
                Vector3 toTarget = target.transform.position - transform.position;
                toTarget.y = 0f;
                dist = toTarget.magnitude;
                dir = toTarget.normalized;
            }
            else
            {
                dir = aimDirection;
            }

            float minSpd = _ballConfig.MinPassSpeed;
            float maxSpd = _ballConfig.MaxPassSpeed;
            float speed = Mathf.Lerp(minSpd, maxSpd, Mathf.Clamp01(power01 * 0.7f + Mathf.InverseLerp(4f, 24f, dist) * 0.3f));

            Vector3 vel = dir * speed + Vector3.up * 0.45f;
            _ball.Kick(_agent, vel, Vector3.zero, KickType.GroundPass, power01, target);
            _agent.TriggerKickAnim();

            if (target != null && _agent.Team != null)
            {
                _agent.Team.NotifyPassSent(target);
            }
            return true;
        }

        public bool ExecuteThroughBall(Vector3 aimDirection, float power01)
        {
            if (!HasBall) return false;

            aimDirection = SanitizeAimDirection(aimDirection);
            PlayerAgent target = FindBestPassTarget(aimDirection, isThroughBall: true);

            Vector3 attackDir = new Vector3(_pitch.GetAttackDirectionX(_agent.TeamSide), 0f, 0f);
            Vector3 targetPoint;
            if (target != null)
            {
                float leadTime = Mathf.Lerp(0.45f, 0.95f, Mathf.Clamp01(power01));
                Vector3 leadOffset = target.Motor.HorizontalVelocity * leadTime + attackDir * Mathf.Lerp(2.5f, 5.5f, power01);
                targetPoint = _pitch.ClampToPitch(target.transform.position + leadOffset, 1.0f);
            }
            else
            {
                targetPoint = _pitch.ClampToPitch(transform.position + aimDirection * Mathf.Lerp(8f, 16f, power01), 1.0f);
            }

            Vector3 toPoint = targetPoint - transform.position;
            toPoint.y = 0f;
            Vector3 dir = toPoint.sqrMagnitude > 0.01f ? toPoint.normalized : aimDirection;

            float speed = Mathf.Lerp(_ballConfig.MinThroughSpeed, _ballConfig.MaxThroughSpeed, Mathf.Clamp01(power01));
            Vector3 vel = dir * speed + Vector3.up * Mathf.Lerp(0.9f, 2.1f, power01);
            _ball.Kick(_agent, vel, Vector3.zero, KickType.ThroughBall, power01, target);
            _agent.TriggerKickAnim();

            if (target != null && _agent.Team != null)
            {
                _agent.Team.NotifyPassSent(target);
            }
            return true;
        }

        public bool ExecuteLobPass(Vector3 aimDirection, float power01)
        {
            if (!HasBall) return false;

            aimDirection = SanitizeAimDirection(aimDirection);
            PlayerAgent target = FindBestPassTarget(aimDirection, isThroughBall: false);

            Vector3 dir;
            if (target != null)
            {
                Vector3 toTarget = target.transform.position - transform.position;
                toTarget.y = 0f;
                dir = toTarget.sqrMagnitude > 0.01f ? toTarget.normalized : aimDirection;
            }
            else
            {
                dir = aimDirection;
            }

            float p = Mathf.Clamp01(power01);
            float speed = Mathf.Lerp(_ballConfig.MinLobSpeed, _ballConfig.MaxLobSpeed, p);
            float upRatio = Mathf.Max(0.45f, _ballConfig.LobUpwardRatio);
            Vector3 vel = dir * speed + Vector3.up * (speed * upRatio);
            _ball.Kick(_agent, vel, Vector3.zero, KickType.LobPass, p, target);
            _agent.TriggerKickAnim();

            if (target != null && _agent.Team != null)
            {
                _agent.Team.NotifyPassSent(target);
            }
            return true;
        }

        public bool ExecuteLoftedThroughBall(Vector3 aimDirection, float power01)
        {
            if (!HasBall) return false;

            aimDirection = SanitizeAimDirection(aimDirection);
            PlayerAgent target = FindBestPassTarget(aimDirection, isThroughBall: true);
            Vector3 attackDir = new Vector3(_pitch.GetAttackDirectionX(_agent.TeamSide), 0f, 0f);
            float p = Mathf.Clamp01(power01);

            Vector3 targetPoint;
            if (target != null)
            {
                float leadTime = Mathf.Lerp(0.55f, 1.05f, p);
                Vector3 leadOffset = target.Motor.HorizontalVelocity * leadTime + attackDir * Mathf.Lerp(3.2f, 6.2f, p);
                targetPoint = _pitch.ClampToPitch(target.transform.position + leadOffset, 1.0f);
            }
            else
            {
                targetPoint = _pitch.ClampToPitch(transform.position + aimDirection * Mathf.Lerp(9f, 18f, p), 1.0f);
            }

            Vector3 toPoint = targetPoint - transform.position;
            toPoint.y = 0f;
            Vector3 dir = toPoint.sqrMagnitude > 0.01f ? toPoint.normalized : aimDirection;

            float speed = Mathf.Lerp(_ballConfig.MinLobSpeed + 1.5f, _ballConfig.MaxLobSpeed + 2.5f, p);
            Vector3 vel = dir * speed + Vector3.up * (speed * Mathf.Max(0.48f, _ballConfig.LobUpwardRatio));
            _ball.Kick(_agent, vel, Vector3.zero, KickType.LoftedThroughBall, p, target);
            _agent.TriggerKickAnim();

            if (target != null && _agent.Team != null)
            {
                _agent.Team.NotifyPassSent(target);
            }
            return true;
        }

        public bool ExecutePowerShot(Vector3 aimDirection, float power01)
        {
            if (!HasBall) return false;

            float p = Mathf.Clamp01(power01);
            Vector3 goalCenter = _pitch.GetTargetGoalCenter(_agent.TeamSide);
            float spreadZ = Mathf.Clamp(aimDirection.z, -1f, 1f) * (_pitch.GoalWidth * 0.36f);
            Vector3 target = new Vector3(goalCenter.x, Mathf.Lerp(0.55f, _pitch.GoalHeight * 0.85f, p), spreadZ);

            Vector3 toGoal = target - _ball.Position;
            float horizDist = new Vector2(toGoal.x, toGoal.z).magnitude;
            float speed = Mathf.Lerp(_ballConfig.MinShotSpeed, _ballConfig.MaxShotSpeed, p);

            float flightTime = horizDist / Mathf.Max(8f, speed);
            float gravityComp = 0.5f * Mathf.Abs(Physics.gravity.y) * flightTime * 0.42f;
            Vector3 dir = toGoal.normalized;
            Vector3 vel = dir * speed;
            vel.y = Mathf.Clamp(vel.y + gravityComp, 1.2f, 8.5f);

            Vector3 backSpinAxis = Vector3.Cross(Vector3.up, new Vector3(dir.x, 0f, dir.z)).normalized;
            _ball.Kick(_agent, vel, -backSpinAxis * (6f * p), KickType.PowerShot, p, null);
            _agent.TriggerKickAnim();
            return true;
        }

        public bool ExecuteFinesseShot(float power01)
        {
            if (!HasBall) return false;

            float p = Mathf.Clamp01(power01);
            Vector3 goalCenter = _pitch.GetTargetGoalCenter(_agent.TeamSide);

            float playerZ = transform.position.z;
            float farPostZ = playerZ >= 0f ? -(_pitch.GoalWidth * 0.38f) : (_pitch.GoalWidth * 0.38f);
            Vector3 target = new Vector3(goalCenter.x, Mathf.Lerp(0.85f, _pitch.GoalHeight * 0.82f, p), farPostZ);

            Vector3 dir = (target - _ball.Position).normalized;
            int attackX = _pitch.GetAttackDirectionX(_agent.TeamSide);

            float outSignZ = Mathf.Sign(farPostZ);
            if (Mathf.Abs(outSignZ) < 0.01f) outSignZ = 1f;
            Vector3 curvedLaunchDir = (dir + new Vector3(0f, 0f, outSignZ * 0.24f)).normalized;

            float speed = Mathf.Lerp(_ballConfig.MinShotSpeed, _ballConfig.MaxShotSpeed, p) * _ballConfig.FinesseSpeedMultiplier;
            float flightTime = Vector3.Distance(_ball.Position, target) / Mathf.Max(8f, speed);
            Vector3 vel = curvedLaunchDir * speed;
            vel.y = Mathf.Clamp(vel.y + 0.5f * Mathf.Abs(Physics.gravity.y) * flightTime * 0.55f, 2.2f, 9.2f);

            float desiredSign = ComputeInwardFinesseSpinSign(attackX, farPostZ);
            float spinY = desiredSign * _ballConfig.FinesseSpinRadPerSec * Mathf.Lerp(0.65f, 1.15f, p);

            _ball.Kick(_agent, vel, new Vector3(0f, spinY, 0f), KickType.FinesseShot, p, null);
            _agent.TriggerKickAnim();
            return true;
        }

        public bool ExecuteGkClear(PlayerAgent targetOrNull)
        {
            if (!HasBall) return false;

            Vector3 vel;
            if (targetOrNull != null)
            {
                Vector3 toTarget = targetOrNull.transform.position - transform.position;
                toTarget.y = 0f;
                vel = toTarget.normalized * Mathf.Lerp(_ballConfig.MinPassSpeed, _ballConfig.MaxPassSpeed, 0.45f) + Vector3.up * 0.8f;
                _ball.Kick(_agent, vel, Vector3.zero, KickType.GkClear, 0.5f, targetOrNull);
                if (_agent.Team != null) _agent.Team.NotifyPassSent(targetOrNull);
            }
            else
            {
                Vector3 forward = new Vector3(_pitch.GetAttackDirectionX(_agent.TeamSide), 0f, Random.Range(-0.25f, 0.25f)).normalized;
                vel = forward * 20f + Vector3.up * 5.2f;
                _ball.Kick(_agent, vel, Vector3.zero, KickType.GkClear, 0.7f, null);
            }
            return true;
        }

        public bool ExecuteStandingTackle(Vector3 inputDir)
        {
            Vector3 tackleDir = inputDir.sqrMagnitude > 0.05f ? inputDir.normalized : (_ball.Position - transform.position);
            tackleDir.y = 0f;
            if (tackleDir.sqrMagnitude < 0.001f) tackleDir = transform.forward;
            tackleDir.Normalize();

            if (!_agent.Motor.TryStartTackle(tackleDir)) return false;
            OnAnyTackleExecuted?.Invoke(_agent);

            float distToBall = Vector3.Distance(transform.position, _ball.Position);
            if (distToBall <= _stats.TackleRadius + 0.55f && _ball.CurrentOwner != _agent)
            {
                PlayerAgent prevOwner = _ball.CurrentOwner;
                if (prevOwner != null && prevOwner.TeamSide != _agent.TeamSide && !prevOwner.IsHoldingBallInHands)
                {
                    prevOwner.Motor.ApplyStun(_stats.StunDuration);
                    _ball.ReleaseOwner(0f);
                    _ball.SetOwner(_agent, _ballConfig.TackleStealImmunitySeconds);
                    if (_agent.Team != null) _agent.Team.NotifyPossessionGained(_agent);
                }
                else if (prevOwner == null && _ball.CanBeClaimedBy(_agent))
                {
                    _ball.SetOwner(_agent, 0.1f);
                    if (_agent.Team != null) _agent.Team.NotifyPossessionGained(_agent);
                }
            }
            return true;
        }

        public bool TriggerForwardRun(Vector3 aimDirection)
        {
            if (_agent.Team == null) return false;
            return _agent.Team.CommandTeammateForwardRun(_agent, SanitizeAimDirection(aimDirection));
        }

        public PlayerAgent FindBestPassTarget(Vector3 aimDir, bool isThroughBall)
        {
            if (_agent == null || _agent.Team == null) return null;

            IReadOnlyList<PlayerAgent> teammates = _agent.Team.Players;
            IReadOnlyList<PlayerAgent> opponents = _agent.OpponentTeam != null ? _agent.OpponentTeam.Players : null;

            float bestScore = float.MinValue;
            PlayerAgent best = null;
            int attackX = _pitch.GetAttackDirectionX(_agent.TeamSide);

            for (int i = 0; i < teammates.Count; i++)
            {
                PlayerAgent mate = teammates[i];
                if (mate == null || mate == _agent) continue;

                Vector3 toMate = mate.transform.position - transform.position;
                toMate.y = 0f;
                float dist = toMate.magnitude;
                if (dist < 1.8f || dist > 38f) continue;

                Vector3 dir = toMate / dist;
                float align = Vector3.Dot(aimDir, dir);
                if (align < -0.15f) continue;

                float score = align * 55f;
                score -= Mathf.Abs(dist - (isThroughBall ? 14f : 10f)) * 1.1f;

                if (isThroughBall)
                {
                    float forwardProgress = (mate.transform.position.x - transform.position.x) * attackX;
                    score += Mathf.Clamp(forwardProgress, -6f, 18f) * 2.1f;
                }

                if (mate.Role == PlayerRole.Goalkeeper) score -= 28f;

                if (opponents != null)
                {
                    float minLaneDist = MinDistanceToSegment(transform.position, mate.transform.position, opponents);
                    if (minLaneDist < 1.35f) score -= 35f;
                    else if (minLaneDist < 2.3f) score -= 12f;
                }

                if (score > bestScore)
                {
                    bestScore = score;
                    best = mate;
                }
            }

            return best;
        }

        private float MinDistanceToSegment(Vector3 a, Vector3 b, IReadOnlyList<PlayerAgent> blockers)
        {
            Vector2 pA = new Vector2(a.x, a.z);
            Vector2 pB = new Vector2(b.x, b.z);
            Vector2 ab = pB - pA;
            float lenSq = ab.sqrMagnitude;
            if (lenSq < 0.001f) return 999f;

            float minDist = 999f;
            for (int i = 0; i < blockers.Count; i++)
            {
                if (blockers[i] == null) continue;
                Vector3 pos = blockers[i].transform.position;
                Vector2 p = new Vector2(pos.x, pos.z);
                float t = Mathf.Clamp01(Vector2.Dot(p - pA, ab) / lenSq);
                if (t < 0.1f || t > 0.92f) continue;
                float d = Vector2.Distance(p, pA + ab * t);
                if (d < minDist) minDist = d;
            }
            return minDist;
        }

        private Vector3 SanitizeAimDirection(Vector3 dir)
        {
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f)
            {
                dir = transform.forward;
                dir.y = 0f;
            }
            return dir.sqrMagnitude > 0.001f ? dir.normalized : new Vector3(_pitch.GetAttackDirectionX(_agent.TeamSide), 0f, 0f);
        }
    }
}
