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

        [SerializeField] private MatchManager _matchManager;
        private Canvas _parentCanvas;
        private RectTransform _canvasRect;
        private Camera _mainCam;
        private Coroutine _goalAnimRoutine;
        private Coroutine _fadeRoutine;
        private int _lastHomeScore = -1;
        private int _lastAwayScore = -1;
        private int _lastClockSec = -1;

        public GameObject GameplayHudRoot => _gameplayHudRoot;
        public Button FullTimeMainMenuButton => _fullTimeMainMenuButton;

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

        private void Awake()
        {
            if (_matchManager == null) _matchManager = FindFirstObjectByType<MatchManager>();
            _parentCanvas = GetComponent<Canvas>();
            _canvasRect = _parentCanvas != null ? _parentCanvas.transform as RectTransform : null;

            BindButton(_rematchButton, () => _matchManager?.Rematch());
            BindButton(_fullTimeMainMenuButton, () => _matchManager?.OpenMainMenu());
            BindButton(_playVsAiButton, () => _matchManager?.StartNewMatch());
            BindButton(_openOnlineButton, ShowOnlinePanel);
            BindButton(_onlineBackButton, HideOnlinePanel);
            BindButton(_titleMuteButton, () => _matchManager?.ToggleMute());
            BindButton(_titleControlsButton, () => _matchManager?.ToggleControlsScheme());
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
            if (_careerStatsText != null && profile != null)
            {
                _careerStatsText.text = $"Career: {profile.Wins}W - {profile.Draws}D - {profile.Losses}L  |  Goals: {profile.GoalsFor}:{profile.GoalsAgainst}";
            }
            PlayScreenFade();
        }

        public void HideTitleMenu()
        {
            if (_titlePanel != null) _titlePanel.SetActive(false);
            if (_onlinePanel != null) _onlinePanel.SetActive(false);
            if (_gameplayHudRoot != null) _gameplayHudRoot.SetActive(true);
            PlayScreenFade();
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
            string label = muted ? "SOUND: OFF" : "SOUND: ON";
            if (_titleMuteLabel != null) _titleMuteLabel.text = label;
            if (_pauseMuteLabel != null) _pauseMuteLabel.text = label;
        }

        public void UpdateControlsSchemeUI(bool useWasd)
        {
            string btnLabel = useWasd ? "CONTROLS: WASD" : "CONTROLS: ARROWS";
            if (_titleControlsLabel != null) _titleControlsLabel.text = btnLabel;
            if (_pauseControlsLabel != null) _pauseControlsLabel.text = btnLabel;
            if (_controlsHintText != null)
            {
                _controlsHintText.text = useWasd
                    ? "WASD Move | Shift Sprint | O Jockey | Q Switch/Run | Q+I Loft | U Lob | J Pass | I Through | K Shoot | L+K Finesse | ESC Pause"
                    : "Arrows Move | E Sprint | C Jockey | Q Switch/Run | Q+W Loft | A Lob | S Pass | W Through | D Shoot | Z+D Finesse | ESC Pause";
            }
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
                _scoreText.text = $"BLUE  {homeScore} - {awayScore}  RED";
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

            bool charging = input != null && input.IsCharging;
            float power01 = charging ? input.ChargeNormalized : 0f;
            UpdatePowerBarVisuals(charging, power01, input != null && input.IsFinesseModifierHeld);
            UpdateOverheadPowerBar(activePlayer != null ? activePlayer.transform : null, charging, power01);
        }

        public void UpdateClientPlayerHud(Transform activeAwayTransform, bool isCharging, float charge01, bool isFinesse)
        {
            UpdatePowerBarVisuals(isCharging, charge01, isFinesse);
            UpdateOverheadPowerBar(activeAwayTransform, isCharging, charge01);
        }

        private void UpdatePowerBarVisuals(bool charging, float power01, bool finesseHeld)
        {
            if (_powerBarRoot != null) _powerBarRoot.SetActive(charging);

            if (charging && _powerFill != null)
            {
                _powerFill.fillAmount = power01;
                _powerFill.color = power01 < 0.5f
                    ? Color.Lerp(Palette.PowerLow, Palette.PowerMid, power01 * 2f)
                    : Color.Lerp(Palette.PowerMid, Palette.PowerHigh, (power01 - 0.5f) * 2f);
            }

            if (_finesseBadge != null)
            {
                _finesseBadge.gameObject.SetActive(finesseHeld);
            }
        }

        private void UpdateOverheadPowerBar(Transform playerTransform, bool charging, float charge01)
        {
            if (_overheadPowerRoot == null) return;
            if (_mainCam == null) _mainCam = Camera.main;
            Camera cam = _mainCam;
            if (!charging || playerTransform == null || cam == null || _canvasRect == null)
            {
                _overheadPowerRoot.gameObject.SetActive(false);
                return;
            }

            Vector3 worldPos = playerTransform.position + Vector3.up * 2.45f;
            Vector3 screenPos = cam.WorldToScreenPoint(worldPos);
            if (screenPos.z <= 0f)
            {
                _overheadPowerRoot.gameObject.SetActive(false);
                return;
            }

            Camera uiCam = _parentCanvas != null && _parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? _parentCanvas.worldCamera
                : null;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasRect, screenPos, uiCam, out Vector2 localPt))
            {
                _overheadPowerRoot.gameObject.SetActive(true);
                _overheadPowerRoot.anchoredPosition = localPt;
                if (_overheadPowerFill != null)
                {
                    _overheadPowerFill.fillAmount = charge01;
                    _overheadPowerFill.color = charge01 < 0.5f
                        ? Color.Lerp(Palette.PowerLow, Palette.PowerMid, charge01 * 2f)
                        : Color.Lerp(Palette.PowerMid, Palette.PowerHigh, (charge01 - 0.5f) * 2f);
                }
            }
            else
            {
                _overheadPowerRoot.gameObject.SetActive(false);
            }
        }

        public void ShowCountdown(int number)
        {
            if (_countdownText == null) return;
            _countdownText.gameObject.SetActive(true);
            _countdownText.text = number > 0 ? number.ToString() : "KICK OFF!";
        }

        public void HideCountdown()
        {
            if (_countdownText != null) _countdownText.gameObject.SetActive(false);
        }

        public void ShowGoalBanner(TeamSide scoringTeam)
        {
            if (_goalBannerRoot == null || _goalBannerText == null) return;

            _goalBannerText.text = scoringTeam == TeamSide.Home ? "GOAL! BLUE SCORES!" : "GOAL! RED SCORES!";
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

        public void ShowFullTime(int homeScore, int awayScore, int homeShots, int awayShots)
        {
            if (_fullTimePanel == null) return;
            _fullTimePanel.SetActive(true);

            string result = homeScore > awayScore ? "VICTORY!"
                : homeScore < awayScore ? "DEFEAT"
                : "DRAW";

            if (_fullTimeScoreText != null)
                _fullTimeScoreText.text = $"{result}\nBLUE  {homeScore} - {awayScore}  RED";
            if (_fullTimeStatsText != null)
                _fullTimeStatsText.text = $"Shots:  {homeShots}  -  {awayShots}";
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
