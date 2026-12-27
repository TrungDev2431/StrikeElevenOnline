using System;
using System.Collections.Generic;
using StrikeEleven.AI;
using StrikeEleven.Ball;
using StrikeEleven.Config;
using StrikeEleven.Player;
using UnityEngine;

namespace StrikeEleven.Core
{
    public class TeamManager : MonoBehaviour, ITeamContext
    {
        [SerializeField] private List<PlayerAgent> _players = new List<PlayerAgent>(5);
        [SerializeField] private TeamSide _side;
        [SerializeField] private bool _isHumanTeam;
        [SerializeField] private TeamManager _opponent;
        [SerializeField] private BallPhysics _ball;
        [SerializeField] private PitchConfigSO _pitch;
        [SerializeField] private PlayerStatsSO _stats;
        [SerializeField] private PlayerInputBrain _inputBrain;
        private IPlayerBrain _customHumanBrain;
        private readonly List<PlayerAgent> _defenseCandidates = new List<PlayerAgent>(4);

        public TeamSide Side => _side;
        public bool IsHumanTeam => _isHumanTeam;
        public bool IsMatchPlayable { get; private set; }
        public IReadOnlyList<PlayerAgent> Players => _players;
        public PlayerAgent ActivePlayer { get; private set; }
        public PlayerInputBrain InputBrain => _inputBrain;
        public PlayerInputBrain ActiveInputBrain => (_customHumanBrain as PlayerInputBrain) ?? _inputBrain;
        private IPlayerBrain ActiveHumanBrain => _customHumanBrain ?? _inputBrain;
        public PlayerAgent BallCarrier => _ball != null && _ball.CurrentOwner != null && _ball.CurrentOwner.TeamSide == _side
            ? _ball.CurrentOwner
            : null;

        public event Action<PlayerAgent> OnActivePlayerChanged;

        public void Initialize(
            TeamSide side,
            bool isHumanTeam,
            TeamManager opponent,
            BallPhysics ball,
            PitchConfigSO pitch,
            PlayerStatsSO stats,
            PlayerInputBrain inputBrain)
        {
            _side = side;
            _isHumanTeam = isHumanTeam;
            _opponent = opponent;
            _ball = ball;
            _pitch = pitch;
            _stats = stats;
            _inputBrain = inputBrain;
        }

        public void SetOpponent(TeamManager opponent)
        {
            _opponent = opponent;
        }

        public void RegisterPlayers(List<PlayerAgent> players)
        {
            _players = new List<PlayerAgent>(players);
        }

        public void SetMatchPlayable(bool playable)
        {
            IsMatchPlayable = playable;
        }

        public void ResetFormation()
        {
            for (int i = 0; i < _players.Count; i++)
            {
                if (_players[i] == null) continue;
                _players[i].RestoreDefaultAIBrain();
                _players[i].DefensiveRole = DefensiveAssignment.None;
                _players[i].ResetToKickoff();
            }

            ActivePlayer = null;

            if (_isHumanTeam)
            {
                PlayerAgent starter = FindByRole(PlayerRole.Forward) ?? (_players.Count > 0 ? _players[0] : null);
                if (starter != null) ForceActivePlayer(starter);
            }
        }

        public void SetHumanMode(bool isHuman, IPlayerBrain customBrain = null)
        {
            _isHumanTeam = isHuman;
            _customHumanBrain = isHuman ? customBrain : null;

            if (!isHuman && ActivePlayer != null)
            {
                ActivePlayer.RestoreDefaultAIBrain();
                ActivePlayer = null;
            }
            else if (isHuman && ActivePlayer == null)
            {
                PlayerAgent starter = FindByRole(PlayerRole.Forward) ?? (_players.Count > 0 ? _players[0] : null);
                if (starter != null) ForceActivePlayer(starter);
            }
            else if (isHuman && ActivePlayer != null && ActivePlayer.ActiveBrain != ActiveHumanBrain)
            {
                ActivePlayer.SetBrain(ActiveHumanBrain);
            }
        }

        public void SetCelebrating(bool celebrating)
        {
            for (int i = 0; i < _players.Count; i++)
            {
                if (_players[i] != null) _players[i].SetCelebrating(celebrating);
            }
        }

        public int GetPlayerIndex(PlayerAgent agent)
        {
            return _players.IndexOf(agent);
        }

        public void ForceActivePlayer(PlayerAgent target)
        {
            IPlayerBrain humanBrain = ActiveHumanBrain;
            if (!_isHumanTeam || target == null || humanBrain == null) return;
            if (ActivePlayer == target && target.ActiveBrain == humanBrain) return;

            if (ActivePlayer != null && ActivePlayer != target)
            {
                ActivePlayer.RestoreDefaultAIBrain();
            }

            ActivePlayer = target;
            ActivePlayer.SetBrain(humanBrain);
            OnActivePlayerChanged?.Invoke(ActivePlayer);
        }

