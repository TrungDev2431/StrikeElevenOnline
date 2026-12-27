using StrikeEleven.Ball;
using StrikeEleven.Core;
using StrikeEleven.Player;
using StrikeEleven.UI;
using Unity.Netcode;
using UnityEngine;

namespace StrikeEleven.Networking
{
    [RequireComponent(typeof(NetworkObject))]
    public class NetworkMatchBridge : NetworkBehaviour
    {
        private const float PoseSendInterval = 1f / 25f;
        private const float InputSendInterval = 1f / 30f;
        private const float SnapDistanceThreshold = 6.0f;

        [SerializeField] private MatchManager _matchManager;
        [SerializeField] private TeamManager _homeTeam;
        [SerializeField] private TeamManager _awayTeam;
        [SerializeField] private BallPhysics _ball;
        [SerializeField] private PlayerInputBrain _localInput;
        [SerializeField] private NetworkInputBrain _remoteAwayBrain;
        [SerializeField] private MatchHUD _hud;

        public NetworkVariable<int> HomeScore = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        public NetworkVariable<int> AwayScore = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        public NetworkVariable<int> HomeShots = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        public NetworkVariable<int> AwayShots = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        public NetworkVariable<float> TimeRemaining = new NetworkVariable<float>(180f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        public NetworkVariable<int> MatchStateInt = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        public NetworkVariable<bool> RemotePlayerConnected = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        private MatchPoseSnapshot _targetSnapshot;
        private BroadcastCameraTarget _cameraTarget;
        private MatchRadarHUD _radarHud;
        private bool _hasSnapshot;
        private float _poseTimer;
        private float _inputTimer;

        private PlayerInputBrain.ChargeAction _clientChargeAction = PlayerInputBrain.ChargeAction.None;
        private float _clientChargeTimer;
        private bool _clientQUsedForLoft;
        private bool _clientSwitchHeldPrev;
        private bool _clientPendingSwitch;
        private bool _clientPendingTackle;
        private byte _clientPendingReleaseAction;
        private float _clientPendingReleasePower;

        public void Configure(
            MatchManager matchManager,
            TeamManager homeTeam,
            TeamManager awayTeam,
            BallPhysics ball,
            PlayerInputBrain localInput,
            NetworkInputBrain remoteAwayBrain,
            MatchHUD hud)
        {
            _matchManager = matchManager;
            _homeTeam = homeTeam;
            _awayTeam = awayTeam;
            _ball = ball;
            _localInput = localInput;
            _remoteAwayBrain = remoteAwayBrain;
            _hud = hud;
        }

        private void Awake()
        {
            if (_matchManager == null) _matchManager = FindFirstObjectByType<MatchManager>();
            if (_ball == null) _ball = FindFirstObjectByType<BallPhysics>();
            if (_localInput == null) _localInput = FindFirstObjectByType<PlayerInputBrain>();
            if (_remoteAwayBrain == null) _remoteAwayBrain = FindFirstObjectByType<NetworkInputBrain>();
            if (_hud == null) _hud = FindFirstObjectByType<MatchHUD>();
            if (_homeTeam == null && _matchManager != null) _homeTeam = _matchManager.HomeTeam;
            if (_awayTeam == null && _matchManager != null) _awayTeam = _matchManager.AwayTeam;
            _cameraTarget = FindFirstObjectByType<BroadcastCameraTarget>();
            _radarHud = FindFirstObjectByType<MatchRadarHUD>();
            _targetSnapshot.EnsureArrays();
        }

        public override void OnNetworkSpawn()
        {
            if (IsServer)
            {
                if (NetworkManager != null)
                {
                    NetworkManager.OnClientConnectedCallback += HandleServerClientConnected;
                    NetworkManager.OnClientDisconnectCallback += HandleServerClientDisconnected;
                }
                if (_matchManager != null)
                {
                    _matchManager.OnGoalScoredEvent += HandleGoalScored;
                    _matchManager.StartNewMatch();
                }
                if (_ball != null)
                {
                    _ball.OnBallKicked += HandleBallKicked;
                }
                PushServerHudState(force: true);
                _hud?.SetOnlineStatus(VietnameseStrings.OnlineHosting);
            }
            else if (IsClient)
            {
                if (_matchManager != null) _matchManager.IsClientProxyMode = true;
                _homeTeam?.SetMatchPlayable(false);
                _awayTeam?.SetMatchPlayable(false);
                _ball?.SetKinematicProxy(true);
                SetSquadKinematic(_homeTeam, true);
                SetSquadKinematic(_awayTeam, true);

                _hud?.HideTitleMenu();
                _hud?.SetOnlineStatus(VietnameseStrings.OnlineClientConnected);
                _cameraTarget?.SetTrackedTeam(_awayTeam);

                HomeScore.OnValueChanged += OnHudVarChangedInt;
                AwayScore.OnValueChanged += OnHudVarChangedInt;
                HomeShots.OnValueChanged += OnHudVarChangedInt;
                AwayShots.OnValueChanged += OnHudVarChangedInt;
                TimeRemaining.OnValueChanged += OnHudVarChangedFloat;
                MatchStateInt.OnValueChanged += OnHudVarChangedInt;

                ApplyClientHudFromVars();
            }
        }

        public override void OnNetworkDespawn()
        {
            if (NetworkManager != null)
            {
                NetworkManager.OnClientConnectedCallback -= HandleServerClientConnected;
                NetworkManager.OnClientDisconnectCallback -= HandleServerClientDisconnected;
            }
            if (_matchManager != null)
            {
                _matchManager.OnGoalScoredEvent -= HandleGoalScored;
                _matchManager.IsClientProxyMode = false;
            }
            if (_ball != null)
            {
                _ball.OnBallKicked -= HandleBallKicked;
                _ball.SetKinematicProxy(false);
            }

            HomeScore.OnValueChanged -= OnHudVarChangedInt;
            AwayScore.OnValueChanged -= OnHudVarChangedInt;
            HomeShots.OnValueChanged -= OnHudVarChangedInt;
            AwayShots.OnValueChanged -= OnHudVarChangedInt;
            TimeRemaining.OnValueChanged -= OnHudVarChangedFloat;
            MatchStateInt.OnValueChanged -= OnHudVarChangedInt;

            SetSquadKinematic(_homeTeam, false);
            SetSquadKinematic(_awayTeam, false);
            _awayTeam?.SetHumanMode(false, null);
            _cameraTarget?.SetTrackedTeam(_homeTeam);
            _radarHud?.SetClientActiveAwayIndex(-1);
            _hud?.UpdateClientPlayerHud(null, false, 0f, false);
            _hasSnapshot = false;
        }

        private void HandleServerClientConnected(ulong clientId)
        {
            if (!IsServer || NetworkManager == null) return;
            if (clientId == NetworkManager.LocalClientId) return;

            _awayTeam?.SetHumanMode(true, _remoteAwayBrain);
            RemotePlayerConnected.Value = true;
            _hud?.SetOnlineStatus(VietnameseStrings.OnlineP2Joined);
        }

        private void HandleServerClientDisconnected(ulong clientId)
        {
            if (!IsServer || NetworkManager == null) return;
            if (clientId == NetworkManager.LocalClientId) return;

            _awayTeam?.SetHumanMode(false, null);
            RemotePlayerConnected.Value = false;
            _hud?.SetOnlineStatus(VietnameseStrings.OnlineP2Left);
        }

        private void HandleGoalScored(TeamSide scoringTeam)
        {
            if (!IsServer) return;
            PushServerHudState(force: true);
            PlayGoalPresentationRpc((byte)scoringTeam);
        }

        private void HandleBallKicked(Vector3 pos, KickType type, float power01)
        {
            if (!IsServer) return;
            PlayKickPresentationRpc((byte)type, power01);
        }

        private void Update()
        {
            if (!IsSpawned) return;

            if (IsServer)
            {
                PushServerHudState(force: false);
                _poseTimer += Time.unscaledDeltaTime;
                if (_poseTimer >= PoseSendInterval)
                {
                    _poseTimer = 0f;
                    BroadcastPoseSnapshot();
                }
            }
            else if (IsClient)
            {
                InterpolateClientProxies(Time.deltaTime);
                CaptureAndSendClientInput(Time.unscaledDeltaTime);
            }
        }

        private void PushServerHudState(bool force)
        {
            if (_matchManager == null) return;
            if (force || HomeScore.Value != _matchManager.HomeScore) HomeScore.Value = _matchManager.HomeScore;
            if (force || AwayScore.Value != _matchManager.AwayScore) AwayScore.Value = _matchManager.AwayScore;
            if (force || HomeShots.Value != _matchManager.HomeShots) HomeShots.Value = _matchManager.HomeShots;
            if (force || AwayShots.Value != _matchManager.AwayShots) AwayShots.Value = _matchManager.AwayShots;
            if (force || MatchStateInt.Value != (int)_matchManager.State) MatchStateInt.Value = (int)_matchManager.State;

            if (force || Mathf.Abs(TimeRemaining.Value - _matchManager.TimeRemaining) >= 0.1f)
            {
                TimeRemaining.Value = _matchManager.TimeRemaining;
            }
        }

        private void BroadcastPoseSnapshot()
        {
            _targetSnapshot.EnsureArrays();
            if (_ball != null)
            {
                _targetSnapshot.BallPos = _ball.transform.position;
                _targetSnapshot.BallRot = _ball.transform.rotation;
                _targetSnapshot.BallVel = _ball.Velocity;
            }

            WriteTeamToSnapshot(_homeTeam, 0);
            WriteTeamToSnapshot(_awayTeam, 5);
            _targetSnapshot.ActiveHomeIdx = _homeTeam != null ? (sbyte)_homeTeam.GetPlayerIndex(_homeTeam.ActivePlayer) : (sbyte)-1;
            _targetSnapshot.ActiveAwayIdx = _awayTeam != null ? (sbyte)_awayTeam.GetPlayerIndex(_awayTeam.ActivePlayer) : (sbyte)-1;

            BroadcastPoseSnapshotRpc(_targetSnapshot);
        }

        private void WriteTeamToSnapshot(TeamManager team, int offset)
        {
            if (team == null) return;
            var players = team.Players;
            for (int i = 0; i < 5 && i < players.Count; i++)
            {
                PlayerAgent p = players[i];
                if (p == null) continue;
                _targetSnapshot.PlayerPositions[offset + i] = p.transform.position;
                _targetSnapshot.PlayerYaws[offset + i] = p.transform.eulerAngles.y;
            }
        }

        [Rpc(SendTo.NotServer)]
        private void BroadcastPoseSnapshotRpc(MatchPoseSnapshot snapshot)
        {
            _targetSnapshot = snapshot;
            _targetSnapshot.EnsureArrays();
            _hasSnapshot = true;
        }

        [Rpc(SendTo.NotServer)]
        private void PlayGoalPresentationRpc(byte scoringTeamByte)
        {
            _matchManager?.PlayGoalPresentation((TeamSide)scoringTeamByte);
        }

        [Rpc(SendTo.NotServer)]
        private void PlayKickPresentationRpc(byte kickTypeByte, float power01)
        {
            _matchManager?.PlayKickPresentation((KickType)kickTypeByte, power01);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        private void SubmitClientInputRpc(NetworkPlayerInput input)
        {
            _remoteAwayBrain?.SubmitInput(input);
        }

        private void InterpolateClientProxies(float dt)
        {
            if (!_hasSnapshot) return;
            float blend = 1f - Mathf.Exp(-18f * Mathf.Max(0.001f, dt));

            if (_ball != null)
            {
                float d = Vector3.Distance(_ball.transform.position, _targetSnapshot.BallPos);
                Vector3 nextPos = d > SnapDistanceThreshold
                    ? _targetSnapshot.BallPos
                    : Vector3.Lerp(_ball.transform.position, _targetSnapshot.BallPos, blend);
                Quaternion nextRot = d > SnapDistanceThreshold
                    ? _targetSnapshot.BallRot
                    : Quaternion.Slerp(_ball.transform.rotation, _targetSnapshot.BallRot, blend);
                _ball.transform.SetPositionAndRotation(nextPos, nextRot);
            }

            ApplyTeamSnapshot(_homeTeam, 0, -1, blend);
            ApplyTeamSnapshot(_awayTeam, 5, _targetSnapshot.ActiveAwayIdx, blend);
        }

        private void ApplyTeamSnapshot(TeamManager team, int offset, int activeIdx, float blend)
        {
            if (team == null) return;
            var players = team.Players;
            for (int i = 0; i < 5 && i < players.Count; i++)
            {
                PlayerAgent p = players[i];
                if (p == null) continue;

                Vector3 targetPos = _targetSnapshot.PlayerPositions[offset + i];
                Quaternion targetRot = Quaternion.Euler(0f, _targetSnapshot.PlayerYaws[offset + i], 0f);
                float d = Vector3.Distance(p.transform.position, targetPos);
                Vector3 nextPos = d > SnapDistanceThreshold
                    ? targetPos
                    : Vector3.Lerp(p.transform.position, targetPos, blend);
                Quaternion nextRot = d > SnapDistanceThreshold
                    ? targetRot
                    : Quaternion.Slerp(p.transform.rotation, targetRot, blend);
                p.transform.SetPositionAndRotation(nextPos, nextRot);
                p.SetActiveRingVisible(i == activeIdx);
            }
        }

        private void CaptureAndSendClientInput(float dt)
        {
            if (_localInput == null) return;

            bool switchHeld = _localInput.IsSwitchHeld();
            bool switchPressed = _localInput.WasSwitchPressed();
            bool switchReleased = _clientSwitchHeldPrev && !switchHeld;
            _clientSwitchHeldPrev = switchHeld;

            bool awayHasBall = false;
            float maxCharge = 0.75f;
            Transform activeAwayTransform = null;
            if (_awayTeam != null && _hasSnapshot && _targetSnapshot.ActiveAwayIdx >= 0 && _targetSnapshot.ActiveAwayIdx < _awayTeam.Players.Count)
            {
                PlayerAgent activeAway = _awayTeam.Players[_targetSnapshot.ActiveAwayIdx];
                if (activeAway != null)
                {
                    activeAwayTransform = activeAway.transform;
                    if (activeAway.Stats != null) maxCharge = Mathf.Max(0.1f, activeAway.Stats.MaxChargeTime);
                    if (_ball != null)
                    {
                        awayHasBall = Vector3.Distance(activeAway.transform.position, _ball.transform.position) < 1.35f;
                    }
                }
            }
            _radarHud?.SetClientActiveAwayIndex(_hasSnapshot ? _targetSnapshot.ActiveAwayIdx : -1);
            float chargeNorm = _clientChargeAction != PlayerInputBrain.ChargeAction.None
                ? Mathf.Clamp01(_clientChargeTimer / maxCharge)
                : 0f;
            _hud?.UpdateClientPlayerHud(activeAwayTransform, _clientChargeAction != PlayerInputBrain.ChargeAction.None, chargeNorm, _localInput.IsFinesseModifierHeld, _clientChargeAction);

            if (switchPressed && !awayHasBall) _clientPendingSwitch = true;
            if (switchReleased)
            {
                if (awayHasBall && !_clientQUsedForLoft) _clientPendingSwitch = true;
                _clientQUsedForLoft = false;
            }

            if (!awayHasBall && _localInput.WasShootPressed())
            {
                _clientPendingTackle = true;
            }

            if (_clientChargeAction == PlayerInputBrain.ChargeAction.None)
            {
                if (awayHasBall)
                {
                    if (_localInput.WasShootPressed())
                    {
                        _clientChargeAction = _localInput.IsPowerShotModifierHeld
                            ? PlayerInputBrain.ChargeAction.PowerDriveShot
                            : _localInput.IsFinesseModifierHeld
                                ? PlayerInputBrain.ChargeAction.FinesseShot
                                : PlayerInputBrain.ChargeAction.Shot;
                        _clientChargeTimer = 0f;
                    }
                    else if (_localInput.WasLobPressed())
                    {
                        _clientChargeAction = PlayerInputBrain.ChargeAction.LobPass;
                        _clientChargeTimer = 0f;
                    }
                    else if (_localInput.WasPassPressed())
                    {
                        _clientChargeAction = PlayerInputBrain.ChargeAction.GroundPass;
                        _clientChargeTimer = 0f;
                    }
                    else if (_localInput.WasThroughPressed())
                    {
                        _clientChargeAction = switchHeld
                            ? PlayerInputBrain.ChargeAction.LoftedThroughBall
                            : PlayerInputBrain.ChargeAction.ThroughBall;
                        if (switchHeld) _clientQUsedForLoft = true;
                        _clientChargeTimer = 0f;
                    }
                }
            }
            else
            {
                _clientChargeTimer += dt;
                bool released = IsClientChargeReleased(_clientChargeAction);
                if (released || _clientChargeTimer >= maxCharge)
                {
                    _clientPendingReleaseAction = (byte)_clientChargeAction;
                    _clientPendingReleasePower = Mathf.Clamp(_clientChargeTimer / maxCharge, 0.12f, 1f);
                    _clientChargeAction = PlayerInputBrain.ChargeAction.None;
                    _clientChargeTimer = 0f;
                }
            }

            _inputTimer += dt;
            bool hasUrgentEvent = _clientPendingSwitch || _clientPendingTackle || _clientPendingReleaseAction != 0;
            if (!hasUrgentEvent && _inputTimer < InputSendInterval) return;

            _inputTimer = 0f;
            var pkt = new NetworkPlayerInput
            {
                Move = _localInput.ReadMoveInput(),
                ReleasedAction = _clientPendingReleaseAction,
                ReleasedPower01 = _clientPendingReleasePower,
                ChargeNormalized = _clientChargeAction != PlayerInputBrain.ChargeAction.None
                    ? Mathf.Clamp01(_clientChargeTimer / maxCharge)
                    : 0f
            };
            pkt.SetFlag(NetworkPlayerInput.FlagSprint, _localInput.IsSprintHeld());
            pkt.SetFlag(NetworkPlayerInput.FlagJockey, _localInput.IsJockeyHeld());
            pkt.SetFlag(NetworkPlayerInput.FlagContain, _localInput.IsContainHeld());
            pkt.SetFlag(NetworkPlayerInput.FlagSwitchOrRunPressed, _clientPendingSwitch);
            pkt.SetFlag(NetworkPlayerInput.FlagTacklePressed, _clientPendingTackle);
            pkt.SetFlag(NetworkPlayerInput.FlagFinesseHeld, _localInput.IsFinesseModifierHeld);
            pkt.SetFlag(NetworkPlayerInput.FlagIsCharging, _clientChargeAction != PlayerInputBrain.ChargeAction.None);
            pkt.SetFlag(NetworkPlayerInput.FlagPowerShotHeld, _localInput.IsPowerShotModifierHeld);

            _clientPendingSwitch = false;
            _clientPendingTackle = false;
            _clientPendingReleaseAction = 0;
            _clientPendingReleasePower = 0f;

            SubmitClientInputRpc(pkt);
        }

        private bool IsClientChargeReleased(PlayerInputBrain.ChargeAction action)
        {
            return action switch
            {
                PlayerInputBrain.ChargeAction.GroundPass => !_localInput.IsPassHeld(),
                PlayerInputBrain.ChargeAction.ThroughBall => !_localInput.IsThroughHeld(),
                PlayerInputBrain.ChargeAction.LoftedThroughBall => !_localInput.IsThroughHeld(),
                PlayerInputBrain.ChargeAction.LobPass => !_localInput.IsLobHeld(),
                PlayerInputBrain.ChargeAction.Shot => !_localInput.IsShootHeld(),
                PlayerInputBrain.ChargeAction.FinesseShot => !_localInput.IsShootHeld(),
                PlayerInputBrain.ChargeAction.PowerDriveShot => !_localInput.IsShootHeld(),
                PlayerInputBrain.ChargeAction.LowDrivenShot => !_localInput.IsShootHeld(),
                _ => true
            };
        }

        private void OnHudVarChangedInt(int previousValue, int newValue) => ApplyClientHudFromVars();
        private void OnHudVarChangedFloat(float previousValue, float newValue) => ApplyClientHudFromVars();

        private void ApplyClientHudFromVars()
        {
            _matchManager?.ApplyReplicatedHud(
                HomeScore.Value,
                AwayScore.Value,
                TimeRemaining.Value,
                MatchStateInt.Value,
                HomeShots.Value,
                AwayShots.Value);
        }

        private static void SetSquadKinematic(TeamManager team, bool kinematic)
        {
            if (team == null) return;
            var players = team.Players;
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i] != null && players[i].Motor != null)
                {
                    players[i].Motor.SetKinematicProxy(kinematic);
                }
            }
        }
    }
}
