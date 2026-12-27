using UnityEngine;

namespace StrikeEleven.Config
{
    [CreateAssetMenu(fileName = "BallPhysicsConfig", menuName = "StrikeEleven/Config/Ball Physics Config")]
    public class BallPhysicsConfigSO : ScriptableObject
    {
        [Header("Thuoc tinh bong")]
        public float Radius = 0.22f;
        public float Mass = 0.45f;
        public float GroundDamping = 1.35f;
        public float AirDamping = 0.28f;
        public float AngularDamping = 1.1f;
        public float GroundCheckHeight = 0.30f;

        [Header("Hieu ung Magnus & Gioi han")]
        public float MagnusCoefficient = 0.105f;
        public float MaxSpeed = 44f;
        public float MaxSpinRadPerSec = 32f;

        [Header("Touch-Based Decoupled Dribble (10A)")]
        public float DribbleOffsetForward = 0.85f;
        public float DribbleSpringStiffness = 58f;
        public float DribbleSpringDamping = 9.5f;
        public float DribbleMaxStretch = 2.1f;
        public float TouchStrideInterval = 0.28f;
        public float TouchLeadJockey = 0.62f;
        public float TouchLeadJog = 1.05f;
        public float TouchLeadSprint = 1.58f;
        public float TouchLeadKnockOn = 2.55f;
        public float SoftControlMaxDistance = 2.15f;
        public float KnockOnMaxDistance = 3.10f;
        public float FirstTouchDamping = 0.32f;

        [Header("Possession Lockout")]
        public float KickImmunitySeconds = 0.22f;
        public float TackleStealImmunitySeconds = 0.35f;

        [Header("Toc do Chuyen / Choc khe / Sut")]
        public float MinPassSpeed = 10.5f;
        public float MaxPassSpeed = 20.5f;
        public float MinThroughSpeed = 12.5f;
        public float MaxThroughSpeed = 23.5f;
        public float MinLobSpeed = 12.0f;
        public float MaxLobSpeed = 20.0f;
        public float LobUpwardRatio = 0.58f;
        public float JockeySpeedMultiplier = 0.72f;
        public float MinShotSpeed = 18.5f;
        public float MaxShotSpeed = 30.5f;
        public float PowerDriveMinSpeed = 28.0f;
        public float PowerDriveMaxSpeed = 42.0f;
        public float PowerDriveKnuckleStrength = 3.2f;
        public float LowDrivenMaxHeightVel = 0.85f;
        public float FinesseSpeedMultiplier = 0.90f;
        public float FinesseSpinRadPerSec = 26.0f;

        [Header("Hieu ung hinh anh")]
        public float TrailMinSpeed = 11.5f;
    }
}
