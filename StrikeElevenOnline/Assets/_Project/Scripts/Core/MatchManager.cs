using System;
using System.Collections;
using StrikeEleven.Ball;
using StrikeEleven.Config;
using StrikeEleven.Player;
using StrikeEleven.UI;
using Unity.Cinemachine;
using UnityEngine;

namespace StrikeEleven.Core
{
    public class MatchManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PitchConfigSO _pitch;
        [SerializeField] private MatchRulesSO _rules;
        [SerializeField] private BallPhysics _ball;
        [SerializeField] private TeamManager _homeTeam;
        [SerializeField] private TeamManager _awayTeam;
        [SerializeField] private MatchHUD _hud;
        [SerializeField] private CinemachineImpulseSource _impulseSource;
        [SerializeField] private ParticleSystem _goalConfetti;
        [SerializeField] private CrowdCelebrator _crowdCelebrator;
        [SerializeField] private GoalReplayRecorder _replayRecorder;
        [SerializeField] private AudioSource _sfxSource;
        [SerializeField] private AudioSource _crowdSource;
        [SerializeField] private AudioClip _whistleClip;
        [SerializeField] private AudioClip _kickClip;
        [SerializeField] private AudioClip _finesseWhooshClip;
        [SerializeField] private AudioClip _tackleClip;
        [SerializeField] private AudioClip _postClip;
        [SerializeField] private AudioClip _goalCheerClip;
        [SerializeField] private AudioClip _countdownBeepClip;
        [SerializeField] private AudioClip _crowdLoopClip;
        [SerializeField] private AudioClip _uiClickClip;
        [SerializeField] private AudioClip _powerShotBoomClip;
        [SerializeField] private AudioClip _victoryFanfareClip;
        [SerializeField] private TrophyCeremonyController _trophyCeremony;
        [SerializeField] private CinemachineCamera _broadcastCamera;
        [SerializeField] private ParticleSystem _kickImpactBurst;
        [SerializeField] private Transform _kickShockwaveRing;
        [SerializeField] private Transform _passTargetRing;
        [SerializeField] private PlayerInputBrain _awayLocalInputBrain;
        [SerializeField] private Transform _passTargetRingP2;
        [SerializeField] private BroadcastCameraTarget _cameraTarget;
        [SerializeField] private bool _startAtTitleMenu = true;

        public MatchState State { get; private set; } = MatchState.PreMatchCountdown;
        public int HomeScore { get; private set; }
        public int AwayScore { get; private set; }
        public int HomeShots { get; private set; }
        public int AwayShots { get; private set; }
        public float TimeRemaining { get; private set; }
        public bool IsPaused { get; private set; }
        public bool IsAtTitleMenu { get; private set; }
        public bool IsClientProxyMode { get; set; }
        public bool IsLocalTwoPlayerMode { get; private set; }
        public bool IsAudioMuted { get; private set; }
        public float SfxVolume { get; private set; } = 1f;
        public float CrowdVolume { get; private set; } = 1f;
        public AudioSource CrowdSource => _crowdSource;
        public bool UseWasdControls => _homeTeam != null && _homeTeam.InputBrain != null && _homeTeam.InputBrain.UseWasdMovement;
        public PlayerInputBrain AwayLocalInputBrain => _awayLocalInputBrain;
        public Transform PassTargetRingP2 => _passTargetRingP2;
        public BallPhysics Ball => _ball;
        public TeamManager HomeTeam => _homeTeam;
        public TeamManager AwayTeam => _awayTeam;
        public MatchHUD Hud => _hud;
        public PitchConfigSO Pitch => _pitch;
        public MatchRulesSO Rules => _rules;
        public LocalCareerProfileData CareerProfile { get; private set; }

        private float _stateTimer;
        private int _lastCountdownNumber = -1;
        private bool _goalLocked;
        private bool _matchExplicitlyStarted;
        private bool _isGoldenGoalActive;
        private float _baseBroadcastFov = 34f;
        private Coroutine _hitStopRoutine;
        private Coroutine _fovPunchRoutine;
        private Coroutine _shockwaveRoutine;
        private Material _shockwaveMat;

        public TrophyCeremonyController TrophyCeremony => _trophyCeremony;
        public ParticleSystem KickImpactBurst => _kickImpactBurst;
        public Transform KickShockwaveRing => _kickShockwaveRing;
        public Transform PassTargetRing => _passTargetRing;

        public event Action<MatchState> OnStateChanged;
        public event Action<TeamSide> OnGoalScoredEvent;
        public event Action OnReturnedToMainMenu;

        private void Awake()
        {
            EnforceGoalTriggerCollisionMatrix();
            if (_impulseSource == null) _impulseSource = GetComponent<CinemachineImpulseSource>();
            EnsureProceduralAudioFallback();
            CareerProfile = LocalCareerProfile.Load();
            SfxVolume = Mathf.Clamp01(CareerProfile.SfxVolume);
            CrowdVolume = Mathf.Clamp01(CareerProfile.CrowdVolume);
            ApplyMute(CareerProfile.AudioMuted, save: false);
            ApplyControlsScheme(CareerProfile.UseWasdControls, save: false);
            _hud?.UpdateVolumeSliders(SfxVolume, CrowdVolume);
        }

