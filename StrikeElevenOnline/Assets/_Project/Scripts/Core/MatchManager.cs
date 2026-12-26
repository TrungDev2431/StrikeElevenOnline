using System;
using System.Collections;
using StrikeEleven.Ball;
using StrikeEleven.Config;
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
        [SerializeField] private AudioSource _sfxSource;
        [SerializeField] private AudioClip _whistleClip;
        [SerializeField] private AudioClip _kickClip;
        [SerializeField] private AudioClip _postClip;
        [SerializeField] private AudioClip _goalCheerClip;

        public MatchState State { get; private set; } = MatchState.PreMatchCountdown;
        public int HomeScore { get; private set; }
        public int AwayScore { get; private set; }
        public int HomeShots { get; private set; }
        public int AwayShots { get; private set; }
        public float TimeRemaining { get; private set; }
        public BallPhysics Ball => _ball;
        public TeamManager HomeTeam => _homeTeam;
        public TeamManager AwayTeam => _awayTeam;

        private float _stateTimer;
        private bool _goalLocked;
        private Coroutine _hitStopRoutine;

        public event Action<MatchState> OnStateChanged;

        private void Awake()
        {
            EnforceGoalTriggerCollisionMatrix();
            if (_impulseSource == null) _impulseSource = GetComponent<CinemachineImpulseSource>();
            EnsureProceduralAudioFallback();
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
            AudioSource sfxSource)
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
        }

        private void EnsureProceduralAudioFallback()
        {
            if (_sfxSource == null) return;
            if (_whistleClip == null) _whistleClip = ProceduralSfxFactory.CreateWhistleClip();
            if (_kickClip == null) _kickClip = ProceduralSfxFactory.CreateKickClip();
            if (_postClip == null) _postClip = ProceduralSfxFactory.CreatePostClangClip();
            if (_goalCheerClip == null) _goalCheerClip = ProceduralSfxFactory.CreateGoalCheerClip();
        }

        private void OnEnable()
        {
            if (_ball != null)
            {
                _ball.OnBallKicked += HandleBallKicked;
                _ball.OnPostHit += HandlePostHit;
            }
        }

        private void OnDisable()
        {
            if (_ball != null)
            {
                _ball.OnBallKicked -= HandleBallKicked;
                _ball.OnPostHit -= HandlePostHit;
            }
        }

        private void Start()
        {
            StartNewMatch();
        }

        public void StartNewMatch()
        {
            if (_hitStopRoutine != null)
            {
                StopCoroutine(_hitStopRoutine);
                _hitStopRoutine = null;
            }
            Time.timeScale = 1f;
            HomeScore = 0;
            AwayScore = 0;
            HomeShots = 0;
            AwayShots = 0;
            TimeRemaining = _rules != null ? _rules.MatchDurationSeconds : 180f;
            _goalLocked = false;

            ResetPositionsAndBall();
            SetState(MatchState.PreMatchCountdown, _rules != null ? _rules.CountdownSeconds : 2.5f);
            _hud?.HideFullTime();
            _hud?.HideGoalBanner();
            _hud?.UpdateScoreAndClock(HomeScore, AwayScore, TimeRemaining);
        }

        public void ForcePlayingForImmediatePlay()
        {
            _goalLocked = false;
            _hud?.HideCountdown();
            SetState(MatchState.Playing, 0f);
        }

        public void Rematch()
        {
            StartNewMatch();
        }

        public void ReportGoalScored(TeamSide scoringTeam)
        {
            if (_goalLocked || (State != MatchState.Playing && State != MatchState.KickOff)) return;

            _goalLocked = true;
            if (scoringTeam == TeamSide.Home) HomeScore++;
            else AwayScore++;

            PlayClip(_goalCheerClip, 1f);
            GenerateImpulse(_rules != null ? _rules.GoalImpulse : 0.85f);

            if (_goalConfetti != null && _ball != null)
            {
                _goalConfetti.transform.position = _ball.Position + Vector3.up * 1.2f;
                _goalConfetti.Play();
            }

            _hud?.UpdateScoreAndClock(HomeScore, AwayScore, TimeRemaining);
            _hud?.ShowGoalBanner(scoringTeam);
            SetState(MatchState.GoalCelebration, _rules != null ? _rules.GoalCelebrationSeconds : 2.8f);
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            switch (State)
            {
                case MatchState.PreMatchCountdown:
                    _stateTimer -= dt;
                    _hud?.ShowCountdown(Mathf.CeilToInt(Mathf.Max(0f, _stateTimer)));
                    if (_stateTimer <= 0f)
                    {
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
                    _hud?.UpdateActivePlayerHud(
                        _homeTeam != null ? _homeTeam.ActivePlayer : null,
                        _homeTeam != null ? _homeTeam.InputBrain : null);

                    if (TimeRemaining <= 0f)
                    {
                        FinishMatch();
                    }
                    break;

                case MatchState.GoalCelebration:
                    _stateTimer -= dt;
                    if (_stateTimer <= 0f)
                    {
                        _hud?.HideGoalBanner();
                        if (TimeRemaining <= 0.1f)
                        {
                            FinishMatch();
                        }
                        else
                        {
                            SetState(MatchState.ResetPositions, 0.15f);
                        }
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
            OnStateChanged?.Invoke(next);
        }

        private void FinishMatch()
        {
            PlayClip(_whistleClip, 1f);
            SetState(MatchState.FullTime, 0f);
            _hud?.ShowFullTime(HomeScore, AwayScore, HomeShots, AwayShots);
        }

        private void ResetPositionsAndBall()
        {
            _ball?.ResetTo(Vector3.zero);
            _homeTeam?.ResetFormation();
            _awayTeam?.ResetFormation();
        }

        private void HandleBallKicked(Vector3 pos, KickType type, float power01)
        {
            PlayClip(_kickClip, Mathf.Lerp(0.45f, 1f, power01));

            if (type == KickType.PowerShot || type == KickType.FinesseShot)
            {
                if (_ball != null && _ball.LastKicker != null)
                {
                    if (_ball.LastKicker.TeamSide == TeamSide.Home) HomeShots++;
                    else AwayShots++;
                }

                if (power01 >= 0.55f)
                {
                    GenerateImpulse((_rules != null ? _rules.HeavyShotImpulse : 0.35f) * power01);
                    TriggerHitStop(_rules != null ? _rules.HitStopSeconds : 0.045f);
                }
            }
        }

        private void HandlePostHit(Vector3 point, float intensity01)
        {
            PlayClip(_postClip, intensity01);
            GenerateImpulse((_rules != null ? _rules.PostHitImpulse : 0.45f) * intensity01);
        }

        private void GenerateImpulse(float amplitude)
        {
            if (_impulseSource != null)
            {
                _impulseSource.GenerateImpulse(amplitude);
            }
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
            Time.timeScale = 1f;
            _hitStopRoutine = null;
        }

        private void PlayClip(AudioClip clip, float volume)
        {
            if (_sfxSource != null && clip != null)
            {
                _sfxSource.PlayOneShot(clip, Mathf.Clamp01(volume));
            }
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
