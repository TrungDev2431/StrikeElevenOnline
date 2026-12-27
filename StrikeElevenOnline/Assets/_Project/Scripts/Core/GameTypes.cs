using UnityEngine;

namespace StrikeEleven.Core
{
    public enum TeamSide
    {
        Home = 0, // Doi Xanh (nguoi choi) — tan cong ve +X
        Away = 1  // Doi Do (AI) — tan cong ve -X
    }

    public enum PlayerRole
    {
        Goalkeeper = 0,
        Defender = 1,
        MidfielderLeft = 2,
        MidfielderRight = 3,
        Forward = 4
    }

    public enum MatchState
    {
        PreMatchCountdown = 0,
        KickOff = 1,
        Playing = 2,
        GoalCelebration = 3,
        ResetPositions = 4,
        FullTime = 5,
        TrophyCeremony = 6,
        GoldenGoal = 7
    }

    public enum KickType
    {
        GroundPass = 0,
        ThroughBall = 1,
        PowerShot = 2,
        FinesseShot = 3,
        GkClear = 4,
        TackleDeflect = 5,
        LobPass = 6,
        LoftedThroughBall = 7,
        PowerDriveFD = 8,
        LowDrivenDD = 9
    }

    public enum BallControlMode
    {
        FreeBall = 0,
        TouchDribble = 1,
        GkHands = 2
    }

    public enum PitchBoundsMode
    {
        ArcadeWalls = 0,  // Mac dinh 5v5: tuong vo hinh nay nhe giu nhip do cao
        QuickOutReset = 1 // Dua bong nhanh vao giua san gan bien sau 1 giay
    }

    public enum DefensiveAssignment
    {
        None = 0,
        PrimaryPresser = 1,
        SecondaryCover = 2,
        ZonalMarker = 3
    }

    public struct PlayerCommand
    {
        public Vector2 MoveInput;
        public bool SprintHeld;
        public bool ContainHeld;
        public bool SwitchOrRunPressed;
        public bool TacklePressed;
    }
}