        public void Configure(
            PitchConfigSO pitch,
            MatchRulesSO rules,
            BallPhysics ball,
            TeamManager homeTeam,
            TeamManager awayTeam,
            MatchHUD hud,
            CinemachineImpulseSource impulseSource,
            ParticleSystem goalConfetti,
            AudioSource sfxSource,
            CrowdCelebrator crowdCelebrator = null,
            GoalReplayRecorder replayRecorder = null,
            bool startAtTitleMenu = true,
            AudioSource crowdSource = null)
        {
            _pitch = pitch;
            _rules = rules;
            _ball = ball;
            _homeTeam = homeTeam;
            _awayTeam = awayTeam;
            _hud = hud;
            _impulseSource = impulseSource;
            _goalConfetti = goalConfetti;
            _sfxSource = sfxSource;
            _crowdSource = crowdSource;
            _crowdCelebrator = crowdCelebrator;
            _replayRecorder = replayRecorder;
            _startAtTitleMenu = startAtTitleMenu;
        }

        public void ConfigurePhase10(TrophyCeremonyController ceremony, CinemachineCamera broadcastCamera)
        {
            _trophyCeremony = ceremony;
            _broadcastCamera = broadcastCamera;
            if (_broadcastCamera != null) _baseBroadcastFov = _broadcastCamera.Lens.FieldOfView;
        }

        public void ConfigurePhase12(ParticleSystem kickImpactBurst, Transform kickShockwaveRing, Transform passTargetRing)
        {
            _kickImpactBurst = kickImpactBurst;
            _kickShockwaveRing = kickShockwaveRing;
            _passTargetRing = passTargetRing;
            if (_kickShockwaveRing != null)
            {
                var r = _kickShockwaveRing.GetComponent<Renderer>();
                _shockwaveMat = r != null ? (Application.isPlaying ? r.material : r.sharedMaterial) : null;
                _kickShockwaveRing.gameObject.SetActive(false);
            }
            if (_passTargetRing != null)
            {
                _passTargetRing.gameObject.SetActive(false);
            }
        }

        public void ConfigurePhase13(
            PlayerInputBrain awayLocalInputBrain,
            Transform passTargetRingP2,
            BroadcastCameraTarget cameraTarget)
        {
            _awayLocalInputBrain = awayLocalInputBrain;
            _passTargetRingP2 = passTargetRingP2;
            _cameraTarget = cameraTarget;
            if (_passTargetRingP2 != null)
            {
                _passTargetRingP2.gameObject.SetActive(false);
            }
        }

        public void SetScoreForTest(int homeScore, int awayScore)
        {
            HomeScore = Mathf.Max(0, homeScore);
            AwayScore = Mathf.Max(0, awayScore);
            _hud?.UpdateScoreAndClock(HomeScore, AwayScore, TimeRemaining);
        }

        private void EnsureProceduralAudioFallback()
        {
            if (_sfxSource != null)
            {
                if (_whistleClip == null) _whistleClip = ProceduralSfxFactory.CreateWhistleClip();
                if (_kickClip == null) _kickClip = ProceduralSfxFactory.CreateKickClip();
                if (_finesseWhooshClip == null) _finesseWhooshClip = ProceduralSfxFactory.CreateFinesseWhooshClip();
                if (_tackleClip == null) _tackleClip = ProceduralSfxFactory.CreateTackleSlideClip();
                if (_postClip == null) _postClip = ProceduralSfxFactory.CreatePostClangClip();
                if (_goalCheerClip == null) _goalCheerClip = ProceduralSfxFactory.CreateGoalCheerClip();
                if (_countdownBeepClip == null) _countdownBeepClip = ProceduralSfxFactory.CreateCountdownBeepClip();
                if (_uiClickClip == null) _uiClickClip = ProceduralSfxFactory.CreateUiClickClip();
                if (_powerShotBoomClip == null) _powerShotBoomClip = ProceduralSfxFactory.CreatePowerShotBoomClip();
                if (_victoryFanfareClip == null) _victoryFanfareClip = ProceduralSfxFactory.CreateVictoryFanfareClip();
            }

            if (_crowdSource != null)
            {
                if (_crowdLoopClip == null) _crowdLoopClip = ProceduralSfxFactory.CreateCrowdAmbienceLoopClip();
                _crowdSource.clip = _crowdLoopClip;
                _crowdSource.loop = true;
                _crowdSource.volume = GetDesiredCrowdVolume();
                if (!_crowdSource.isPlaying && Application.isPlaying) _crowdSource.Play();
            }
        }

        private void OnEnable()
        {
            if (_ball != null)
            {
                _ball.OnBallKicked += HandleBallKicked;
                _ball.OnPostHit += HandlePostHit;
                _ball.OnKnockOnTriggered += HandleKnockOnTriggered;
            }
            BallActions.OnAnyTackleExecuted += HandleTackleExecuted;
        }

        private void OnDisable()
        {
            if (_ball != null)
            {
                _ball.OnBallKicked -= HandleBallKicked;
                _ball.OnPostHit -= HandlePostHit;
                _ball.OnKnockOnTriggered -= HandleKnockOnTriggered;
            }
            BallActions.OnAnyTackleExecuted -= HandleTackleExecuted;
        }

        private void Start()
        {
            if (_matchExplicitlyStarted) return;
            if (_startAtTitleMenu && !IsClientProxyMode)
            {
                OpenMainMenu();
            }
            else
            {
                StartNewMatch();
            }
        }

