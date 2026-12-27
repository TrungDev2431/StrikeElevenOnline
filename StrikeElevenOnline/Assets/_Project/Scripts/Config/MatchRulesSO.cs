using UnityEngine;

namespace StrikeEleven.Config
{
    [CreateAssetMenu(fileName = "MatchRules", menuName = "StrikeEleven/Config/Match Rules")]
    public class MatchRulesSO : ScriptableObject
    {
        public float MatchDurationSeconds = 180f;
        public float CountdownSeconds = 2.5f;
        public float GoalCelebrationSeconds = 2.8f;

        [Header("Ket thuc & Trao cup (10F)")]
        public float TrophyCeremonySeconds = 7.5f;
        public bool EnableGoldenGoalOnDraw = true;
        public float GoldenGoalDurationSeconds = 45f;

        [Header("Game Feel")]
        public float HitStopSeconds = 0.045f;
        public float HitStopTimeScale = 0.12f;
        public float HeavyShotImpulse = 0.35f;
        public float PowerDriveImpulse = 0.62f;
        public float PowerDriveHitStopSeconds = 0.065f;
        public float GoalImpulse = 0.85f;
        public float PostHitImpulse = 0.45f;
    }
}
