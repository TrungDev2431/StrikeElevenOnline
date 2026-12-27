using StrikeEleven.Ball;
using StrikeEleven.Player;
using Unity.Cinemachine;
using UnityEngine;

namespace StrikeEleven.Core
{
    public class TrophyCeremonyController : MonoBehaviour
    {
        [SerializeField] private GameObject _podiumRoot;
        [SerializeField] private Transform _trophyTransform;
        [SerializeField] private CinemachineCamera _ceremonyCamera;
        [SerializeField] private ParticleSystem[] _fireworks;

        private bool _active;
        private float _elapsed;
        private bool _fireworksFired;
        private TeamManager _winnerTeam;
        private TeamManager _loserTeam;
        private PlayerAgent _captain;

        public bool IsActive => _active;
        public GameObject PodiumRoot => _podiumRoot;
        public Transform TrophyTransform => _trophyTransform;
        public CinemachineCamera CeremonyCamera => _ceremonyCamera;

        public void Configure(
            GameObject podiumRoot,
            Transform trophyTransform,
            CinemachineCamera ceremonyCamera,
            ParticleSystem[] fireworks)
        {
            _podiumRoot = podiumRoot;
            _trophyTransform = trophyTransform;
            _ceremonyCamera = ceremonyCamera;
            _fireworks = fireworks;
            if (_podiumRoot != null) _podiumRoot.SetActive(false);
            if (_trophyTransform != null) _trophyTransform.gameObject.SetActive(false);
            if (_ceremonyCamera != null) _ceremonyCamera.Priority = 0;
        }

        public void BeginCeremony(TeamSide winner, TeamManager winnerTeam, TeamManager loserTeam, BallPhysics ball)
        {
            _winnerTeam = winnerTeam;
            _loserTeam = loserTeam;
            _active = true;
            _elapsed = 0f;
            _fireworksFired = false;

            if (_podiumRoot != null)
            {
                _podiumRoot.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                _podiumRoot.SetActive(true);
            }
            if (ball != null)
            {
                ball.ResetTo(new Vector3(0f, 0.25f, 3.8f));
            }

            // Place 5 champions on the raised dais facing the ceremony camera (-Z)
            _captain = null;
            if (winnerTeam != null)
            {
                var players = winnerTeam.Players;
                Vector3[] slots =
                {
                    new Vector3(0f, 0.52f, 0.0f),     // Captain center
                    new Vector3(-1.25f, 0.52f, 0.05f),
                    new Vector3(1.25f, 0.52f, 0.05f),
                    new Vector3(-2.25f, 0.52f, 0.35f),
                    new Vector3(2.25f, 0.52f, 0.35f)
                };

                _captain = winnerTeam.FindByRole(PlayerRole.Forward) ?? (players.Count > 0 ? players[0] : null);
                int slotIdx = 1;
                for (int i = 0; i < players.Count; i++)
                {
                    PlayerAgent p = players[i];
                    if (p == null) continue;
                    bool isCap = p == _captain;
                    Vector3 pos = isCap ? slots[0] : slots[Mathf.Min(slotIdx++, slots.Length - 1)];
                    p.Motor.SetKinematicProxy(true);
                    p.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, 180f, 0f));
                    p.SetActiveRingVisible(false);
                    p.SetTrophyCeremonyPose(true, isChampion: true, isCaptain: isCap);
                }
            }

            // Place losing team in two visible flanking applause lines front-left and front-right of the podium
            if (loserTeam != null)
            {
                var players = loserTeam.Players;
                for (int i = 0; i < players.Count; i++)
                {
                    PlayerAgent p = players[i];
                    if (p == null) continue;
                    Vector3 pos;
                    if (i < 3)
                    {
                        pos = new Vector3(-3.8f - i * 0.95f, 0f, -0.8f + i * 0.55f);
                    }
                    else
                    {
                        int r = i - 3;
                        pos = new Vector3(3.8f + r * 0.95f, 0f, -0.6f + r * 0.55f);
                    }
                    Vector3 toCenter = new Vector3(0f, 0f, 0.1f) - pos;
                    toCenter.y = 0f;
                    Quaternion facePodium = toCenter.sqrMagnitude > 0.001f
                        ? Quaternion.LookRotation(toCenter.normalized, Vector3.up)
                        : Quaternion.Euler(0f, 180f, 0f);
                    p.Motor.SetKinematicProxy(true);
                    p.transform.SetPositionAndRotation(pos, facePodium);
                    p.SetActiveRingVisible(false);
                    p.SetTrophyCeremonyPose(true, isChampion: false, isCaptain: false);
                }
            }