        public void OpenMainMenu()
        {
            _matchExplicitlyStarted = true;
            StopEffectsAndRestoreTime();
            IsAtTitleMenu = true;
            IsPaused = false;
            IsLocalTwoPlayerMode = false;
            HomeScore = 0;
            AwayScore = 0;
            HomeShots = 0;
            AwayShots = 0;
            TimeRemaining = _rules != null ? _rules.MatchDurationSeconds : 180f;
            _goalLocked = false;
            _isGoldenGoalActive = false;
            _trophyCeremony?.EndCeremony();
            _crowdCelebrator?.SetMode(CrowdMode.Ambient);
            if (_awayLocalInputBrain != null) _awayLocalInputBrain.enabled = false;
            _awayTeam?.SetHumanMode(false, null);
            _cameraTarget?.SetSecondaryTeam(null);
            if (_homeTeam != null && _homeTeam.InputBrain != null)
            {
                bool useWasd = CareerProfile != null && CareerProfile.UseWasdControls;
                _homeTeam.InputBrain.SetInputProfile(useWasd ? PlayerInputBrain.InputProfile.SingleWasd : PlayerInputBrain.InputProfile.SingleArrowsFcOnline);
            }
            _homeTeam?.SetMatchPlayable(false);
            _awayTeam?.SetMatchPlayable(false);
            _replayRecorder?.EndReplay();
            _replayRecorder?.SetRecording(false);
            ResetPositionsAndBall();
            _hud?.SetLocalTwoPlayerUI(false);
            _hud?.HideFullTime();
            _hud?.HideCeremonyBanner();
            _hud?.HideGoalBanner();
            _hud?.HideCountdown();
            _hud?.HidePauseMenu();
            _hud?.HideReplayBadge();
            _hud?.ShowTitleMenu(CareerProfile);
            OnReturnedToMainMenu?.Invoke();
        }

        public void StartNewMatch()
        {
            IsLocalTwoPlayerMode = false;
            if (_awayLocalInputBrain != null) _awayLocalInputBrain.enabled = false;
            _awayTeam?.SetHumanMode(false, null);
            _cameraTarget?.SetSecondaryTeam(null);
            if (_homeTeam != null && _homeTeam.InputBrain != null)
            {
                bool useWasd = CareerProfile != null && CareerProfile.UseWasdControls;
                _homeTeam.InputBrain.SetInputProfile(useWasd ? PlayerInputBrain.InputProfile.SingleWasd : PlayerInputBrain.InputProfile.SingleArrowsFcOnline);
            }
            _hud?.SetLocalTwoPlayerUI(false);
            BeginMatchInternal();
        }

        public void StartLocalTwoPlayerMatch()
        {
            IsLocalTwoPlayerMode = true;
            if (_homeTeam != null && _homeTeam.InputBrain != null)
            {
                _homeTeam.InputBrain.SetInputProfile(PlayerInputBrain.InputProfile.LocalP1Wasd);
            }
            if (_awayLocalInputBrain != null)
            {
                _awayLocalInputBrain.enabled = true;
                _awayLocalInputBrain.SetInputProfile(PlayerInputBrain.InputProfile.LocalP2Arrows);
            }
            _awayTeam?.SetHumanMode(true, _awayLocalInputBrain);
            _cameraTarget?.SetSecondaryTeam(_awayTeam);
            _hud?.SetLocalTwoPlayerUI(true);
            BeginMatchInternal();
        }

        private void BeginMatchInternal()
        {
            _matchExplicitlyStarted = true;
            StopEffectsAndRestoreTime();
            IsAtTitleMenu = false;
            IsPaused = false;
            HomeScore = 0;
            AwayScore = 0;
            HomeShots = 0;
            AwayShots = 0;
            TimeRemaining = _rules != null ? _rules.MatchDurationSeconds : 180f;
            _goalLocked = false;
            _isGoldenGoalActive = false;

            _trophyCeremony?.EndCeremony();
            _crowdCelebrator?.SetMode(CrowdMode.Ambient);
            _homeTeam?.SetCelebrating(false);
            _awayTeam?.SetCelebrating(false);
            _replayRecorder?.EndReplay();
            _replayRecorder?.Clear();

            ResetPositionsAndBall();
            SetState(MatchState.PreMatchCountdown, _rules != null ? _rules.CountdownSeconds : 2.5f);
            _hud?.HideTitleMenu();
            _hud?.HidePauseMenu();
            _hud?.HideFullTime();
            _hud?.HideCeremonyBanner();
            _hud?.HideGoalBanner();
            _hud?.HideReplayBadge();
            _hud?.UpdateScoreAndClock(HomeScore, AwayScore, TimeRemaining);
        }

        public void ForcePlayingForImmediatePlay()
        {
            _matchExplicitlyStarted = true;
            StopEffectsAndRestoreTime();
            IsAtTitleMenu = false;
            IsPaused = false;
            _goalLocked = false;
            _isGoldenGoalActive = false;
            if (TimeRemaining <= 0.1f) TimeRemaining = _rules != null ? _rules.MatchDurationSeconds : 180f;
            _trophyCeremony?.EndCeremony();
            _crowdCelebrator?.SetMode(CrowdMode.Ambient);
            _homeTeam?.SetCelebrating(false);
            _awayTeam?.SetCelebrating(false);
            _hud?.HideTitleMenu();
            _hud?.HidePauseMenu();
            _hud?.HideFullTime();
            _hud?.HideCeremonyBanner();
            _hud?.HideGoalBanner();
            _hud?.HideCountdown();
            _hud?.HideReplayBadge();
            SetState(MatchState.Playing, 0f);
        }

        public void Rematch()
        {
            if (IsLocalTwoPlayerMode) StartLocalTwoPlayerMatch();
            else StartNewMatch();
        }

