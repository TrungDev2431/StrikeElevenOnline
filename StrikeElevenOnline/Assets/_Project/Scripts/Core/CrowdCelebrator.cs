using System.Collections.Generic;
using UnityEngine;

namespace StrikeEleven.Core
{
    public class CrowdCelebrator : MonoBehaviour
    {
        [SerializeField] private List<Transform> _spectators = new List<Transform>();
        private float[] _baseY;
        private bool _celebrating;

        public void RegisterSpectators(List<Transform> spectators)
        {
            _spectators = new List<Transform>(spectators);
            CaptureBaseHeights();
        }

        public void SetCelebrating(bool celebrating)
        {
            _celebrating = celebrating;
        }

        private void Awake()
        {
            CaptureBaseHeights();
        }

        private void CaptureBaseHeights()
        {
            if (_spectators == null) return;
            _baseY = new float[_spectators.Count];
            for (int i = 0; i < _spectators.Count; i++)
            {
                if (_spectators[i] != null) _baseY[i] = _spectators[i].localPosition.y;
            }
        }

        private void Update()
        {
            if (_spectators == null || _baseY == null || _baseY.Length != _spectators.Count) return;

            float t = Time.time;
            float amp = _celebrating ? 0.42f : 0.06f;
            float speed = _celebrating ? 9.5f : 2.1f;

            for (int i = 0; i < _spectators.Count; i++)
            {
                Transform s = _spectators[i];
                if (s == null) continue;
                Vector3 lp = s.localPosition;
                lp.y = _baseY[i] + Mathf.Abs(Mathf.Sin(t * speed + i * 0.73f)) * amp;
                s.localPosition = lp;
            }
        }
    }
}
