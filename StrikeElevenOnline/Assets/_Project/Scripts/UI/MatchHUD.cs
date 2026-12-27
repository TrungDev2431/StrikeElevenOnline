using System.Collections;
using StrikeEleven.Core;
using StrikeEleven.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StrikeEleven.UI
{
    public class MatchHUD : MonoBehaviour
    {
        [Header("Top Scoreboard")]
        [SerializeField] private TextMeshProUGUI _scoreText;
        [SerializeField] private TextMeshProUGUI _clockText;

        [Header("Active Player Power & Stamina")]
        [SerializeField] private Image _staminaFill;
        [SerializeField] private Image _powerFill;
        [SerializeField] private GameObject _powerBarRoot;
        [SerializeField] private TextMeshProUGUI _finesseBadge;

        [Header("Center Overlays")]
        [SerializeField] private TextMeshProUGUI _countdownText;
        [SerializeField] private RectTransform _goalBannerRoot;
        [SerializeField] private TextMeshProUGUI _goalBannerText;
        [SerializeField] private GameObject _replayBadge;

        [Header("Full Time Modal")]
        [SerializeField] private GameObject _fullTimePanel;
        [SerializeField] private TextMeshProUGUI _fullTimeScoreText;
        [SerializeField] private TextMeshProUGUI _fullTimeStatsText;
        [SerializeField] private Button _rematchButton;

        [Header("Title & Pause Shell")]
        [SerializeField] private GameObject _titlePanel;
        [SerializeField] private TextMeshProUGUI _careerStatsText;
        [SerializeField] private Button _playVsAiButton;
        [SerializeField] private Button _openOnlineButton;
        [SerializeField] private Button _titleMuteButton;
        [SerializeField] private TextMeshProUGUI _titleMuteLabel;
        [SerializeField] private Button _quitButton;

        [SerializeField] private GameObject _onlinePanel;
        [SerializeField] private TMP_InputField _joinAddressInput;
        [SerializeField] private Button _hostButton;
        [SerializeField] private Button _joinButton;
        [SerializeField] private Button _onlineBackButton;
        [SerializeField] private TextMeshProUGUI _onlineStatusText;

        [SerializeField] private GameObject _pausePanel;
        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _pauseRematchButton;
        [SerializeField] private Button _mainMenuButton;
        [SerializeField] private Button _pauseMuteButton;
        [SerializeField] private TextMeshProUGUI _pauseMuteLabel;

        [Header("Polish Extras")]
        [SerializeField] private RectTransform _overheadPowerRoot;
        [SerializeField] private Image _overheadPowerFill;
        [SerializeField] private TextMeshProUGUI _controlsHintText;
        [SerializeField] private Button _titleControlsButton;
        [SerializeField] private TextMeshProUGUI _titleControlsLabel;
        [SerializeField] private Button _pauseControlsButton;
        [SerializeField] private TextMeshProUGUI _pauseControlsLabel;

        [Header("Audit Shell & Transitions")]
        [SerializeField] private GameObject _gameplayHudRoot;
        [SerializeField] private Button _fullTimeMainMenuButton;
        [SerializeField] private Slider _pauseSfxSlider;
        [SerializeField] private Slider _pauseCrowdSlider;
        [SerializeField] private CanvasGroup _screenFadeGroup;

        [Header("Phase 10 Vietnamese UI, Guide & Ceremony")]
        [SerializeField] private Button _titleGuideButton;
        [SerializeField] private Button _pauseGuideButton;
        [SerializeField] private GameObject _guidePanel;
        [SerializeField] private Button _guideCloseButton;
        [SerializeField] private TextMeshProUGUI _guideCol1Text;
        [SerializeField] private TextMeshProUGUI _guideCol2Text;
        [SerializeField] private TextMeshProUGUI _guideCol3Text;
        [SerializeField] private TextMeshProUGUI _powerSkillLabel;
        [SerializeField] private GameObject _ceremonyBannerRoot;
        [SerializeField] private TextMeshProUGUI _ceremonyBannerText;

        [Header("Phase 12 Shot Skill Callout")]
        [SerializeField] private TextMeshProUGUI _shotCalloutText;

        [Header("Phase 13 Local 2P Mode")]
        [SerializeField] private Button _playLocal2PButton;
        [SerializeField] private GameObject _p2StaminaRoot;
        [SerializeField] private Image _p2StaminaFill;
        [SerializeField] private TextMeshProUGUI _staminaP1Label;
        [SerializeField] private RectTransform _overheadPowerRootP2;
        [SerializeField] private Image _overheadPowerFillP2;

        [SerializeField] private MatchManager _matchManager;
        private Canvas _parentCanvas;
        private RectTransform _canvasRect;
        private Camera _mainCam;
        private Coroutine _goalAnimRoutine;
        private Coroutine _fadeRoutine;
        private Coroutine _calloutRoutine;
        private int _lastHomeScore = -1;
        private int _lastAwayScore = -1;
        private int _lastClockSec = -1;
        private bool _lastUseWasd;
        private bool _isLocalTwoPlayer;
        private int _lastHintKey = -1;

        public GameObject GameplayHudRoot => _gameplayHudRoot;
        public Button FullTimeMainMenuButton => _fullTimeMainMenuButton;
        public GameObject GuidePanel => _guidePanel;
        public Button TitleGuideButton => _titleGuideButton;
        public Button PauseGuideButton => _pauseGuideButton;
        public Button GuideCloseButton => _guideCloseButton;
        public GameObject CeremonyBannerRoot => _ceremonyBannerRoot;
        public TextMeshProUGUI ShotCalloutText => _shotCalloutText;
        public Button PlayLocal2PButton => _playLocal2PButton;
        public GameObject P2StaminaRoot => _p2StaminaRoot;

        public GameObject TitlePanel => _titlePanel;
        public GameObject PausePanel => _pausePanel;
        public GameObject OnlinePanel => _onlinePanel;
        public TMP_InputField JoinAddressInput => _joinAddressInput;
        public Button HostButton => _hostButton;
        public Button JoinButton => _joinButton;
        public Button OnlineBackButton => _onlineBackButton;

        public void Wire(
            MatchManager matchManager,
            TextMeshProUGUI scoreText,
            TextMeshProUGUI clockText,
            Image staminaFill,
            Image powerFill,
            GameObject powerBarRoot,
            TextMeshProUGUI finesseBadge,
            TextMeshProUGUI countdownText,
            RectTransform goalBannerRoot,
            TextMeshProUGUI goalBannerText,
            GameObject replayBadge,
            GameObject fullTimePanel,
            TextMeshProUGUI fullTimeScoreText,
            TextMeshProUGUI fullTimeStatsText,
            Button rematchButton)
        {
            _matchManager = matchManager;
            _scoreText = scoreText;
            _clockText = clockText;
            _staminaFill = staminaFill;
            _powerFill = powerFill;
            _powerBarRoot = powerBarRoot;
            _finesseBadge = finesseBadge;
            _countdownText = countdownText;
            _goalBannerRoot = goalBannerRoot;
            _goalBannerText = goalBannerText;
            _replayBadge = replayBadge;
            _fullTimePanel = fullTimePanel;
            _fullTimeScoreText = fullTimeScoreText;
            _fullTimeStatsText = fullTimeStatsText;
            _rematchButton = rematchButton;
        }

        public void WireShell(
            GameObject titlePanel,
            TextMeshProUGUI careerStatsText,
            Button playVsAiButton,
            Button openOnlineButton,
            Button titleMuteButton,
            TextMeshProUGUI titleMuteLabel,
            Button quitButton,
            GameObject onlinePanel,
            TMP_InputField joinAddressInput,
            Button hostButton,
            Button joinButton,
            Button onlineBackButton,
            TextMeshProUGUI onlineStatusText,
            GameObject pausePanel,
            Button resumeButton,
            Button pauseRematchButton,
            Button mainMenuButton,
            Button pauseMuteButton,
            TextMeshProUGUI pauseMuteLabel)
        {
            _titlePanel = titlePanel;
            _careerStatsText = careerStatsText;
            _playVsAiButton = playVsAiButton;
            _openOnlineButton = openOnlineButton;
            _titleMuteButton = titleMuteButton;
            _titleMuteLabel = titleMuteLabel;
            _quitButton = quitButton;
            _onlinePanel = onlinePanel;
            _joinAddressInput = joinAddressInput;
            _hostButton = hostButton;
            _joinButton = joinButton;
            _onlineBackButton = onlineBackButton;
            _onlineStatusText = onlineStatusText;
            _pausePanel = pausePanel;
            _resumeButton = resumeButton;
            _pauseRematchButton = pauseRematchButton;
            _mainMenuButton = mainMenuButton;
            _pauseMuteButton = pauseMuteButton;
            _pauseMuteLabel = pauseMuteLabel;
        }

        public void WirePolishExtras(
            RectTransform overheadPowerRoot,
            Image overheadPowerFill,
            TextMeshProUGUI controlsHintText,
            Button titleControlsButton,
            TextMeshProUGUI titleControlsLabel,
            Button pauseControlsButton,
            TextMeshProUGUI pauseControlsLabel)
        {
            _overheadPowerRoot = overheadPowerRoot;
            _overheadPowerFill = overheadPowerFill;
            _controlsHintText = controlsHintText;
            _titleControlsButton = titleControlsButton;
            _titleControlsLabel = titleControlsLabel;
            _pauseControlsButton = pauseControlsButton;
            _pauseControlsLabel = pauseControlsLabel;
        }

        public void WireAuditShell(
            GameObject gameplayHudRoot,
            Button fullTimeMainMenuButton,
            Slider pauseSfxSlider,
            Slider pauseCrowdSlider,
            CanvasGroup screenFadeGroup)
        {
            _gameplayHudRoot = gameplayHudRoot;
            _fullTimeMainMenuButton = fullTimeMainMenuButton;
            _pauseSfxSlider = pauseSfxSlider;
            _pauseCrowdSlider = pauseCrowdSlider;
            _screenFadeGroup = screenFadeGroup;
        }

        public void WirePhase10Extras(
            Button titleGuideButton,
            Button pauseGuideButton,
            GameObject guidePanel,
            Button guideCloseButton,
            TextMeshProUGUI guideCol1Text,
            TextMeshProUGUI guideCol2Text,
            TextMeshProUGUI guideCol3Text,
            TextMeshProUGUI powerSkillLabel,
            GameObject ceremonyBannerRoot,
            TextMeshProUGUI ceremonyBannerText)
        {
            _titleGuideButton = titleGuideButton;
            _pauseGuideButton = pauseGuideButton;
            _guidePanel = guidePanel;
            _guideCloseButton = guideCloseButton;
            _guideCol1Text = guideCol1Text;
            _guideCol2Text = guideCol2Text;
            _guideCol3Text = guideCol3Text;
            _powerSkillLabel = powerSkillLabel;
            _ceremonyBannerRoot = ceremonyBannerRoot;
            _ceremonyBannerText = ceremonyBannerText;
        }

        public void WirePhase12Extras(TextMeshProUGUI shotCalloutText)
        {
            _shotCalloutText = shotCalloutText;
        }

        public void WirePhase13Extras(
            Button playLocal2PButton,
            GameObject p2StaminaRoot,
            Image p2StaminaFill,
            TextMeshProUGUI staminaP1Label,
            RectTransform overheadPowerRootP2,
            Image overheadPowerFillP2)
        {
            _playLocal2PButton = playLocal2PButton;
            _p2StaminaRoot = p2StaminaRoot;
            _p2StaminaFill = p2StaminaFill;
            _staminaP1Label = staminaP1Label;
            _overheadPowerRootP2 = overheadPowerRootP2;
            _overheadPowerFillP2 = overheadPowerFillP2;
        }

        public void ShowShotCallout(string text, Color color, float duration = 1.05f)
        {
            if (_shotCalloutText == null || string.IsNullOrEmpty(text)) return;
            _shotCalloutText.text = text;
            _shotCalloutText.color = new Color(color.r, color.g, color.b, 1f);
            _shotCalloutText.rectTransform.localScale = Vector3.one;
            _shotCalloutText.gameObject.SetActive(true);
            if (!isActiveAndEnabled) return;
            if (_calloutRoutine != null) StopCoroutine(_calloutRoutine);
            _calloutRoutine = StartCoroutine(AnimateShotCallout(duration));
        }

        public void HideShotCallout()
        {
            if (_calloutRoutine != null)
            {
                StopCoroutine(_calloutRoutine);
                _calloutRoutine = null;
            }
            if (_shotCalloutText != null) _shotCalloutText.gameObject.SetActive(false);
        }

        private IEnumerator AnimateShotCallout(float duration)
        {
            RectTransform rt = _shotCalloutText.rectTransform;
            Color baseColor = _shotCalloutText.color;
            const float inDur = 0.22f;
            float fadeDur = Mathf.Max(0.18f, Mathf.Min(0.32f, duration * 0.28f));
            float holdDur = Mathf.Max(0.12f, duration - inDur - fadeDur);

            float t = 0f;
            while (t < 1f)
            {
                t += Time.unscaledDeltaTime / inDur;
                float s = EaseOutBack(Mathf.Clamp01(t));
                rt.localScale = new Vector3(s, s, 1f);
                yield return null;
            }
            rt.localScale = Vector3.one;

            t = 0f;
            while (t < holdDur)
            {
                t += Time.unscaledDeltaTime;
                yield return null;
            }

            t = 0f;
            while (t < 1f)
            {
                t += Time.unscaledDeltaTime / fadeDur;
                float a = Mathf.Lerp(1f, 0f, Mathf.Clamp01(t));
                _shotCalloutText.color = new Color(baseColor.r, baseColor.g, baseColor.b, a);
                yield return null;
            }
            _shotCalloutText.gameObject.SetActive(false);
            _calloutRoutine = null;
        }

        private void Awake()
        {
            if (_matchManager == null) _matchManager = FindFirstObjectByType<MatchManager>();
            _parentCanvas = GetComponent<Canvas>();
            _canvasRect = _parentCanvas != null ? _parentCanvas.transform as RectTransform : null;

            BindButton(_rematchButton, () => _matchManager?.Rematch());
            BindButton(_fullTimeMainMenuButton, () => _matchManager?.OpenMainMenu());
            BindButton(_playVsAiButton, () => _matchManager?.StartNewMatch());
            BindButton(_playLocal2PButton, () => _matchManager?.StartLocalTwoPlayerMatch());
            BindButton(_openOnlineButton, ShowOnlinePanel);
            BindButton(_onlineBackButton, HideOnlinePanel);
            BindButton(_titleMuteButton, () => _matchManager?.ToggleMute());
            BindButton(_titleControlsButton, () => _matchManager?.ToggleControlsScheme());
            BindButton(_titleGuideButton, ShowGuidePanel);
            BindButton(_pauseGuideButton, ShowGuidePanel);
            BindButton(_guideCloseButton, HideGuidePanel);
            BindButton(_quitButton, QuitGame);
            BindButton(_resumeButton, () => _matchManager?.SetPaused(false));
            BindButton(_pauseRematchButton, () => _matchManager?.Rematch());
            BindButton(_mainMenuButton, () => _matchManager?.OpenMainMenu());
            BindButton(_pauseMuteButton, () => _matchManager?.ToggleMute());
            BindButton(_pauseControlsButton, () => _matchManager?.ToggleControlsScheme());

            if (_pauseSfxSlider != null)
            {
                _pauseSfxSlider.onValueChanged.RemoveAllListeners();
                _pauseSfxSlider.onValueChanged.AddListener(v => _matchManager?.SetSfxVolume(v));
            }
            if (_pauseCrowdSlider != null)
            {
                _pauseCrowdSlider.onValueChanged.RemoveAllListeners();
                _pauseCrowdSlider.onValueChanged.AddListener(v => _matchManager?.SetCrowdVolume(v));
            }
        }

        private void BindButton(Button btn, UnityEngine.Events.UnityAction action)
        {
            if (btn == null) return;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() =>
            {
                _matchManager?.PlayUiClick();
                action?.Invoke();
            });
        }

        public void ShowTitleMenu(LocalCareerProfileData profile)
        {
            if (_gameplayHudRoot != null) _gameplayHudRoot.SetActive(false);
            if (_titlePanel != null) _titlePanel.SetActive(true);
            if (_onlinePanel != null) _onlinePanel.SetActive(false);
            if (_guidePanel != null) _guidePanel.SetActive(false);
            if (_p2StaminaRoot != null) _p2StaminaRoot.SetActive(false);
            if (_overheadPowerRootP2 != null) _overheadPowerRootP2.gameObject.SetActive(false);
            HideCeremonyBanner();
            HideShotCallout();
            if (_careerStatsText != null)
            {
                _careerStatsText.text = VietnameseStrings.FormatCareer(profile);
            }
            PlayScreenFade();
        }

        public void HideTitleMenu()
        {
            if (_titlePanel != null) _titlePanel.SetActive(false);
            if (_onlinePanel != null) _onlinePanel.SetActive(false);
            if (_guidePanel != null) _guidePanel.SetActive(false);
            HideShotCallout();
            if (_gameplayHudRoot != null) _gameplayHudRoot.SetActive(true);
            PlayScreenFade();
        }

        public void ShowGuidePanel()
        {
            RefreshGuideColumns();
            if (_guidePanel != null) _guidePanel.SetActive(true);
        }

        public void HideGuidePanel()
        {
            if (_guidePanel != null) _guidePanel.SetActive(false);
        }

        private void RefreshGuideColumns()
        {
            VietnameseStrings.GetGuideColumns(_lastUseWasd, _isLocalTwoPlayer, out string c1, out string c2, out string c3);
            if (_guideCol1Text != null) _guideCol1Text.text = c1;
            if (_guideCol2Text != null) _guideCol2Text.text = c2;
            if (_guideCol3Text != null) _guideCol3Text.text = c3;
        }

        public void SetLocalTwoPlayerUI(bool active)
        {
            _isLocalTwoPlayer = active;
            _lastHintKey = -1;
            if (_p2StaminaRoot != null) _p2StaminaRoot.SetActive(active);
            if (_staminaP1Label != null)
            {
                _staminaP1Label.text = active ? VietnameseStrings.StaminaLabelP1 : VietnameseStrings.StaminaLabel;
            }
            if (!active && _overheadPowerRootP2 != null)
            {
                _overheadPowerRootP2.gameObject.SetActive(false);
            }
            if (_pauseControlsLabel != null)
            {
                _pauseControlsLabel.text = active
                    ? VietnameseStrings.ControlsLocal2P
                    : (_lastUseWasd ? VietnameseStrings.ControlsWasd : VietnameseStrings.ControlsArrows);
            }
            if (_pauseControlsButton != null)
            {
                _pauseControlsButton.interactable = !active;
            }
            if (_controlsHintText != null)
            {
                _controlsHintText.text = active
                    ? VietnameseStrings.GetLocalTwoPlayerHint()
                    : VietnameseStrings.GetContextualHint(hasBall: true, inAttackingThird: false, _lastUseWasd);
            }
            RefreshGuideColumns();
        }

        public void ShowCeremonyBanner(TeamSide winner)
        {
            if (_ceremonyBannerRoot != null) _ceremonyBannerRoot.SetActive(true);
            if (_ceremonyBannerText != null)
            {
                _ceremonyBannerText.text = (winner == TeamSide.Home ? VietnameseStrings.ChampionHome : VietnameseStrings.ChampionAway)
                    + "\n<size=68%>" + VietnameseStrings.CeremonyBadge + "</size>";
            }
        }

        public void HideCeremonyBanner()
        {
            if (_ceremonyBannerRoot != null) _ceremonyBannerRoot.SetActive(false);
        }

        public void ShowGoldenGoalBanner()
        {
            if (_goalBannerRoot == null || _goalBannerText == null) return;
            _goalBannerText.text = VietnameseStrings.GoldenGoalBanner;
            _goalBannerText.color = Palette.AccentGold;
            _goalBannerRoot.gameObject.SetActive(true);
            if (_goalAnimRoutine != null) StopCoroutine(_goalAnimRoutine);
            _goalAnimRoutine = StartCoroutine(AnimateGoalBanner());
        }

        public void UpdateVolumeSliders(float sfx, float crowd)
        {
            if (_pauseSfxSlider != null) _pauseSfxSlider.SetValueWithoutNotify(Mathf.Clamp01(sfx));
            if (_pauseCrowdSlider != null) _pauseCrowdSlider.SetValueWithoutNotify(Mathf.Clamp01(crowd));
        }

        public void PlayScreenFade(float duration = 0.24f)
        {
            if (_screenFadeGroup == null || !isActiveAndEnabled) return;
            if (_fadeRoutine != null) StopCoroutine(_fadeRoutine);
            _fadeRoutine = StartCoroutine(ScreenFadeCoroutine(duration));
        }

        private IEnumerator ScreenFadeCoroutine(float duration)
        {
            float d = Mathf.Max(0.05f, duration);
            float t = 0f;
            _screenFadeGroup.alpha = 0.55f;
            while (t < 1f)
            {
                t += Time.unscaledDeltaTime / d;
                _screenFadeGroup.alpha = Mathf.Lerp(0.55f, 0f, Mathf.Clamp01(t));
                yield return null;
            }
            _screenFadeGroup.alpha = 0f;
            _fadeRoutine = null;
        }

        public void ShowOnlinePanel()
        {
            if (_onlinePanel != null) _onlinePanel.SetActive(true);
        }

        public void HideOnlinePanel()
        {
            if (_onlinePanel != null) _onlinePanel.SetActive(false);
        }

        public void SetOnlineStatus(string message)
        {
            if (_onlineStatusText != null) _onlineStatusText.text = message;
        }

        public void ShowPauseMenu()
        {
            if (_pausePanel != null) _pausePanel.SetActive(true);
        }

        public void HidePauseMenu()
        {
            if (_pausePanel != null) _pausePanel.SetActive(false);
        }

        public void UpdateMuteLabel(bool muted)
        {
            string label = muted ? VietnameseStrings.SoundOff : VietnameseStrings.SoundOn;
            if (_titleMuteLabel != null) _titleMuteLabel.text = label;
            if (_pauseMuteLabel != null) _pauseMuteLabel.text = label;
        }

        public void UpdateControlsSchemeUI(bool useWasd)
        {
            _lastUseWasd = useWasd;
            _lastHintKey = -1;
            string btnLabel = useWasd ? VietnameseStrings.ControlsWasd : VietnameseStrings.ControlsArrows;
            if (_titleControlsLabel != null) _titleControlsLabel.text = btnLabel;
            if (_pauseControlsLabel != null)
            {
                _pauseControlsLabel.text = _isLocalTwoPlayer ? VietnameseStrings.ControlsLocal2P : btnLabel;
            }
            if (_controlsHintText != null)
            {
                _controlsHintText.text = _isLocalTwoPlayer
                    ? VietnameseStrings.GetLocalTwoPlayerHint()
                    : VietnameseStrings.GetContextualHint(hasBall: true, inAttackingThird: false, useWasd);
            }
            RefreshGuideColumns();
        }

        public void ShowReplayBadge()
        {
            if (_replayBadge != null) _replayBadge.SetActive(true);
        }

        public void HideReplayBadge()
        {
            if (_replayBadge != null) _replayBadge.SetActive(false);
        }

        public void UpdateScoreAndClock(int homeScore, int awayScore, float timeRemaining)
        {
            if (_scoreText != null && (homeScore != _lastHomeScore || awayScore != _lastAwayScore))
            {
                _lastHomeScore = homeScore;
                _lastAwayScore = awayScore;
                _scoreText.text = VietnameseStrings.FormatScore(homeScore, awayScore);
            }
            if (_clockText != null)
            {
                int sec = Mathf.CeilToInt(Mathf.Max(0f, timeRemaining));
                if (sec != _lastClockSec)
                {
                    _lastClockSec = sec;
                    _clockText.text = $"{sec / 60:00}:{sec % 60:00}";
                }
            }
        }

        public void UpdateActivePlayerHud(PlayerAgent activePlayer, PlayerInputBrain input)
        {
            if (_staminaFill != null && activePlayer != null)
            {
                _staminaFill.fillAmount = Mathf.Lerp(
                    _staminaFill.fillAmount,
                    activePlayer.Motor.StaminaNormalized,
                    Time.deltaTime * 10f);
            }

            if (activePlayer != null && _controlsHintText != null)
            {
                if (_isLocalTwoPlayer)
                {
                    if (_lastHintKey != 99)
                    {
                        _lastHintKey = 99;
                        _controlsHintText.text = VietnameseStrings.GetLocalTwoPlayerHint();
                    }
                }
                else
                {
                    bool hasBall = activePlayer.HasBall;
                    bool attackingThird = activePlayer.transform.position.x > 6f;
                    int key = (hasBall ? 1 : 0) | (attackingThird ? 2 : 0) | (_lastUseWasd ? 4 : 0);
                    if (key != _lastHintKey)
                    {
                        _lastHintKey = key;
                        _controlsHintText.text = VietnameseStrings.GetContextualHint(hasBall, attackingThird, _lastUseWasd);
                    }
                }
            }

            bool charging = input != null && input.IsCharging;
            float power01 = charging ? input.ChargeNormalized : 0f;
            PlayerInputBrain.ChargeAction chargeAction = input != null ? input.ActiveChargeAction : PlayerInputBrain.ChargeAction.None;
            bool finesseHeld = input != null && (input.IsFinesseModifierHeld || chargeAction == PlayerInputBrain.ChargeAction.FinesseShot);
            bool powerHeld = input != null && (input.IsPowerShotModifierHeld || chargeAction == PlayerInputBrain.ChargeAction.PowerDriveShot);

            UpdatePowerBarVisuals(charging, power01, finesseHeld, powerHeld, chargeAction);
            UpdateOverheadPowerBarAt(_overheadPowerRoot, _overheadPowerFill, activePlayer != null ? activePlayer.transform : null, charging, power01, chargeAction);
        }

        public void UpdateSecondPlayerHud(PlayerAgent p2Active, PlayerInputBrain p2Input)
        {
            if (_p2StaminaFill != null && p2Active != null)
            {
                _p2StaminaFill.fillAmount = Mathf.Lerp(
                    _p2StaminaFill.fillAmount,
                    p2Active.Motor.StaminaNormalized,
                    Time.deltaTime * 10f);
            }

            bool charging = p2Input != null && p2Input.IsCharging;
            float power01 = charging ? p2Input.ChargeNormalized : 0f;
            PlayerInputBrain.ChargeAction chargeAction = p2Input != null ? p2Input.ActiveChargeAction : PlayerInputBrain.ChargeAction.None;
            UpdateOverheadPowerBarAt(_overheadPowerRootP2, _overheadPowerFillP2, p2Active != null ? p2Active.transform : null, charging, power01, chargeAction);
        }

        public void UpdateClientPlayerHud(Transform activeAwayTransform, bool isCharging, float charge01, bool isFinesse,
            PlayerInputBrain.ChargeAction action = PlayerInputBrain.ChargeAction.None)
        {
            UpdatePowerBarVisuals(isCharging, charge01, isFinesse, action == PlayerInputBrain.ChargeAction.PowerDriveShot, action);
            UpdateOverheadPowerBarAt(_overheadPowerRoot, _overheadPowerFill, activeAwayTransform, isCharging, charge01, action);
        }

        private Color ResolvePowerColor(float power01, PlayerInputBrain.ChargeAction action)
        {
            return action switch
            {
                PlayerInputBrain.ChargeAction.PowerDriveShot => Color.Lerp(new Color(1f, 0.45f, 0.12f), new Color(1f, 0.18f, 0.08f), power01),
                PlayerInputBrain.ChargeAction.FinesseShot => Color.Lerp(Palette.ActiveRing, Palette.AccentGold, power01 * 0.55f),
                PlayerInputBrain.ChargeAction.LowDrivenShot => Palette.AccentGold,
                PlayerInputBrain.ChargeAction.LoftedThroughBall => Palette.ActiveRing,
                _ => power01 < 0.5f
                    ? Color.Lerp(Palette.PowerLow, Palette.PowerMid, power01 * 2f)
                    : Color.Lerp(Palette.PowerMid, Palette.PowerHigh, (power01 - 0.5f) * 2f)
            };
        }

        private string ResolveSkillBadge(bool finesseHeld, bool powerHeld, PlayerInputBrain.ChargeAction action)
        {
            if (action == PlayerInputBrain.ChargeAction.PowerDriveShot || powerHeld) return VietnameseStrings.SkillPowerDrive;
            if (action == PlayerInputBrain.ChargeAction.FinesseShot || finesseHeld) return VietnameseStrings.SkillFinesse;
            if (action == PlayerInputBrain.ChargeAction.LowDrivenShot) return VietnameseStrings.SkillLowDriven;
            if (action == PlayerInputBrain.ChargeAction.LoftedThroughBall) return VietnameseStrings.SkillLoftThrough;
            if (action == PlayerInputBrain.ChargeAction.Shot) return VietnameseStrings.SkillNormalShot;
            return string.Empty;
        }

        private void UpdatePowerBarVisuals(bool charging, float power01, bool finesseHeld, bool powerHeld, PlayerInputBrain.ChargeAction action)
        {
            if (_powerBarRoot != null) _powerBarRoot.SetActive(charging);

            Color barColor = ResolvePowerColor(power01, action);
            if (charging && _powerFill != null)
            {
                _powerFill.fillAmount = power01;
                _powerFill.color = barColor;
            }

            string badge = ResolveSkillBadge(finesseHeld, powerHeld, action);
            bool showBadge = !string.IsNullOrEmpty(badge) && (charging || finesseHeld || powerHeld);
            if (_finesseBadge != null)
            {
                _finesseBadge.gameObject.SetActive(showBadge);
                if (showBadge)
                {
                    _finesseBadge.text = badge;
                    _finesseBadge.color = (powerHeld || action == PlayerInputBrain.ChargeAction.PowerDriveShot)
                        ? new Color(1f, 0.42f, 0.14f)
                        : Palette.AccentGold;
                }
            }
            if (_powerSkillLabel != null)
            {
                _powerSkillLabel.gameObject.SetActive(showBadge && charging);
                if (showBadge && charging) _powerSkillLabel.text = badge;
            }
        }

        private void UpdateOverheadPowerBarAt(RectTransform root, Image fill, Transform playerTransform, bool charging, float charge01, PlayerInputBrain.ChargeAction action)
        {
            if (root == null) return;
            if (_mainCam == null) _mainCam = Camera.main;
            Camera cam = _mainCam;
            if (!charging || playerTransform == null || cam == null || _canvasRect == null)
            {
                root.gameObject.SetActive(false);
                return;
            }

            Vector3 worldPos = playerTransform.position + Vector3.up * 2.45f;
            Vector3 screenPos = cam.WorldToScreenPoint(worldPos);
            if (screenPos.z <= 0f)
            {
                root.gameObject.SetActive(false);
                return;
            }

            Camera uiCam = _parentCanvas != null && _parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? _parentCanvas.worldCamera
                : null;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasRect, screenPos, uiCam, out Vector2 localPt))
            {
                root.gameObject.SetActive(true);
                root.anchoredPosition = localPt;
                if (fill != null)
                {
                    fill.fillAmount = charge01;
                    fill.color = ResolvePowerColor(charge01, action);
                }
            }
            else
            {
                root.gameObject.SetActive(false);
            }
        }

        public void ShowCountdown(int number)
        {
            if (_countdownText == null) return;
            _countdownText.gameObject.SetActive(true);
            _countdownText.text = number > 0 ? number.ToString() : VietnameseStrings.KickOff;
        }

        public void HideCountdown()
        {
            if (_countdownText != null) _countdownText.gameObject.SetActive(false);
        }

        public void ShowGoalBanner(TeamSide scoringTeam)
        {
            if (_goalBannerRoot == null || _goalBannerText == null) return;

            _goalBannerText.text = scoringTeam == TeamSide.Home ? VietnameseStrings.GoalHome : VietnameseStrings.GoalAway;
            _goalBannerText.color = scoringTeam == TeamSide.Home ? Palette.AccentGold : Palette.AwayPrimary;
            _goalBannerRoot.gameObject.SetActive(true);

            if (_goalAnimRoutine != null) StopCoroutine(_goalAnimRoutine);
            _goalAnimRoutine = StartCoroutine(AnimateGoalBanner());
        }

        public void HideGoalBanner()
        {
            if (_goalAnimRoutine != null)
            {
                StopCoroutine(_goalAnimRoutine);
                _goalAnimRoutine = null;
            }
            if (_goalBannerRoot != null) _goalBannerRoot.gameObject.SetActive(false);
        }

        public void ShowFullTime(int homeScore, int awayScore, int homeShots, int awayShots, int trophiesWon = 0)
        {
            if (_fullTimePanel == null) return;
            _fullTimePanel.SetActive(true);

            if (_fullTimeScoreText != null)
                _fullTimeScoreText.text = VietnameseStrings.FormatFullTimeResult(homeScore, awayScore);
            if (_fullTimeStatsText != null)
                _fullTimeStatsText.text = VietnameseStrings.FormatFullTimeStats(homeShots, awayShots, trophiesWon);
        }

        public void HideFullTime()
        {
            if (_fullTimePanel != null) _fullTimePanel.SetActive(false);
        }

        private static void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private IEnumerator AnimateGoalBanner()
        {
            const float duration = 0.38f;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.unscaledDeltaTime / duration;
                float s = EaseOutBack(Mathf.Clamp01(t));
                _goalBannerRoot.localScale = new Vector3(s, s, 1f);
                yield return null;
            }
            _goalBannerRoot.localScale = Vector3.one;
            _goalAnimRoutine = null;
        }

        private static float EaseOutBack(float x)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
        }
    }
}