        public void TogglePause()
        {
            if (IsAtTitleMenu || State == MatchState.FullTime || IsClientProxyMode) return;
            SetPaused(!IsPaused);
        }

        public void SetPaused(bool paused)
        {
            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            if (_crowdSource != null) _crowdSource.volume = GetDesiredCrowdVolume();
            if (paused) _hud?.ShowPauseMenu();
            else _hud?.HidePauseMenu();
        }

        public void SetSfxVolume(float value)
        {
            SfxVolume = Mathf.Clamp01(value);
            if (CareerProfile != null)
            {
                CareerProfile.SfxVolume = SfxVolume;
                LocalCareerProfile.Save(CareerProfile);
            }
            _hud?.UpdateVolumeSliders(SfxVolume, CrowdVolume);
        }

        public void SetCrowdVolume(float value)
        {
            CrowdVolume = Mathf.Clamp01(value);
            if (_crowdSource != null) _crowdSource.volume = GetDesiredCrowdVolume();
            if (CareerProfile != null)
            {
                CareerProfile.CrowdVolume = CrowdVolume;
                LocalCareerProfile.Save(CareerProfile);
            }
            _hud?.UpdateVolumeSliders(SfxVolume, CrowdVolume);
        }

        public void PlayUiClick()
        {
            PlayClip(_uiClickClip, 0.5f, 0.96f, 1.04f);
        }

        public void ToggleMute()
        {
            ApplyMute(!IsAudioMuted, save: true);
        }

        public void ToggleControlsScheme()
        {
            if (IsLocalTwoPlayerMode) return;
            ApplyControlsScheme(!UseWasdControls, save: true);
        }

        private void ApplyControlsScheme(bool useWasd, bool save)
        {
            PlayerInputBrain input = _homeTeam != null ? _homeTeam.InputBrain : null;
            if (input != null) input.SetUseWasdMovement(useWasd);
            if (CareerProfile != null)
            {
                CareerProfile.UseWasdControls = useWasd;
                if (save) LocalCareerProfile.Save(CareerProfile);
            }
            _hud?.UpdateControlsSchemeUI(useWasd);
        }

        private void ApplyMute(bool muted, bool save)
        {
            IsAudioMuted = muted;
            AudioListener.volume = muted ? 0f : 1f;
            if (_crowdSource != null) _crowdSource.volume = muted ? 0f : GetDesiredCrowdVolume();
            if (CareerProfile != null)
            {
                CareerProfile.AudioMuted = muted;
                if (save) LocalCareerProfile.Save(CareerProfile);
            }
            _hud?.UpdateMuteLabel(muted);
        }

        private float GetDesiredCrowdVolume()
        {
            if (IsAudioMuted) return 0f;
            float baseVol = State switch
            {
                MatchState.TrophyCeremony => 0.42f,
                MatchState.GoalCelebration => 0.34f,
                MatchState.Playing => 0.12f,
                MatchState.GoldenGoal => 0.16f,
                MatchState.KickOff => 0.12f,
                _ => 0.05f
            };
            float duckMult = IsPaused ? 0.5f : 1f; // -6 dB pause ducking
            return baseVol * CrowdVolume * duckMult;
        }

        public void ReportGoalScored(TeamSide scoringTeam)
        {
            if (IsClientProxyMode || IsAtTitleMenu) return;
            if (_goalLocked || (State != MatchState.Playing && State != MatchState.KickOff && State != MatchState.GoldenGoal)) return;

            _goalLocked = true;
            if (scoringTeam == TeamSide.Home) HomeScore++;
            else AwayScore++;

            PlayGoalPresentation(scoringTeam);
            OnGoalScoredEvent?.Invoke(scoringTeam);

            if (_isGoldenGoalActive)
            {
                _isGoldenGoalActive = false;
                TimeRemaining = 0f;
                FinishMatch();
                return;
            }

            if (_replayRecorder != null && _replayRecorder.FrameCount >= 8)
            {
                _replayRecorder.BeginReplay();
                _hud?.ShowReplayBadge();
            }

            SetState(MatchState.GoalCelebration, _rules != null ? _rules.GoalCelebrationSeconds : 2.8f);
        }

        public void PlayGoalPresentation(TeamSide scoringTeam)
        {
            PlayClip(_goalCheerClip, 1f);
            GenerateImpulse(_rules != null ? _rules.GoalImpulse : 0.85f);

            if (_goalConfetti != null && _ball != null)
            {
                _goalConfetti.transform.position = _ball.Position + Vector3.up * 1.2f;
                _goalConfetti.Play();
            }

            _crowdCelebrator?.SetCelebrating(true);
            if (scoringTeam == TeamSide.Home) _homeTeam?.SetCelebrating(true);
            else _awayTeam?.SetCelebrating(true);

            _hud?.UpdateScoreAndClock(HomeScore, AwayScore, TimeRemaining);
            _hud?.ShowGoalBanner(scoringTeam);
        }

