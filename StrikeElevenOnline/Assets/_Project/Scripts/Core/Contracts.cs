using System.Collections.Generic;
using StrikeEleven.Player;
using UnityEngine;

namespace StrikeEleven.Core
{
    public interface IPlayerBrain
    {
        void Bind(PlayerAgent agent);
        void OnActivated();
        void OnDeactivated();
        void Tick(float deltaTime);
        void ResetState();
        bool IsHumanControlled { get; }
        float ChargeNormalized { get; }
        bool IsCharging { get; }
        bool IsFinesseModifierHeld { get; }
    }

    public interface ITeamContext
    {
        TeamSide Side { get; }
        bool IsMatchPlayable { get; }
        IReadOnlyList<PlayerAgent> Players { get; }
        PlayerAgent BallCarrier { get; }
        void NotifyPassSent(PlayerAgent receiver);
        void NotifyPossessionGained(PlayerAgent owner);
        bool SwitchToBestDefender(PlayerAgent exclude = null);
        bool CommandTeammateForwardRun(PlayerAgent carrier, Vector3 aimDir);
    }
}
