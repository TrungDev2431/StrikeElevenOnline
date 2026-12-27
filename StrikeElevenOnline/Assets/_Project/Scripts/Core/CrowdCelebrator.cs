using System.Collections.Generic;
using UnityEngine;

namespace StrikeEleven.Core
{
    public enum CrowdMode
    {
        Ambient = 0,
        GoalWave = 1,
        Championship = 2
    }

    public class CrowdCelebrator : MonoBehaviour
    {
        private const int MaxBatchSize = 1023;

        [Header("Legacy Transform Fallback")]
        [SerializeField] private List<Transform> _spectators = new List<Transform>();

        [Header("Section-Pivoted 3D Humanoid Crowd (11 - Zero Stripping Risk)")]
        [SerializeField] private Transform[] _sectionPivots;
        [SerializeField] private float[] _sectionAzimuths;
        [SerializeField] private float[] _sectionBaseY;
        [SerializeField] private int _totalSpectatorCount;

        [Header("GPU-Instanced 3D Humanoid Crowd (10D)")]
        [SerializeField] private Mesh[] _variantMeshes; // 0=Sit, 1=Cheer, 2=Scarf
        [SerializeField] private Material[] _homeSubMats;    // [0]=Jersey, [1]=Skin, [2]=Accent
        [SerializeField] private Material[] _awaySubMats;
        [SerializeField] private Material[] _neutralSubMats;

        [SerializeField] private Vector3[] _basePositions;
        [SerializeField] private float[] _baseYaws;
        [SerializeField] private byte[] _variantIndices;
        [SerializeField] private byte[] _teamBuckets; // 0=Home, 1=Away, 2=Neutral
        [SerializeField] private float[] _azimuths;
        [SerializeField] private float[] _phaseOffsets;

        private float[] _baseY;
        private CrowdMode _mode = CrowdMode.Ambient;

        // Pre-allocated zero-GC batch buffers: [variant (0..2) * 3 + team (0..2)]
        private Matrix4x4[][] _batches;
        private int[][] _batchSourceIndices;
        private int[] _batchCounts;
        private bool _batchesReady;

        public CrowdMode Mode => _mode;
        public int SpectatorCount => _totalSpectatorCount > 0
            ? _totalSpectatorCount
            : ((_basePositions != null && _basePositions.Length > 0)
                ? _basePositions.Length
                : (_spectators != null ? _spectators.Count : 0));

        public void ConfigureSectionCrowd(Transform[] sectionPivots, float[] sectionAzimuths, int totalSpectatorCount)
        {
            _sectionPivots = sectionPivots;
            _sectionAzimuths = sectionAzimuths;
            _totalSpectatorCount = totalSpectatorCount;
            CaptureSectionBaseHeights();
        }

        private void CaptureSectionBaseHeights()
        {
            if (_sectionPivots == null) return;
            _sectionBaseY = new float[_sectionPivots.Length];
            for (int i = 0; i < _sectionPivots.Length; i++)
            {
                _sectionBaseY[i] = _sectionPivots[i] != null ? _sectionPivots[i].localPosition.y : 0f;
            }
        }

        public void RegisterSpectators(List<Transform> spectators)
        {
            _spectators = new List<Transform>(spectators);
            CaptureBaseHeights();
        }

        public void ConfigureInstancedCrowd(
            Mesh[] variantMeshes,
            Material[] homeSubMats,
            Material[] awaySubMats,
            Material[] neutralSubMats,
            Vector3[] positions,
            float[] yaws,
            byte[] variantIndices,
            byte[] teamBuckets,
            float[] azimuths,
            float[] phaseOffsets)
        {
            _variantMeshes = variantMeshes;
            _homeSubMats = homeSubMats;
            _awaySubMats = awaySubMats;
            _neutralSubMats = neutralSubMats;
            _basePositions = positions;
            _baseYaws = yaws;
            _variantIndices = variantIndices;
            _teamBuckets = teamBuckets;
            _azimuths = azimuths;
            _phaseOffsets = phaseOffsets;
            _batchesReady = false;
            EnsureBatches();
        }

        public void SetCelebrating(bool celebrating)
        {
            _mode = celebrating ? CrowdMode.GoalWave : CrowdMode.Ambient;
        }

        public void SetMode(CrowdMode mode)
        {
            _mode = mode;
        }