        public void PlayKickPresentation(KickType type, float power01)
        {
            if (type == KickType.PowerDriveFD)
            {
                PlayClip(_powerShotBoomClip, Mathf.Lerp(0.75f, 1f, power01), 0.94f, 1.04f);
                PlayClip(_kickClip, 0.90f, 0.80f, 0.90f);
                GenerateImpulse((_rules != null ? Mathf.Max(0.78f, _rules.PowerDriveImpulse) : 0.78f) * Mathf.Max(0.72f, power01));
                TriggerHitStop(_rules != null ? Mathf.Max(0.075f, _rules.PowerDriveHitStopSeconds) : 0.075f);
                TriggerFovPunch(-5.5f, 0.34f);
                return;
            }

            if (type == KickType.FinesseShot)
            {
                PlayClip(_finesseWhooshClip, 0.82f, 0.95f, 1.08f);
                TriggerFovPunch(-2.2f, 0.24f);
            }
            PlayClip(_kickClip, Mathf.Lerp(0.48f, 1f, power01), 0.92f, 1.08f);
            if ((type == KickType.PowerShot || type == KickType.FinesseShot || type == KickType.LowDrivenDD) && power01 >= 0.50f)
            {
                float imp = type == KickType.FinesseShot ? 0.40f : (_rules != null ? _rules.HeavyShotImpulse : 0.35f);
                GenerateImpulse(imp * Mathf.Max(0.65f, power01));
                TriggerHitStop(_rules != null ? _rules.HitStopSeconds : 0.045f);
            }
        }

        public void ApplyReplicatedHud(int homeScore, int awayScore, float timeRemaining, int stateInt, int homeShots, int awayShots)
        {
            MatchState prevState = State;
            HomeScore = homeScore;
            AwayScore = awayScore;
            TimeRemaining = timeRemaining;
            HomeShots = homeShots;
            AwayShots = awayShots;
            State = (MatchState)stateInt;
            _hud?.UpdateScoreAndClock(HomeScore, AwayScore, TimeRemaining);

            if (prevState == MatchState.GoalCelebration && State != MatchState.GoalCelebration)
            {
                _crowdCelebrator?.SetCelebrating(false);
                _homeTeam?.SetCelebrating(false);
                _awayTeam?.SetCelebrating(false);
                _hud?.HideGoalBanner();
            }

            if (State == MatchState.FullTime)
            {
                _hud?.HideCountdown();
                _hud?.HideCeremonyBanner();
                _hud?.ShowFullTime(HomeScore, AwayScore, HomeShots, AwayShots, CareerProfile != null ? CareerProfile.TrophiesWon : 0);
            }
            else if (State == MatchState.TrophyCeremony)
            {
                _hud?.HideCountdown();
                _hud?.HideGoalBanner();
                _hud?.ShowCeremonyBanner(HomeScore >= AwayScore ? TeamSide.Home : TeamSide.Away);
            }
            else if (State == MatchState.PreMatchCountdown)
            {
                _hud?.HideTitleMenu();
                _hud?.HideGoalBanner();
                _hud?.HideFullTime();
                _hud?.ShowCountdown(0);
            }
            else if (State == MatchState.Playing || State == MatchState.KickOff || State == MatchState.ResetPositions)
            {
                _hud?.HideTitleMenu();
                _hud?.HideCountdown();
                _hud?.HideGoalBanner();
                _hud?.HideFullTime();
            }
        }

        private void Update()
        {
            if (_crowdSource != null)
            {
                _crowdSource.volume = Mathf.MoveTowards(_crowdSource.volume, GetDesiredCrowdVolume(), Time.unscaledDeltaTime * 0.6f);
            }

            PlayerInputBrain input = _homeTeam != null ? _homeTeam.InputBrain : null;
            if (input != null && input.IsPausePressedThisFrame && !IsAtTitleMenu && State != MatchState.FullTime)
            {
                TogglePause();
                return;
            }

            if (IsAtTitleMenu || IsPaused || IsClientProxyMode) return;

            if ((State == MatchState.GoalCelebration || State == MatchState.TrophyCeremony)
                && input != null && input.IsSkipReplayPressedThisFrame)
            {
                _stateTimer = 0f;
            }

            float dt = Time.deltaTime;
            switch (State)
            {
                case MatchState.PreMatchCountdown:
                    _stateTimer -= dt;
                    int displaySec = Mathf.CeilToInt(Mathf.Max(0f, _stateTimer));
                    if (displaySec > 0 && displaySec != _lastCountdownNumber)
                    {
                        _lastCountdownNumber = displaySec;
                        PlayClip(_countdownBeepClip, 0.55f);
                    }
                    _hud?.ShowCountdown(displaySec);
                    if (_stateTimer <= 0f)
                    {
                        _lastCountdownNumber = -1;
                        _hud?.HideCountdown();
                        PlayClip(_whistleClip, 0.9f);
                        SetState(MatchState.KickOff, 0.25f);
                    }
                    break;

                case MatchState.KickOff:
                    _stateTimer -= dt;
                    UpdatePassTargetIndicatorForTeam(_homeTeam, input, _passTargetRing);
                    if (IsLocalTwoPlayerMode)
                    {
                        _hud?.UpdateSecondPlayerHud(_awayTeam != null ? _awayTeam.ActivePlayer : null, _awayLocalInputBrain);
                        UpdatePassTargetIndicatorForTeam(_awayTeam, _awayLocalInputBrain, _passTargetRingP2);
                    }
                    else if (_passTargetRingP2 != null)
                    {
                        _passTargetRingP2.gameObject.SetActive(false);
                    }
                    if (_stateTimer <= 0f || (_ball != null && _ball.Velocity.sqrMagnitude > 0.5f))
                    {
                        SetState(MatchState.Playing, 0f);
                    }
                    break;

                case MatchState.Playing:
                case MatchState.GoldenGoal:
                    TimeRemaining = Mathf.Max(0f, TimeRemaining - dt);
                    _hud?.UpdateScoreAndClock(HomeScore, AwayScore, TimeRemaining);
                    _hud?.UpdateActivePlayerHud(_homeTeam != null ? _homeTeam.ActivePlayer : null, input);
                    UpdatePassTargetIndicatorForTeam(_homeTeam, input, _passTargetRing);
                    if (IsLocalTwoPlayerMode)
                    {
                        _hud?.UpdateSecondPlayerHud(_awayTeam != null ? _awayTeam.ActivePlayer : null, _awayLocalInputBrain);
                        UpdatePassTargetIndicatorForTeam(_awayTeam, _awayLocalInputBrain, _passTargetRingP2);
                    }
                    else if (_passTargetRingP2 != null)
                    {
                        _passTargetRingP2.gameObject.SetActive(false);
                    }
                    if (TimeRemaining <= 0f) FinishMatch();
                    break;

                case MatchState.GoalCelebration:
                    _stateTimer -= dt;
                    if (_stateTimer <= 0f)
                    {
                        _replayRecorder?.EndReplay();
                        _hud?.HideReplayBadge();
                        _hud?.HideGoalBanner();
                        _crowdCelebrator?.SetCelebrating(false);
                        _homeTeam?.SetCelebrating(false);
                        _awayTeam?.SetCelebrating(false);

                        if (TimeRemaining <= 0.1f) FinishMatch();
                        else SetState(MatchState.ResetPositions, 0.15f);
                    }
                    break;

                case MatchState.ResetPositions:
                    _stateTimer -= dt;
                    if (_stateTimer <= 0f)
                    {
                        ResetPositionsAndBall();
                        _goalLocked = false;
                        PlayClip(_whistleClip, 0.85f);
                        SetState(MatchState.KickOff, 0.25f);
                    }
                    break;

                case MatchState.TrophyCeremony:
                    _stateTimer -= Time.unscaledDeltaTime;
                    if (_stateTimer <= 0f)
                    {
                        CompleteCeremonyToFullTime();
                    }
                    break;

                case MatchState.FullTime:
                    break;
            }
        }

