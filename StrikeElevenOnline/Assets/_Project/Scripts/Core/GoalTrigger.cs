using StrikeEleven.Ball;
using UnityEngine;

namespace StrikeEleven.Core
{
    [RequireComponent(typeof(BoxCollider))]
    public class GoalTrigger : MonoBehaviour
    {
        [Tooltip("Doi dang bao ve khung thanh nay. Bong vao day => doi doi phuong ghi ban.")]
        [SerializeField] private TeamSide _defendingTeam;
        [SerializeField] private MatchManager _matchManager;

        private void Reset()
        {
            BoxCollider box = GetComponent<BoxCollider>();
            box.isTrigger = true;
        }

        public void Configure(TeamSide defendingTeam, MatchManager matchManager)
        {
            _defendingTeam = defendingTeam;
            _matchManager = matchManager;
            GetComponent<BoxCollider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_matchManager == null) return;
            BallPhysics ball = other.GetComponent<BallPhysics>();
            if (ball == null) return;

            TeamSide scoringTeam = _defendingTeam == TeamSide.Home ? TeamSide.Away : TeamSide.Home;
            _matchManager.ReportGoalScored(scoringTeam);
        }
    }
}