        private void Awake()
        {
            CaptureSectionBaseHeights();
            CaptureBaseHeights();
            EnsureBatches();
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

        private void EnsureBatches()
        {
            if (_batchesReady) return;
            if (_basePositions == null || _basePositions.Length == 0 || _variantMeshes == null || _variantMeshes.Length == 0)
            {
                return;
            }

            const int bucketCount = 9; // 3 variants x 3 teams
            _batchCounts = new int[bucketCount];
            for (int i = 0; i < _basePositions.Length; i++)
            {
                int v = Mathf.Clamp(_variantIndices[i], 0, 2);
                int t = Mathf.Clamp(_teamBuckets[i], 0, 2);
                _batchCounts[v * 3 + t]++;
            }

            _batches = new Matrix4x4[bucketCount][];
            _batchSourceIndices = new int[bucketCount][];
            int[] cursors = new int[bucketCount];
            for (int b = 0; b < bucketCount; b++)
            {
                int c = _batchCounts[b];
                _batches[b] = c > 0 ? new Matrix4x4[c] : null;
                _batchSourceIndices[b] = c > 0 ? new int[c] : null;
            }

            for (int i = 0; i < _basePositions.Length; i++)
            {
                int v = Mathf.Clamp(_variantIndices[i], 0, 2);
                int t = Mathf.Clamp(_teamBuckets[i], 0, 2);
                int b = v * 3 + t;
                int idx = cursors[b]++;
                _batchSourceIndices[b][idx] = i;
            }

            _batchesReady = true;
        }

        private void Update()
        {
            if (_sectionPivots != null && _sectionPivots.Length > 0)
            {
                UpdateSectionCrowd(Time.time);
                return;
            }

            if (_batchesReady && _basePositions != null && _basePositions.Length > 0)
            {
                UpdateAndDrawInstancedCrowd(Time.time);
                return;
            }

            UpdateLegacyTransformCrowd(Time.time);
        }

        private void UpdateSectionCrowd(float t)
        {
            if (_sectionBaseY == null || _sectionBaseY.Length != _sectionPivots.Length)
            {
                CaptureSectionBaseHeights();
            }

            float amp = _mode switch
            {
                CrowdMode.Championship => 0.38f,
                CrowdMode.GoalWave => 0.28f,
                _ => 0.06f
            };
            float speed = _mode switch
            {
                CrowdMode.Championship => 9.8f,
                CrowdMode.GoalWave => 8.4f,
                _ => 2.2f
            };
            bool useWave = _mode == CrowdMode.GoalWave || _mode == CrowdMode.Championship;
            float waveAngle = useWave ? (t * 2.8f) % (Mathf.PI * 2f) : 0f;
            float waveHeight = _mode == CrowdMode.Championship ? 0.56f : 0.46f;

            for (int i = 0; i < _sectionPivots.Length; i++)
            {
                Transform pivot = _sectionPivots[i];
                if (pivot == null) continue;
                float phase = i * 0.61f;
                float bob = Mathf.Abs(Mathf.Sin(t * speed + phase)) * amp;
                if (useWave && _sectionAzimuths != null && i < _sectionAzimuths.Length)
                {
                    float dAngle = Mathf.DeltaAngle(_sectionAzimuths[i] * Mathf.Rad2Deg, waveAngle * Mathf.Rad2Deg) * Mathf.Deg2Rad;
                    bob += Mathf.Exp(-(dAngle * dAngle) * 2.6f) * waveHeight;
                }
                Vector3 lp = pivot.localPosition;
                lp.y = _sectionBaseY[i] + bob;
                pivot.localPosition = lp;
                pivot.localRotation = Quaternion.Euler(0f, Mathf.Sin(t * 1.9f + phase) * 2.2f, 0f);
            }
        }

        private void UpdateAndDrawInstancedCrowd(float t)
        {
            float baseAmp = _mode switch
            {
                CrowdMode.Championship => 0.42f,
                CrowdMode.GoalWave => 0.34f,
                _ => 0.055f
            };
            float baseSpeed = _mode switch
            {
                CrowdMode.Championship => 9.8f,
                CrowdMode.GoalWave => 8.2f,
                _ => 2.1f
            };
            bool useWave = _mode == CrowdMode.GoalWave || _mode == CrowdMode.Championship;
            float waveAngle = useWave ? (t * 2.8f) % (Mathf.PI * 2f) : 0f;

            for (int b = 0; b < 9; b++)
            {
                int count = _batchCounts[b];
                if (count == 0) continue;

                int variant = b / 3;
                int team = b % 3;
                Mesh mesh = variant < _variantMeshes.Length ? _variantMeshes[variant] : null;
                Material[] subMats = team == 0 ? _homeSubMats : (team == 1 ? _awaySubMats : _neutralSubMats);
                if (mesh == null || subMats == null || subMats.Length == 0) continue;

                Matrix4x4[] mats = _batches[b];
                int[] src = _batchSourceIndices[b];
                for (int k = 0; k < count; k++)
                {
                    int i = src[k];
                    Vector3 pos = _basePositions[i];
                    float phase = _phaseOffsets[i];
                    float bob = Mathf.Abs(Mathf.Sin(t * baseSpeed + phase)) * baseAmp;
                    if (useWave)
                    {
                        float dAngle = Mathf.DeltaAngle(_azimuths[i] * Mathf.Rad2Deg, waveAngle * Mathf.Rad2Deg) * Mathf.Deg2Rad;
                        float waveBoost = Mathf.Exp(-(dAngle * dAngle) * 3.2f) * (_mode == CrowdMode.Championship ? 0.55f : 0.42f);
                        bob += waveBoost;
                    }
                    pos.y += bob;
                    Quaternion rot = Quaternion.Euler(0f, _baseYaws[i] + Mathf.Sin(t * 2.2f + phase) * 3.5f, 0f);
                    mats[k] = Matrix4x4.TRS(pos, rot, Vector3.one);
                }

                int subCount = Mathf.Min(mesh.subMeshCount, subMats.Length);
                for (int s = 0; s < subCount; s++)
                {
                    Material m = subMats[s];
                    if (m == null) continue;
                    int offset = 0;
                    while (offset < count)
                    {
                        int chunk = Mathf.Min(MaxBatchSize, count - offset);
                        if (offset == 0 && chunk == count)
                        {
                            Graphics.DrawMeshInstanced(mesh, s, m, mats, count, null, UnityEngine.Rendering.ShadowCastingMode.Off, false);
                        }
                        else
                        {
                            // Only reached if a single bucket exceeds 1023 instances
                            var slice = new Matrix4x4[chunk];
                            System.Array.Copy(mats, offset, slice, 0, chunk);
                            Graphics.DrawMeshInstanced(mesh, s, m, slice, chunk, null, UnityEngine.Rendering.ShadowCastingMode.Off, false);
                        }
                        offset += chunk;
                    }
                }
            }
        }

        private void UpdateLegacyTransformCrowd(float t)
        {
            if (_spectators == null || _baseY == null || _baseY.Length != _spectators.Count) return;

            float amp = _mode != CrowdMode.Ambient ? 0.42f : 0.06f;
            float speed = _mode != CrowdMode.Ambient ? 9.5f : 2.1f;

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
