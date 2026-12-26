using System.Collections.Generic;
using StrikeEleven.Ball;
using StrikeEleven.Player;
using UnityEngine;

namespace StrikeEleven.Core
{
    public struct ReplayFrame
    {
        public Vector3 BallPos;
        public Quaternion BallRot;
        public Vector3[] PlayerPos;
        public Quaternion[] PlayerRot;
    }

    public class GoalReplayRecorder : MonoBehaviour
    {
        public const int MaxFrames = 105; // ~3.5s @ 30Hz
        public const float SampleInterval = 1f / 30f;

        private readonly List<ReplayFrame> _ring = new List<ReplayFrame>(MaxFrames);
        [SerializeField] private List<PlayerAgent> _trackedPlayers = new List<PlayerAgent>(10);
        [SerializeField] private BallPhysics _ball;
        private float _sampleTimer;
        private int _playbackIndex;
        private float _playbackCursor;
        private bool _isRecording;
        private bool _isReplaying;

        public bool IsReplaying => _isReplaying;
        public int FrameCount => _ring.Count;

        public void Configure(BallPhysics ball, TeamManager homeTeam, TeamManager awayTeam)
        {
            _ball = ball;
            _trackedPlayers.Clear();
            if (homeTeam != null) _trackedPlayers.AddRange(homeTeam.Players);
            if (awayTeam != null) _trackedPlayers.AddRange(awayTeam.Players);
        }

        public void Clear()
        {
            _ring.Clear();
            _sampleTimer = 0f;
            _playbackIndex = 0;
            _playbackCursor = 0f;
            _isReplaying = false;
        }

        public void SetRecording(bool recording)
        {
            _isRecording = recording;
        }

        public void RecordFrameDirect(Vector3 ballPos, Quaternion ballRot, Vector3[] playerPos, Quaternion[] playerRot)
        {
            if (_ring.Count >= MaxFrames)
            {
                _ring.RemoveAt(0);
            }

            _ring.Add(new ReplayFrame
            {
                BallPos = ballPos,
                BallRot = ballRot,
                PlayerPos = playerPos,
                PlayerRot = playerRot
            });
        }

        public ReplayFrame GetFrame(int index)
        {
            return _ring[Mathf.Clamp(index, 0, _ring.Count - 1)];
        }

        public void BeginReplay()
        {
            if (_ring.Count < 8)
            {
                _isReplaying = false;
                return;
            }
            _isRecording = false;
            _isReplaying = true;
            _playbackIndex = Mathf.Max(0, _ring.Count - 72); // ~2.4s gan nhat
            _playbackCursor = _playbackIndex;

            if (_ball != null && _ball.Body != null) _ball.Body.isKinematic = true;
        }

        public void EndReplay()
        {
            _isReplaying = false;
            if (_ball != null && _ball.Body != null) _ball.Body.isKinematic = false;
        }

        private void Update()
        {
            if (_ball == null) return;

            if (_isReplaying)
            {
                _playbackCursor += Time.unscaledDeltaTime * 30f * 0.55f;
                int idx = Mathf.FloorToInt(_playbackCursor);
                if (idx >= _ring.Count)
                {
                    EndReplay();
                    return;
                }
                ApplyFrame(_ring[idx]);
                return;
            }

            if (!_isRecording) return;
            _sampleTimer += Time.deltaTime;
            if (_sampleTimer < SampleInterval) return;
            _sampleTimer = 0f;

            int count = _trackedPlayers.Count;
            var pPos = new Vector3[count];
            var pRot = new Quaternion[count];
            for (int i = 0; i < count; i++)
            {
                if (_trackedPlayers[i] == null) continue;
                pPos[i] = _trackedPlayers[i].transform.position;
                pRot[i] = _trackedPlayers[i].transform.rotation;
            }
            RecordFrameDirect(_ball.transform.position, _ball.transform.rotation, pPos, pRot);
        }

        private void ApplyFrame(ReplayFrame frame)
        {
            if (_ball != null)
            {
                _ball.transform.SetPositionAndRotation(frame.BallPos, frame.BallRot);
            }

            int count = Mathf.Min(_trackedPlayers.Count, frame.PlayerPos.Length);
            for (int i = 0; i < count; i++)
            {
                if (_trackedPlayers[i] != null)
                {
                    _trackedPlayers[i].transform.SetPositionAndRotation(frame.PlayerPos[i], frame.PlayerRot[i]);
                }
            }
        }
    }
}