        private void SetState(MatchState next, float timer)
        {
            State = next;
            _stateTimer = timer;
            bool playable = next == MatchState.KickOff || next == MatchState.Playing || next == MatchState.GoldenGoal;
            _homeTeam?.SetMatchPlayable(playable);
            _awayTeam?.SetMatchPlayable(playable);
            _replayRecorder?.SetRecording(next == MatchState.Playing || next == MatchState.GoldenGoal);
            OnStateChanged?.Invoke(next);
        }

        public void FinishMatch()
        {
            if (HomeScore == AwayScore && _rules != null && _rules.EnableGoldenGoalOnDraw && State == MatchState.Playing)
            {
                _isGoldenGoalActive = true;
                TimeRemaining = Mathf.Max(10f, _rules.GoldenGoalDurationSeconds);
                PlayClip(_whistleClip, 1f);
                _hud?.ShowGoldenGoalBanner();
                SetState(MatchState.GoldenGoal, 0f);
                return;
            }

            PlayClip(_whistleClip, 1f);
            if (!IsLocalTwoPlayerMode && CareerProfile != null)
            {
                LocalCareerProfile.RecordMatchResult(CareerProfile, HomeScore, AwayScore);
                LocalCareerProfile.Save(CareerProfile);
            }

            if (HomeScore != AwayScore && _trophyCeremony != null)
            {
                TeamSide winner = HomeScore > AwayScore ? TeamSide.Home : TeamSide.Away;
                TeamManager winTeam = winner == TeamSide.Home ? _homeTeam : _awayTeam;
                TeamManager loseTeam = winner == TeamSide.Home ? _awayTeam : _homeTeam;

                _hud?.HideGoalBanner();
                _hud?.HideReplayBadge();
                _hud?.ShowCeremonyBanner(winner);
                _crowdCelebrator?.SetMode(CrowdMode.Championship);
                PlayClip(_victoryFanfareClip, 0.95f);
                PlayClip(_goalCheerClip, 0.8f);
                _trophyCeremony.BeginCeremony(winner, winTeam, loseTeam, _ball);
                SetState(MatchState.TrophyCeremony, _rules != null ? _rules.TrophyCeremonySeconds : 7.5f);
                return;
            }

            SetState(MatchState.FullTime, 0f);
            _hud?.ShowFullTime(HomeScore, AwayScore, HomeShots, AwayShots, CareerProfile != null ? CareerProfile.TrophiesWon : 0);
        }

        private void CompleteCeremonyToFullTime()
        {
            _trophyCeremony?.EndCeremony();
            _hud?.HideCeremonyBanner();
            SetState(MatchState.FullTime, 0f);
            _hud?.ShowFullTime(HomeScore, AwayScore, HomeShots, AwayShots, CareerProfile != null ? CareerProfile.TrophiesWon : 0);
        }

        private void ResetPositionsAndBall()
        {
            _ball?.ResetTo(Vector3.zero);
            _homeTeam?.ResetFormation();
            _awayTeam?.ResetFormation();
        }

        private void StopEffectsAndRestoreTime()
        {
            if (_hitStopRoutine != null)
            {
                StopCoroutine(_hitStopRoutine);
                _hitStopRoutine = null;
            }
            if (_fovPunchRoutine != null)
            {
                StopCoroutine(_fovPunchRoutine);
                _fovPunchRoutine = null;
            }
            if (_shockwaveRoutine != null)
            {
                StopCoroutine(_shockwaveRoutine);
                _shockwaveRoutine = null;
            }
            if (_kickShockwaveRing != null) _kickShockwaveRing.gameObject.SetActive(false);
            if (_passTargetRing != null) _passTargetRing.gameObject.SetActive(false);
            if (_passTargetRingP2 != null) _passTargetRingP2.gameObject.SetActive(false);
            if (_broadcastCamera != null) _broadcastCamera.Lens.FieldOfView = _baseBroadcastFov;
            Time.timeScale = 1f;
        }

