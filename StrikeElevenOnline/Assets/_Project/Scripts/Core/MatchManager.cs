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
        public bool IsAudioMuted { get; private set; }
        public float SfxVolume { get; private set; } = 1f;
        public float CrowdVolume { get; private set; } = 1f;
        public AudioSource CrowdSource => _crowdSource;
        public bool UseWasdControls => _homeTeam != null && _homeTeam.InputBrain != null && _homeTeam.InputBrain.UseWasdMovement;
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
        private Coroutine _hitStopRoutine;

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
            }
            BallActions.OnAnyTackleExecuted += HandleTackleExecuted;
        }

        private void OnDisable()
        {
            if (_ball != null)
            {
                _ball.OnBallKicked -= HandleBallKicked;
                _ball.OnPostHit -= HandlePostHit;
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
            HomeScore = 0;
            AwayScore = 0;
            HomeShots = 0;
            AwayShots = 0;
            TimeRemaining = _rules != null ? _rules.MatchDurationSeconds : 180f;
            _goalLocked = false;
            _homeTeam?.SetMatchPlayable(false);
            _awayTeam?.SetMatchPlayable(false);
            _replayRecorder?.EndReplay();
            _replayRecorder?.SetRecording(false);
            ResetPositionsAndBall();
            _hud?.HideFullTime();
            _hud?.HideGoalBanner();
            _hud?.HideCountdown();
            _hud?.HidePauseMenu();
            _hud?.HideReplayBadge();
            _hud?.ShowTitleMenu(CareerProfile);
            OnReturnedToMainMenu?.Invoke();
        }

        public void StartNewMatch()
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

            _crowdCelebrator?.SetCelebrating(false);
            _homeTeam?.SetCelebrating(false);
            _awayTeam?.SetCelebrating(false);
            _replayRecorder?.EndReplay();
            _replayRecorder?.Clear();

            ResetPositionsAndBall();
            SetState(MatchState.PreMatchCountdown, _rules != null ? _rules.CountdownSeconds : 2.5f);
            _hud?.HideTitleMenu();
            _hud?.HidePauseMenu();
            _hud?.HideFullTime();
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
            if (TimeRemaining <= 0.1f) TimeRemaining = _rules != null ? _rules.MatchDurationSeconds : 180f;
            _crowdCelebrator?.SetCelebrating(false);
            _homeTeam?.SetCelebrating(false);
            _awayTeam?.SetCelebrating(false);
            _hud?.HideTitleMenu();
            _hud?.HidePauseMenu();
            _hud?.HideFullTime();
            _hud?.HideGoalBanner();
            _hud?.HideCountdown();
            _hud?.HideReplayBadge();
            SetState(MatchState.Playing, 0f);
        }

        public void Rematch()
        {
            StartNewMatch();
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
                MatchState.GoalCelebration => 0.34f,
                MatchState.Playing => 0.12f,
                MatchState.KickOff => 0.12f,
                _ => 0.05f
            };
            float duckMult = IsPaused ? 0.5f : 1f; // -6 dB pause ducking
            return baseVol * CrowdVolume * duckMult;
        }

        public void ReportGoalScored(TeamSide scoringTeam)
        {
            if (IsClientProxyMode || IsAtTitleMenu) return;
            if (_goalLocked || (State != MatchState.Playing && State != MatchState.KickOff)) return;

            _goalLocked = true;
            if (scoringTeam == TeamSide.Home) HomeScore++;
            else AwayScore++;

            PlayGoalPresentation(scoringTeam);
            OnGoalScoredEvent?.Invoke(scoringTeam);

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
            if (type == KickType.FinesseShot)
            {
                PlayClip(_finesseWhooshClip, 0.65f, 0.95f, 1.05f);
            }
            PlayClip(_kickClip, Mathf.Lerp(0.45f, 1f, power01), 0.92f, 1.08f);
            if ((type == KickType.PowerShot || type == KickType.FinesseShot) && power01 >= 0.55f)
            {
                GenerateImpulse((_rules != null ? _rules.HeavyShotImpulse : 0.35f) * power01);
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
                _hud?.ShowFullTime(HomeScore, AwayScore, HomeShots, AwayShots);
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

            if (State == MatchState.GoalCelebration && input != null && input.IsSkipReplayPressedThisFrame)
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
                    if (_stateTimer <= 0f || (_ball != null && _ball.Velocity.sqrMagnitude > 0.5f))
                    {
                        SetState(MatchState.Playing, 0f);
                    }
                    break;

                case MatchState.Playing:
                    TimeRemaining = Mathf.Max(0f, TimeRemaining - dt);
                    _hud?.UpdateScoreAndClock(HomeScore, AwayScore, TimeRemaining);
                    _hud?.UpdateActivePlayerHud(_homeTeam != null ? _homeTeam.ActivePlayer : null, input);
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

                case MatchState.FullTime:
                    break;
            }
        }

        private void SetState(MatchState next, float timer)
        {
            State = next;
            _stateTimer = timer;
            bool playable = next == MatchState.KickOff || next == MatchState.Playing;
            _homeTeam?.SetMatchPlayable(playable);
            _awayTeam?.SetMatchPlayable(playable);
            _replayRecorder?.SetRecording(next == MatchState.Playing);
            OnStateChanged?.Invoke(next);
        }

        private void FinishMatch()
        {
            PlayClip(_whistleClip, 1f);
            SetState(MatchState.FullTime, 0f);
            if (CareerProfile != null)
            {
                LocalCareerProfile.RecordMatchResult(CareerProfile, HomeScore, AwayScore);
                LocalCareerProfile.Save(CareerProfile);
            }
            _hud?.ShowFullTime(HomeScore, AwayScore, HomeShots, AwayShots);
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
            Time.timeScale = 1f;
        }

        private void HandleBallKicked(Vector3 pos, KickType type, float power01)
        {
            if (type == KickType.PowerShot || type == KickType.FinesseShot)
            {
                if (_ball != null && _ball.LastKicker != null)
                {
                    if (_ball.LastKicker.TeamSide == TeamSide.Home) HomeShots++;
                    else AwayShots++;
                }
            }
            PlayKickPresentation(type, power01);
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
