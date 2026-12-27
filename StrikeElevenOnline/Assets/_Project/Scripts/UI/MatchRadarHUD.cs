using StrikeEleven.Ball;
using StrikeEleven.Config;
using StrikeEleven.Core;
using StrikeEleven.Player;
using UnityEngine;
using UnityEngine.UI;

namespace StrikeEleven.UI
{
    public class MatchRadarHUD : MonoBehaviour
    {
        [SerializeField] private RectTransform _pitchRect;
        [SerializeField] private BallPhysics _ball;
        [SerializeField] private TeamManager _homeTeam;
        [SerializeField] private TeamManager _awayTeam;
        [SerializeField] private PitchConfigSO _pitch;
        [SerializeField] private RectTransform _ballDot;
        [SerializeField] private RectTransform[] _homeDots;
        [SerializeField] private RectTransform[] _awayDots;
        [SerializeField] private RectTransform _activeHighlightDot;
        [SerializeField] private RectTransform _activeHighlightDotP2;
        [SerializeField] private MatchManager _matchManager;

        private int _clientActiveAwayIdx = -1;

        private void Awake()
        {
            if (_matchManager == null) _matchManager = FindFirstObjectByType<MatchManager>();
        }

        public void ConfigurePhase13(RectTransform activeHighlightDotP2)
        {
            _activeHighlightDotP2 = activeHighlightDotP2;
        }

        public void SetClientActiveAwayIndex(int idx)
        {
            _clientActiveAwayIdx = idx;
        }

        public void Configure(
            RectTransform pitchRect,
            BallPhysics ball,
            TeamManager homeTeam,
            TeamManager awayTeam,
            PitchConfigSO pitch,
            RectTransform ballDot,
            RectTransform[] homeDots,
            RectTransform[] awayDots,
            RectTransform activeHighlightDot)
        {
            _pitchRect = pitchRect;
            _ball = ball;
            _homeTeam = homeTeam;
            _awayTeam = awayTeam;
            _pitch = pitch;
            _ballDot = ballDot;
            _homeDots = homeDots;
            _awayDots = awayDots;
            _activeHighlightDot = activeHighlightDot;
        }

        private void LateUpdate()
        {
            if (_pitchRect == null || _pitch == null) return;

            Vector2 size = _pitchRect.rect.size;
            if (_ballDot != null && _ball != null)
            {
                _ballDot.anchoredPosition = WorldToRadar(_ball.Position, size);
            }

            bool clientProxy = _matchManager != null && _matchManager.IsClientProxyMode;
            bool localTwoPlayer = _matchManager != null && _matchManager.IsLocalTwoPlayerMode;
            if (localTwoPlayer)
            {
                UpdateTeamDots(_homeTeam, _homeDots, size, highlightActive: true, highlightOverrideIdx: -1, highlightDot: _activeHighlightDot);
                UpdateTeamDots(_awayTeam, _awayDots, size, highlightActive: true, highlightOverrideIdx: -1, highlightDot: _activeHighlightDotP2);
            }
            else
            {
                if (_activeHighlightDotP2 != null) _activeHighlightDotP2.gameObject.SetActive(false);
                UpdateTeamDots(_homeTeam, _homeDots, size, highlightActive: !clientProxy, highlightOverrideIdx: -1, highlightDot: _activeHighlightDot);
                UpdateTeamDots(_awayTeam, _awayDots, size, highlightActive: clientProxy, highlightOverrideIdx: _clientActiveAwayIdx, highlightDot: _activeHighlightDot);
            }
        }

        private void UpdateTeamDots(TeamManager team, RectTransform[] dots, Vector2 size, bool highlightActive, int highlightOverrideIdx, RectTransform highlightDot)
        {
            if (team == null || dots == null) return;
            var players = team.Players;
            for (int i = 0; i < dots.Length; i++)
            {
                if (dots[i] == null) continue;
                bool active = i < players.Count && players[i] != null;
                dots[i].gameObject.SetActive(active);
                if (!active) continue;

                PlayerAgent p = players[i];
                Vector2 pos = WorldToRadar(p.transform.position, size);
                dots[i].anchoredPosition = pos;

                bool isHighlighted = highlightOverrideIdx >= 0 ? (i == highlightOverrideIdx) : (p == team.ActivePlayer);
                if (highlightActive && highlightDot != null && isHighlighted)
                {
                    highlightDot.gameObject.SetActive(true);
                    highlightDot.anchoredPosition = pos;
                }
            }
        }

        private Vector2 WorldToRadar(Vector3 worldPos, Vector2 size)
        {
            float nx = Mathf.Clamp(worldPos.x / Mathf.Max(1f, _pitch.HalfLength), -1f, 1f);
            float nz = Mathf.Clamp(worldPos.z / Mathf.Max(1f, _pitch.HalfWidth), -1f, 1f);
            return new Vector2(nx * size.x * 0.47f, nz * size.y * 0.45f);
        }
    }
}
