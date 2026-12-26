using UnityEngine;

namespace StrikeEleven.Config
{
    [CreateAssetMenu(fileName = "PlayerStats", menuName = "StrikeEleven/Config/Player Stats")]
    public class PlayerStatsSO : ScriptableObject
    {
        [Header("Di chuyen & Xoay nguoi")]
        public float MoveSpeed = 6.2f;
        public float SprintSpeed = 8.9f;
        public float CarrySpeedMultiplier = 0.91f;
        public float Acceleration = 28f;
        public float Deceleration = 24f;
        public float TurnSpeedDeg = 760f;

        [Header("The luc (Stamina)")]
        public float MaxStamina = 100f;
        public float SprintDrainPerSec = 25f;
        public float RegenPerSec = 16f;
        public float ExhaustedRecoverThreshold = 22f;

        [Header("Tranh chap & Giu bong")]
        public float TackleSpeed = 12.5f;
        public float TackleDuration = 0.28f;
        public float TackleCooldown = 0.85f;
        public float TackleRadius = 1.4f;
        public float StunDuration = 0.55f;
        public float DribblePickupRadius = 1.15f;
        public float ControlMaxBallHeight = 1.65f;

        [Header("Power Bar & Chuyen nguoi")]
        public float MaxChargeTime = 0.85f;
        public float PostSwitchGraceSeconds = 0.15f;

        [Header("Thu mon (GK)")]
        public float GkMoveSpeed = 6.6f;
        public float GkDiveImpulse = 11.8f;
        public float GkDiveCooldown = 1.05f;
        public float GkCatchRadius = 1.5f;
        public float GkHoldDuration = 1.2f;
    }
}
