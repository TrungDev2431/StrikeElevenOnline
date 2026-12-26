using StrikeEleven.Core;
using UnityEngine;

namespace StrikeEleven.Config
{
    [CreateAssetMenu(fileName = "PitchConfig", menuName = "StrikeEleven/Config/Pitch Config")]
    public class PitchConfigSO : ScriptableObject
    {
        [Header("Kich thuoc san (48m x 30m)")]
        public float HalfLength = 24f;
        public float HalfWidth = 15f;
        public float CenterCircleRadius = 4.5f;

        [Header("Khung thanh")]
        public float GoalWidth = 5.2f;
        public float GoalHeight = 2.2f;
        public float GoalDepth = 2.0f;
        public float PostThickness = 0.22f;
        public float NetWallThickness = 0.35f;

        [Header("Vong cam")]
        public float PenaltyBoxLength = 7.5f;
        public float PenaltyBoxWidth = 14f;

        [Header("Luat bien san")]
        public PitchBoundsMode BoundsMode = PitchBoundsMode.ArcadeWalls;
        public float OutResetDelay = 1.0f;

        public int GetAttackDirectionX(TeamSide team)
        {
            return team == TeamSide.Home ? 1 : -1;
        }

        public Vector3 GetDefendedGoalCenter(TeamSide defendingTeam)
        {
            float x = defendingTeam == TeamSide.Home ? -HalfLength : HalfLength;
            return new Vector3(x, 0f, 0f);
        }

        public Vector3 GetTargetGoalCenter(TeamSide attackingTeam)
        {
            float x = attackingTeam == TeamSide.Home ? HalfLength : -HalfLength;
            return new Vector3(x, 0f, 0f);
        }

        public Vector3 ClampToPitch(Vector3 pos, float margin = 0.6f)
        {
            pos.x = Mathf.Clamp(pos.x, -HalfLength + margin, HalfLength - margin);
            pos.z = Mathf.Clamp(pos.z, -HalfWidth + margin, HalfWidth - margin);
            return pos;
        }

        public Vector3 ClampToPenaltyBox(Vector3 pos, TeamSide defendingTeam, float margin = 0.55f)
        {
            float halfBoxZ = PenaltyBoxWidth * 0.5f - margin;
            pos.z = Mathf.Clamp(pos.z, -halfBoxZ, halfBoxZ);

            if (defendingTeam == TeamSide.Home)
            {
                pos.x = Mathf.Clamp(pos.x, -HalfLength + margin, -HalfLength + PenaltyBoxLength - margin);
            }
            else
            {
                pos.x = Mathf.Clamp(pos.x, HalfLength - PenaltyBoxLength + margin, HalfLength - margin);
            }
            return pos;
        }

        public Vector3 GetKickoffPosition(TeamSide team, PlayerRole role)
        {
            float dir = GetAttackDirectionX(team);
            float zFlip = team == TeamSide.Home ? 1f : -1f;

            return role switch
            {
                PlayerRole.Goalkeeper => new Vector3(-dir * (HalfLength - 1.8f), 0f, 0f),
                PlayerRole.Defender => new Vector3(-dir * 14.5f, 0f, 0f),
                PlayerRole.MidfielderLeft => new Vector3(-dir * 6.5f, 0f, 7.2f * zFlip),
                PlayerRole.MidfielderRight => new Vector3(-dir * 6.5f, 0f, -7.2f * zFlip),
                PlayerRole.Forward => team == TeamSide.Home ? new Vector3(-1.6f, 0f, 0f) : new Vector3(2.8f, 0f, 0f),
                _ => Vector3.zero
            };
        }
    }
}