        private void HandleBallKicked(Vector3 pos, KickType type, float power01)
        {
            bool isHomeKicker = _ball != null && _ball.LastKicker != null && _ball.LastKicker.TeamSide == TeamSide.Home;
            bool isAwayHumanKicker = IsLocalTwoPlayerMode && _ball != null && _ball.LastKicker != null && _ball.LastKicker.TeamSide == TeamSide.Away;
            if (type == KickType.PowerShot || type == KickType.FinesseShot || type == KickType.PowerDriveFD || type == KickType.LowDrivenDD)
            {
                if (_ball != null && _ball.LastKicker != null)
                {
                    if (_ball.LastKicker.TeamSide == TeamSide.Home) HomeShots++;
                    else AwayShots++;
                }
            }
            PlayKickPresentation(type, power01);
            PlayKickVfx(pos, type, power01, isHomeKicker || isAwayHumanKicker);
        }

        private void HandleKnockOnTriggered(PlayerAgent owner, Vector3 direction)
        {
            if (owner == null || _ball == null) return;
            EmitKickBurst(_ball.Position, new Color(1f, 0.85f, 0.25f, 1f), direction, 12);
            if (owner.TeamSide == TeamSide.Home || (IsLocalTwoPlayerMode && owner.TeamSide == TeamSide.Away))
            {
                _hud?.ShowShotCallout(VietnameseStrings.CalloutKnockOn, Palette.AccentGold, 0.85f);
            }
        }

        private void PlayKickVfx(Vector3 pos, KickType type, float power01, bool showCallout)
        {
            Vector3 shotDir = _ball != null && _ball.Velocity.sqrMagnitude > 0.1f ? _ball.Velocity.normalized : Vector3.right;
            switch (type)
            {
                case KickType.PowerDriveFD:
                    EmitKickBurst(pos, new Color(1f, 0.42f, 0.12f, 1f), shotDir, 36);
                    TriggerShockwave(pos, new Color(1f, 0.36f, 0.10f, 0.95f), 3.4f, 0.34f);
                    if (showCallout) _hud?.ShowShotCallout(VietnameseStrings.CalloutPowerDrive, new Color(1f, 0.42f, 0.14f));
                    break;
                case KickType.FinesseShot:
                    EmitKickBurst(pos, Palette.ActiveRing, shotDir, 28);
                    TriggerShockwave(pos, new Color(0.16f, 0.94f, 1f, 0.92f), 2.6f, 0.30f);
                    if (showCallout) _hud?.ShowShotCallout(VietnameseStrings.CalloutFinesse, Palette.ActiveRing);
                    break;
                case KickType.LowDrivenDD:
                    EmitKickBurst(pos, Palette.AccentGold, shotDir, 24);
                    TriggerShockwave(pos, new Color(1f, 0.84f, 0.24f, 0.92f), 2.4f, 0.28f);
                    if (showCallout) _hud?.ShowShotCallout(VietnameseStrings.CalloutLowDriven, Palette.AccentGold);
                    break;
                case KickType.PowerShot:
                    EmitKickBurst(pos, new Color(1f, 0.94f, 0.72f, 1f), shotDir, 20);
                    if (power01 >= 0.50f) TriggerShockwave(pos, new Color(1f, 0.92f, 0.65f, 0.85f), 2.0f, 0.26f);
                    break;
                case KickType.LoftedThroughBall:
                    EmitKickBurst(pos, Palette.ActiveRing, shotDir, 12);
                    if (showCallout) _hud?.ShowShotCallout(VietnameseStrings.CalloutLoftThrough, Palette.ActiveRing, 0.9f);
                    break;
                default:
                    EmitKickBurst(pos, Palette.ChalkWhite, shotDir, 8);
                    break;
            }
        }

        private void EmitKickBurst(Vector3 pos, Color color, Vector3 dir, int count)
        {
            if (_kickImpactBurst == null) return;
            _kickImpactBurst.transform.position = pos;
            if (dir.sqrMagnitude > 0.01f)
            {
                _kickImpactBurst.transform.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
            }
            var main = _kickImpactBurst.main;
            main.startColor = new ParticleSystem.MinMaxGradient(color, Palette.AccentGold);
            _kickImpactBurst.Emit(count);
        }

        private void TriggerShockwave(Vector3 pos, Color color, float maxScale, float duration)
        {
            if (_kickShockwaveRing == null) return;
            _kickShockwaveRing.position = new Vector3(pos.x, 0.045f, pos.z);
            _kickShockwaveRing.localScale = new Vector3(0.4f, 0.4f, 1f);
            if (_shockwaveMat == null && Application.isPlaying)
            {
                var r = _kickShockwaveRing.GetComponent<Renderer>();
                _shockwaveMat = r != null ? r.material : null;
            }
            if (_shockwaveMat != null) _shockwaveMat.SetColor("_BaseColor", color);
            _kickShockwaveRing.gameObject.SetActive(true);
            if (!isActiveAndEnabled) return;
            if (_shockwaveRoutine != null) StopCoroutine(_shockwaveRoutine);
            _shockwaveRoutine = StartCoroutine(ShockwaveCoroutine(color, maxScale, duration));
        }

