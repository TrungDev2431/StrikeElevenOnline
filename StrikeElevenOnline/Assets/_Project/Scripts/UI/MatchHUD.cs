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

        [Header("Full Time Modal")]
        [SerializeField] private GameObject _fullTimePanel;
        [SerializeField] private TextMeshProUGUI _fullTimeScoreText;
        [SerializeField] private TextMeshProUGUI _fullTimeStatsText;
        [SerializeField] private Button _rematchButton;

        [SerializeField] private MatchManager _matchManager;
        private Coroutine _goalAnimRoutine;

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
            _fullTimePanel = fullTimePanel;
            _fullTimeScoreText = fullTimeScoreText;
            _fullTimeStatsText = fullTimeStatsText;
            _rematchButton = rematchButton;
        }

        private void Awake()
        {
            if (_matchManager == null) _matchManager = FindFirstObjectByType<MatchManager>();
            if (_rematchButton != null)
            {
                _rematchButton.onClick.RemoveAllListeners();
                _rematchButton.onClick.AddListener(OnRematchClicked);
            }
        }

        public void UpdateScoreAndClock(int homeScore, int awayScore, float timeRemaining)
        {
            if (_scoreText != null) _scoreText.text = $"BLUE  {homeScore} - {awayScore}  RED";

            if (_clockText != null)
            {
                int sec = Mathf.CeilToInt(Mathf.Max(0f, timeRemaining));
                int m = sec / 60;
                int s = sec % 60;
                _clockText.text = $"{m:00}:{s:00}";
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

        private void OnRematchClicked()
        {
            _matchManager?.Rematch();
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
