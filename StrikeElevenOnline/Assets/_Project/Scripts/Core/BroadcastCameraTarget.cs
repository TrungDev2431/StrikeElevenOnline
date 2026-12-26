using StrikeEleven.Config;
using UnityEngine;

namespace StrikeEleven.Core
{
    public class BroadcastCameraTarget : MonoBehaviour
    {
        [SerializeField] private Transform _primaryTarget;
        [SerializeField] private Transform _secondaryTarget;
        [SerializeField] private TeamManager _trackedTeam;
        [SerializeField] private PitchConfigSO _pitch;
        [SerializeField, Range(0f, 1f)] private float _primaryWeight = 0.78f;
        [SerializeField] private float _smoothSpeed = 8f;

        public Transform PrimaryTarget => _primaryTarget;
        public Transform SecondaryTarget => _trackedTeam != null && _trackedTeam.ActivePlayer != null
            ? _trackedTeam.ActivePlayer.transform
            : _secondaryTarget;

        public void Configure(Transform primaryTarget, Transform secondaryTarget, PitchConfigSO pitch)
        {
            _primaryTarget = primaryTarget;
            _secondaryTarget = secondaryTarget;
            _pitch = pitch;
        }

        public void ConfigureWithTeam(Transform primaryTarget, TeamManager trackedTeam, PitchConfigSO pitch)
        {
            _primaryTarget = primaryTarget;
            _trackedTeam = trackedTeam;
            _secondaryTarget = null;
            _pitch = pitch;
        }

        public void SetSecondaryTarget(Transform secondaryTarget)
        {
            _secondaryTarget = secondaryTarget;
        }

        public void SetTrackedTeam(TeamManager team)
        {
            _trackedTeam = team;
        }

        private void LateUpdate()
        {
            if (_primaryTarget == null || _pitch == null) return;

            Vector3 focus = _primaryTarget.position;
            Transform sec = SecondaryTarget;
            if (sec != null)
            {
                focus = Vector3.Lerp(sec.position, _primaryTarget.position, _primaryWeight);
            }

            focus.x = Mathf.Clamp(focus.x, -_pitch.HalfLength + 4f, _pitch.HalfLength - 4f);
            focus.z = Mathf.Clamp(focus.z, -_pitch.HalfWidth + 4.5f, _pitch.HalfWidth - 4.5f);
            focus.y = 0.5f;

            transform.position = Vector3.Lerp(transform.position, focus, Time.deltaTime * _smoothSpeed);
        }
    }
}
