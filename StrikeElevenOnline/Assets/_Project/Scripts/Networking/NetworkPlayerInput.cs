using Unity.Netcode;
using UnityEngine;

namespace StrikeEleven.Networking
{
    public struct NetworkPlayerInput : INetworkSerializable
    {
        public const ushort FlagSprint = 1 << 0;
        public const ushort FlagJockey = 1 << 1;
        public const ushort FlagContain = 1 << 2;
        public const ushort FlagSwitchOrRunPressed = 1 << 3;
        public const ushort FlagTacklePressed = 1 << 4;
        public const ushort FlagFinesseHeld = 1 << 5;
        public const ushort FlagIsCharging = 1 << 6;
        public const ushort FlagPowerShotHeld = 1 << 7;

        public Vector2 Move;
        public ushort Flags;
        public byte ReleasedAction;
        public float ReleasedPower01;
        public float ChargeNormalized;

        public bool Sprint => (Flags & FlagSprint) != 0;
        public bool Jockey => (Flags & FlagJockey) != 0;
        public bool Contain => (Flags & FlagContain) != 0;
        public bool SwitchOrRunPressed => (Flags & FlagSwitchOrRunPressed) != 0;
        public bool TacklePressed => (Flags & FlagTacklePressed) != 0;
        public bool FinesseHeld => (Flags & FlagFinesseHeld) != 0;
        public bool IsCharging => (Flags & FlagIsCharging) != 0;
        public bool PowerShotHeld => (Flags & FlagPowerShotHeld) != 0;

        public void SetFlag(ushort flag, bool value)
        {
            if (value) Flags |= flag;
            else Flags &= (ushort)~flag;
        }

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Move);
            serializer.SerializeValue(ref Flags);
            serializer.SerializeValue(ref ReleasedAction);
            serializer.SerializeValue(ref ReleasedPower01);
            serializer.SerializeValue(ref ChargeNormalized);
        }
    }

    public struct MatchPoseSnapshot : INetworkSerializable
    {
        public const int TotalPlayers = 10;

        public Vector3 BallPos;
        public Quaternion BallRot;
        public Vector3 BallVel;
        public Vector3[] PlayerPositions;
        public float[] PlayerYaws;
        public sbyte ActiveHomeIdx;
        public sbyte ActiveAwayIdx;

        public void EnsureArrays()
        {
            if (PlayerPositions == null || PlayerPositions.Length != TotalPlayers)
            {
                PlayerPositions = new Vector3[TotalPlayers];
            }
            if (PlayerYaws == null || PlayerYaws.Length != TotalPlayers)
            {
                PlayerYaws = new float[TotalPlayers];
            }
        }

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            EnsureArrays();
            serializer.SerializeValue(ref BallPos);
            serializer.SerializeValue(ref BallRot);
            serializer.SerializeValue(ref BallVel);
            for (int i = 0; i < TotalPlayers; i++)
            {
                serializer.SerializeValue(ref PlayerPositions[i]);
                serializer.SerializeValue(ref PlayerYaws[i]);
            }
            serializer.SerializeValue(ref ActiveHomeIdx);
            serializer.SerializeValue(ref ActiveAwayIdx);
        }
    }
}
