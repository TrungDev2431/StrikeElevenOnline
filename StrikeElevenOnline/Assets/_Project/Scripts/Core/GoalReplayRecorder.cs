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
        public int PlayerCount;
        public Vector3[] PlayerPos;
        public Quaternion[] PlayerRot;
    }

    public class GoalReplayRecorder : MonoBehaviour
    {
        public const int MaxFrames = 105; // ~3.5s @ 30Hz
        public const int MaxTrackedPlayers = 10;
        public const float SampleInterval = 1f / 30f;

        private readonly ReplayFrame[] _ring = new ReplayFrame[MaxFrames];
        [SerializeField] private List<PlayerAgent> _trackedPlayers = new List<PlayerAgent>(MaxTrackedPlayers);
        [SerializeField] private BallPhysics _ball;
        private int _writeIndex;
        private int _frameCount;
        private float _sampleTimer;
        private int _playbackStartIndex;
        private float _playbackCursor;
        private bool _isRecording;
        private bool _isReplaying;

        public bool IsReplaying => _isReplaying;
        public int FrameCount => _frameCount;

        private void Awake()
        {
            EnsureRingAllocated();
        }

        private void EnsureRingAllocated()
        {
            for (int i = 0; i < MaxFrames; i++)
            {
                if (_ring[i].PlayerPos == null || _ring[i].PlayerPos.Length < MaxTrackedPlayers)
                {
                    _ring[i].PlayerPos = new Vector3[MaxTrackedPlayers];
                    _ring[i].PlayerRot = new Quaternion[MaxTrackedPlayers];
                }
            }
        }

        public void Configure(BallPhysics ball, TeamManager homeTeam, TeamManager awayTeam)
        {
            _ball = ball;
            _trackedPlayers.Clear();
            if (homeTeam != null) _trackedPlayers.AddRange(homeTeam.Players);
            if (awayTeam != null) _trackedPlayers.AddRange(awayTeam.Players);
            EnsureRingAllocated();
        }

        public void Clear()
        {
            _writeIndex = 0;
            _frameCount = 0;
            _sampleTimer = 0f;
            _playbackStartIndex = 0;
            _playbackCursor = 0f;
            _isReplaying = false;
        }

        public void SetRecording(bool recording)
        {
            _isRecording = recording;
        }

        public void RecordFrameDirect(Vector3 ballPos, Quaternion ballRot, Vector3[] playerPos, Quaternion[] playerRot)
        {
            EnsureRingAllocated();
            ref ReplayFrame slot = ref _ring[_writeIndex];
            slot.BallPos = ballPos;
            slot.BallRot = ballRot;

            int srcLen = playerPos != null && playerRot != null ? Mathf.Min(playerPos.Length, playerRot.Length) : 0;
            int count = Mathf.Min(srcLen, slot.PlayerPos.Length);
            slot.PlayerCount = count;
            for (int i = 0; i < count; i++)
            {
                slot.PlayerPos[i] = playerPos[i];
                slot.PlayerRot[i] = playerRot[i];
            }

            _writeIndex = (_writeIndex + 1) % MaxFrames;
            if (_frameCount < MaxFrames) _frameCount++;
        }

        public ReplayFrame GetFrame(int index)
        {
            if (_frameCount <= 0) return default;
            int clamped = Mathf.Clamp(index, 0, _frameCount - 1);
            int ringIdx = (_writeIndex - _frameCount + clamped + MaxFrames) % MaxFrames;
            return _ring[ringIdx];
        }

        public void BeginReplay()
        {
            if (_frameCount < 8)
            {
                _isReplaying = false;
                return;
            }
            _isRecording = false;
            _isReplaying = true;
            _playbackStartIndex = Mathf.Max(0, _frameCount - 72); // ~2.4s gan nhat
            _playbackCursor = _playbackStartIndex;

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
                if (idx >= _frameCount)
                {
                    EndReplay();
                    return;
                }
                ApplyFrame(GetFrame(idx));
                return;
            }

            if (!_isRecording) return;
            _sampleTimer += Time.deltaTime;
            if (_sampleTimer < SampleInterval) return;
            _sampleTimer = 0f;

            EnsureRingAllocated();
            ref ReplayFrame slot = ref _ring[_writeIndex];
            slot.BallPos = _ball.transform.position;
            slot.BallRot = _ball.transform.rotation;

            int count = Mathf.Min(_trackedPlayers.Count, slot.PlayerPos.Length);
            slot.PlayerCount = count;
            for (int i = 0; i < count; i++)
            {
                PlayerAgent p = _trackedPlayers[i];
                if (p == null) continue;
                slot.PlayerPos[i] = p.transform.position;
                slot.PlayerRot[i] = p.transform.rotation;
            }

            _writeIndex = (_writeIndex + 1) % MaxFrames;
            if (_frameCount < MaxFrames) _frameCount++;
        }

        private void ApplyFrame(ReplayFrame frame)
        {
            if (_ball != null)
            {
                _ball.transform.SetPositionAndRotation(frame.BallPos, frame.BallRot);
            }

            int count = Mathf.Min(_trackedPlayers.Count, frame.PlayerCount);
            if (frame.PlayerPos == null || frame.PlayerRot == null) return;
            count = Mathf.Min(count, Mathf.Min(frame.PlayerPos.Length, frame.PlayerRot.Length));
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
