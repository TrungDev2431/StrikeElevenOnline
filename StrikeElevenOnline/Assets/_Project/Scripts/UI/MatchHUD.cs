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

        [SerializeField] private MatchManager _matchManager;
        private Coroutine _goalAnimRoutine;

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

        private void Awake()
        {
            if (_matchManager == null) _matchManager = FindFirstObjectByType<MatchManager>();

            BindButton(_rematchButton, () => _matchManager?.Rematch());
            BindButton(_playVsAiButton, () => _matchManager?.StartNewMatch());
            BindButton(_openOnlineButton, ShowOnlinePanel);
            BindButton(_onlineBackButton, HideOnlinePanel);
            BindButton(_titleMuteButton, () => _matchManager?.ToggleMute());
            BindButton(_quitButton, QuitGame);
            BindButton(_resumeButton, () => _matchManager?.SetPaused(false));
            BindButton(_pauseRematchButton, () => _matchManager?.Rematch());
            BindButton(_mainMenuButton, () => _matchManager?.OpenMainMenu());
            BindButton(_pauseMuteButton, () => _matchManager?.ToggleMute());
        }

        private static void BindButton(Button btn, UnityEngine.Events.UnityAction action)
        {
            if (btn == null) return;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(action);
        }

        public void ShowTitleMenu(LocalCareerProfileData profile)
        {
            if (_titlePanel != null) _titlePanel.SetActive(true);
            if (_onlinePanel != null) _onlinePanel.SetActive(false);
            if (_careerStatsText != null && profile != null)
            {
                _careerStatsText.text = $"Career: {profile.Wins}W - {profile.Draws}D - {profile.Losses}L  |  Goals: {profile.GoalsFor}:{profile.GoalsAgainst}";
            }
        }

        public void HideTitleMenu()
        {
            if (_titlePanel != null) _titlePanel.SetActive(false);
            if (_onlinePanel != null) _onlinePanel.SetActive(false);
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
            if (_scoreText != null) _scoreText.text = $"BLUE  {homeScore} - {awayScore}  RED";
            if (_clockText != null)
            {
                int sec = Mathf.CeilToInt(Mathf.Max(0f, timeRemaining));
                _clockText.text = $"{sec / 60:00}:{sec % 60:00}";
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
            if (_powerBarRoot != null) _powerBarRoot.SetActive(charging);

            if (charging && _powerFill != null)
            {
                float p = input.ChargeNormalized;
                _powerFill.fillAmount = p;
                _powerFill.color = p < 0.5f
                    ? Color.Lerp(Palette.PowerLow, Palette.PowerMid, p * 2f)
                    : Color.Lerp(Palette.PowerMid, Palette.PowerHigh, (p - 0.5f) * 2f);
            }

            if (_finesseBadge != null)
            {
                _finesseBadge.gameObject.SetActive(input != null && input.IsFinesseModifierHeld);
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