        public void NotifyPassSent(PlayerAgent receiver)
        {
            if (_isHumanTeam && receiver != null && receiver.TeamSide == _side && receiver.Role != PlayerRole.Goalkeeper)
            {
                ForceActivePlayer(receiver);
            }
        }

        public void NotifyPossessionGained(PlayerAgent owner)
        {
            if (owner == null || owner.TeamSide != _side) return;
            // Giu GoalkeeperAI hoat dong de tu dong giu bong 1.2s va phat bong cho dong doi
            if (owner.Role == PlayerRole.Goalkeeper) return;
            if (_isHumanTeam)
            {
                ForceActivePlayer(owner);
            }
        }

        public bool SwitchToBestDefender(PlayerAgent exclude = null)
        {
            if (!_isHumanTeam || _ball == null) return false;

            Vector3 refPos = _ball.Position + _ball.Velocity * 0.25f;
            PlayerAgent best = null;
            float bestDist = float.MaxValue;

            for (int i = 0; i < _players.Count; i++)
            {
                PlayerAgent p = _players[i];
                if (p == null || p == exclude || p.Role == PlayerRole.Goalkeeper) continue;

                float d = Vector3.Distance(p.transform.position, refPos);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = p;
                }
            }

            if (best == null && exclude == null)
            {
                best = FindByRole(PlayerRole.Goalkeeper);
            }

            if (best != null)
            {
                ForceActivePlayer(best);
                return true;
            }
            return false;
        }

        public bool CommandTeammateForwardRun(PlayerAgent carrier, Vector3 aimDir)
        {
            if (_pitch == null) return false;
            int attackX = _pitch.GetAttackDirectionX(_side);

            PlayerAgent bestRunner = null;
            float bestScore = float.MinValue;

            for (int i = 0; i < _players.Count; i++)
            {
                PlayerAgent mate = _players[i];
                if (mate == null || mate == carrier || mate.Role == PlayerRole.Goalkeeper) continue;

                Vector3 toMate = mate.transform.position - carrier.transform.position;
                toMate.y = 0f;
                float dist = toMate.magnitude;
                if (dist < 2.2f || dist > 26f) continue;

                float align = Vector3.Dot(aimDir, toMate / dist);
                float forwardBonus = (mate.transform.position.x - carrier.transform.position.x) * attackX;
                float score = align * 40f + forwardBonus * 1.8f - dist * 0.5f;

                if (score > bestScore)
                {
                    bestScore = score;
                    bestRunner = mate;
                }
            }

            if (bestRunner == null) return false;

            OutfieldAIBrain ai = bestRunner.GetComponent<OutfieldAIBrain>();
            if (ai != null)
            {
                ai.CommandForwardRun(3.0f);
                bestRunner.ShowForwardRunBadge(3.0f);
                return true;
            }
            return false;
        }

        public PlayerAgent FindByRole(PlayerRole role)
        {
            for (int i = 0; i < _players.Count; i++)
            {
                if (_players[i] != null && _players[i].Role == role) return _players[i];
            }
            return null;
        }

        public void RefreshDefensiveAssignments()
        {
            if (_ball == null) return;

            bool teamHasBall = BallCarrier != null;
            for (int i = 0; i < _players.Count; i++)
            {
                if (_players[i] != null) _players[i].DefensiveRole = DefensiveAssignment.None;
            }

            if (teamHasBall) return;

            _defenseCandidates.Clear();
            for (int i = 0; i < _players.Count; i++)
            {
                PlayerAgent p = _players[i];
                if (p == null || p.Role == PlayerRole.Goalkeeper || p.IsHumanControlled) continue;
                _defenseCandidates.Add(p);
            }

            Vector3 ballPos = _ball.Position;
            // Zero-GC insertion sort by squared distance to ball
            for (int i = 1; i < _defenseCandidates.Count; i++)
            {
                PlayerAgent key = _defenseCandidates[i];
                float keyDist = (_defenseCandidates[i].transform.position - ballPos).sqrMagnitude;
                int j = i - 1;
                while (j >= 0 && (_defenseCandidates[j].transform.position - ballPos).sqrMagnitude > keyDist)
                {
                    _defenseCandidates[j + 1] = _defenseCandidates[j];
                    j--;
                }
                _defenseCandidates[j + 1] = key;
            }

            for (int i = 0; i < _defenseCandidates.Count; i++)
            {
                if (i == 0) _defenseCandidates[i].DefensiveRole = DefensiveAssignment.PrimaryPresser;
                else if (i == 1) _defenseCandidates[i].DefensiveRole = DefensiveAssignment.SecondaryCover;
                else _defenseCandidates[i].DefensiveRole = DefensiveAssignment.ZonalMarker;
            }
        }

        private void Update()
        {
            if (!IsMatchPlayable || _ball == null) return;
            RefreshDefensiveAssignments();
        }
    }
}