            if (_trophyTransform != null)
            {
                _trophyTransform.gameObject.SetActive(true);
                _trophyTransform.position = new Vector3(0f, 1.45f, -0.35f);
                _trophyTransform.rotation = Quaternion.identity;
            }

            if (_ceremonyCamera != null)
            {
                _ceremonyCamera.Priority = 30;
                UpdateCameraOrbit(0f);
            }
        }

        public void EndCeremony()
        {
            if (!_active && _podiumRoot != null && !_podiumRoot.activeSelf) return;
            _active = false;
            _elapsed = 0f;
            _fireworksFired = false;

            if (_podiumRoot != null) _podiumRoot.SetActive(false);
            if (_trophyTransform != null) _trophyTransform.gameObject.SetActive(false);
            if (_ceremonyCamera != null) _ceremonyCamera.Priority = 0;

            if (_fireworks != null)
            {
                for (int i = 0; i < _fireworks.Length; i++)
                {
                    if (_fireworks[i] != null) _fireworks[i].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                }
            }

            ResetTeamPoses(_winnerTeam);
            ResetTeamPoses(_loserTeam);
            _captain = null;
        }

        private void Update()
        {
            if (!_active) return;
            _elapsed += Time.unscaledDeltaTime;

            // Animate golden trophy smoothly from chest height into Captain's overhead raised hands!
            if (_trophyTransform != null)
            {
                float liftT = Mathf.Clamp01((_elapsed - 0.55f) / 1.45f);
                float ease = 1f - Mathf.Pow(1f - liftT, 3f);
                float bob = liftT >= 1f ? Mathf.Sin((_elapsed - 2.0f) * 3.8f) * 0.09f : 0f;
                Vector3 basePos = _captain != null ? _captain.transform.position : new Vector3(0f, 0.52f, 0.1f);
                _trophyTransform.position = basePos + new Vector3(0f, Mathf.Lerp(1.05f, 2.08f, ease) + bob, -0.18f);
                _trophyTransform.rotation = Quaternion.Euler(0f, _elapsed * 32f, 0f);
            }

            if (!_fireworksFired && _elapsed >= 1.6f)
            {
                _fireworksFired = true;
                FireAllPyro();
            }
            else if (_fireworksFired && _elapsed >= 4.0f && _elapsed < 4.05f)
            {
                FireAllPyro();
            }

            UpdateCameraOrbit(_elapsed);
        }

        private void FireAllPyro()
        {
            if (_fireworks == null) return;
            for (int i = 0; i < _fireworks.Length; i++)
            {
                if (_fireworks[i] != null) _fireworks[i].Play();
            }
        }

        private void UpdateCameraOrbit(float elapsed)
        {
            if (_ceremonyCamera == null) return;
            float angleDeg = Mathf.Lerp(-38f, 38f, Mathf.Clamp01(elapsed / 6.5f)) + Mathf.Sin(elapsed * 0.9f) * 14f;
            float rad = angleDeg * Mathf.Deg2Rad;
            float dist = Mathf.Lerp(9.2f, 7.2f, Mathf.Clamp01(elapsed / 3.5f));
            float height = Mathf.Lerp(2.3f, 2.9f, Mathf.Clamp01(elapsed / 4.5f));
            Vector3 target = new Vector3(0f, 1.55f, -0.1f);
            Vector3 pos = target + new Vector3(Mathf.Sin(rad) * dist, height - 1.0f, -Mathf.Cos(rad) * dist);
            _ceremonyCamera.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(target - pos, Vector3.up));
        }

        private static void ResetTeamPoses(TeamManager team)
        {
            if (team == null) return;
            var players = team.Players;
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i] == null) continue;
                players[i].SetTrophyCeremonyPose(false, false, false);
                players[i].Motor.SetKinematicProxy(false);
            }
        }
    }
}