        private IEnumerator ShockwaveCoroutine(Color startColor, float maxScale, float duration)
        {
            float d = Mathf.Max(0.12f, duration);
            float t = 0f;
            while (t < 1f)
            {
                t += Time.unscaledDeltaTime / d;
                float u = Mathf.Clamp01(t);
                float ease = 1f - (1f - u) * (1f - u);
                float s = Mathf.Lerp(0.4f, maxScale, ease);
                _kickShockwaveRing.localScale = new Vector3(s, s, 1f);
                if (_shockwaveMat != null)
                {
                    _shockwaveMat.SetColor("_BaseColor", new Color(startColor.r, startColor.g, startColor.b, startColor.a * (1f - u)));
                }
                yield return null;
            }
            _kickShockwaveRing.gameObject.SetActive(false);
            _shockwaveRoutine = null;
        }

        private void UpdatePassTargetIndicatorForTeam(TeamManager team, PlayerInputBrain input, Transform ring)
        {
            if (ring == null) return;
            PlayerAgent active = team != null ? team.ActivePlayer : null;
            if (active == null || input == null)
            {
                ring.gameObject.SetActive(false);
                return;
            }
            var action = input.ActiveChargeAction;
            bool isChargingPass = action == PlayerInputBrain.ChargeAction.GroundPass
                || action == PlayerInputBrain.ChargeAction.ThroughBall
                || action == PlayerInputBrain.ChargeAction.LobPass
                || action == PlayerInputBrain.ChargeAction.LoftedThroughBall;
            if (!active.HasBall && !isChargingPass)
            {
                ring.gameObject.SetActive(false);
                return;
            }
            bool isThrough = action == PlayerInputBrain.ChargeAction.ThroughBall || action == PlayerInputBrain.ChargeAction.LoftedThroughBall;
            PlayerAgent target = active.Actions.FindBestPassTarget(input.CurrentAimDirection, isThrough, !input.HasExplicitAim);
            if (target == null)
            {
                ring.gameObject.SetActive(false);
                return;
            }
            ring.position = new Vector3(target.transform.position.x, 0.032f, target.transform.position.z);
            ring.gameObject.SetActive(true);
        }

        private void HandlePostHit(Vector3 point, float intensity01)
        {
            PlayClip(_postClip, intensity01);
            GenerateImpulse((_rules != null ? _rules.PostHitImpulse : 0.45f) * intensity01);
        }

        private void HandleTackleExecuted(PlayerAgent tackler)
        {
            if (IsClientProxyMode) return;
            PlayClip(_tackleClip, 0.7f);
        }

        private void GenerateImpulse(float amplitude)
        {
            if (_impulseSource != null) _impulseSource.GenerateImpulse(amplitude);
        }

        private void TriggerFovPunch(float deltaFov, float duration)
        {
            if (_broadcastCamera == null || !isActiveAndEnabled) return;
            if (_fovPunchRoutine != null) StopCoroutine(_fovPunchRoutine);
            _fovPunchRoutine = StartCoroutine(FovPunchCoroutine(deltaFov, duration));
        }

        private IEnumerator FovPunchCoroutine(float deltaFov, float duration)
        {
            float half = Mathf.Max(0.06f, duration * 0.35f);
            float recover = Mathf.Max(0.08f, duration * 0.65f);
            float targetFov = Mathf.Clamp(_baseBroadcastFov + deltaFov, 22f, 55f);

            float t = 0f;
            while (t < 1f)
            {
                t += Time.unscaledDeltaTime / half;
                _broadcastCamera.Lens.FieldOfView = Mathf.Lerp(_baseBroadcastFov, targetFov, Mathf.Clamp01(t));
                yield return null;
            }
            t = 0f;
            while (t < 1f)
            {
                t += Time.unscaledDeltaTime / recover;
                _broadcastCamera.Lens.FieldOfView = Mathf.Lerp(targetFov, _baseBroadcastFov, Mathf.Clamp01(t));
                yield return null;
            }
            _broadcastCamera.Lens.FieldOfView = _baseBroadcastFov;
            _fovPunchRoutine = null;
        }

        private void TriggerHitStop(float duration)
        {
            if (_hitStopRoutine != null) StopCoroutine(_hitStopRoutine);
            _hitStopRoutine = StartCoroutine(HitStopCoroutine(duration));
        }

        private IEnumerator HitStopCoroutine(float duration)
        {
            Time.timeScale = _rules != null ? _rules.HitStopTimeScale : 0.12f;
            yield return new WaitForSecondsRealtime(duration);
            if (!IsPaused) Time.timeScale = 1f;
            _hitStopRoutine = null;
        }

        private void PlayClip(AudioClip clip, float volume, float pitchMin = 1f, float pitchMax = 1f)
        {
            if (IsAudioMuted || _sfxSource == null || clip == null) return;
            _sfxSource.pitch = pitchMin < pitchMax ? UnityEngine.Random.Range(pitchMin, pitchMax) : pitchMin;
            _sfxSource.PlayOneShot(clip, Mathf.Clamp01(volume * SfxVolume));
        }

        private void EnforceGoalTriggerCollisionMatrix()
        {
            int triggerLayer = LayerMask.NameToLayer("GoalTrigger");
            int ballLayer = LayerMask.NameToLayer("Ball");
            if (triggerLayer < 0 || ballLayer < 0) return;

            for (int layer = 0; layer < 32; layer++)
            {
                Physics.IgnoreLayerCollision(triggerLayer, layer, layer != ballLayer);
            }
        }
    }
}
