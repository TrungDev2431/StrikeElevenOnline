using StrikeEleven.Ball;
using StrikeEleven.Config;
using StrikeEleven.Core;
using UnityEngine;

namespace StrikeEleven.Player
{
    [RequireComponent(typeof(PlayerMotor), typeof(BallActions))]
    public class PlayerAgent : MonoBehaviour
    {
        [SerializeField] private TeamSide _teamSide;
        [SerializeField] private PlayerRole _role;
        [SerializeField] private GameObject _activeRing;
        [SerializeField] private GameObject _runBadge;
        [SerializeField] private Transform _visualRoot;

        private PlayerMotor _motor;
        private BallActions _actions;
        private BallPhysics _ball;
        private PitchConfigSO _pitch;
        private PlayerStatsSO _stats;
        private IPlayerBrain _activeBrain;
        private IPlayerBrain _defaultAiBrain;

        public TeamSide TeamSide => _teamSide;
        public PlayerRole Role => _role;
        public ITeamContext Team { get; private set; }
        public ITeamContext OpponentTeam { get; private set; }
        public PlayerMotor Motor => _motor != null ? _motor : (_motor = GetComponent<PlayerMotor>());
        public BallActions Actions => _actions != null ? _actions : (_actions = GetComponent<BallActions>());
        public BallPhysics Ball => _ball;
        public PitchConfigSO Pitch => _pitch;
        public PlayerStatsSO Stats => _stats;
        public IPlayerBrain ActiveBrain => _activeBrain;
        public Vector3 FormationAnchor { get; private set; }
        public bool IsHoldingBallInHands { get; private set; }
        public bool IsHumanControlled => _activeBrain != null && _activeBrain.IsHumanControlled;
        public bool HasBall => _ball != null && _ball.CurrentOwner == this;
        public DefensiveAssignment DefensiveRole { get; set; }

        private float _runBadgeTimer;

        private void Awake()
        {
            CacheComponents();
            if (_activeRing != null) _activeRing.SetActive(false);
            if (_runBadge != null) _runBadge.SetActive(false);
        }

        private void CacheComponents()
        {
            if (_motor == null) _motor = GetComponent<PlayerMotor>();
            if (_actions == null) _actions = GetComponent<BallActions>();
        }

        public void Initialize(
            TeamSide side,
            PlayerRole role,
            ITeamContext team,
            ITeamContext opponentTeam,
            BallPhysics ball,
            PitchConfigSO pitch,
            BallPhysicsConfigSO ballConfig,
            PlayerStatsSO stats,
            GameObject activeRing,
            GameObject runBadge,
            Transform visualRoot,
            IPlayerBrain defaultAiBrain)
        {
            CacheComponents();
            _teamSide = side;
            _role = role;
            Team = team;
            OpponentTeam = opponentTeam;
            _ball = ball;
            _pitch = pitch;
            _stats = stats;
            _activeRing = activeRing;
            _runBadge = runBadge;
            _visualRoot = visualRoot;
            _defaultAiBrain = defaultAiBrain;

            if (_pitch != null)
            {
                FormationAnchor = _pitch.GetKickoffPosition(side, role);
            }

            if (_motor != null) _motor.Configure(stats, visualRoot);
            if (_actions != null) _actions.Initialize(this, ball, pitch, ballConfig, stats);

            if (_defaultAiBrain != null)
            {
                _defaultAiBrain.Bind(this);
                SetBrain(_defaultAiBrain);
            }
        }

        public void SetBrain(IPlayerBrain nextBrain)
        {
            if (_activeBrain == nextBrain) return;
            _activeBrain?.OnDeactivated();
            _activeBrain = nextBrain;
            if (_activeBrain != null)
            {
                _activeBrain.Bind(this);
                _activeBrain.OnActivated();
            }

            if (_activeRing != null)
            {
                _activeRing.SetActive(IsHumanControlled);
            }
        }

        public void RestoreDefaultAIBrain()
        {
            SetBrain(_defaultAiBrain);
        }

        public void SetHoldingBallInHands(bool holding)
        {
            IsHoldingBallInHands = holding;
        }

        public void ShowForwardRunBadge(float duration)
        {
            _runBadgeTimer = Mathf.Max(_runBadgeTimer, duration);
            if (_runBadge != null) _runBadge.SetActive(true);
        }

        public void ResetToKickoff()
        {
            CacheComponents();
            IsHoldingBallInHands = false;
            _runBadgeTimer = 0f;
            if (_runBadge != null) _runBadge.SetActive(false);

            if (_pitch != null && _motor != null)
            {
                FormationAnchor = _pitch.GetKickoffPosition(_teamSide, _role);
                float facingX = _pitch.GetAttackDirectionX(_teamSide);
                _motor.ResetMotor(FormationAnchor, Quaternion.LookRotation(new Vector3(facingX, 0f, 0f), Vector3.up));
            }
            _activeBrain?.ResetState();
        }

        private void Update()
        {
            if (Team != null && !Team.IsMatchPlayable)
            {
                Motor.SetMoveInput(Vector3.zero, false, false);
                return;
            }

            _activeBrain?.Tick(Time.deltaTime);

            if (_runBadgeTimer > 0f)
            {
                _runBadgeTimer -= Time.deltaTime;
                if (_runBadgeTimer <= 0f && _runBadge != null) _runBadge.SetActive(false);
            }
        }

        private void FixedUpdate()
        {
            if (Team == null || !Team.IsMatchPlayable || _ball == null || _stats == null) return;
            TryClaimLooseOrInterceptionBall();
        }

        private void TryClaimLooseOrInterceptionBall()
        {
            if (!_ball.CanBeClaimedBy(this)) return;

            Vector3 diff = _ball.Position - transform.position;
            float horizDist = new Vector2(diff.x, diff.z).magnitude;
            float pickupRadius = _role == PlayerRole.Goalkeeper ? _stats.GkCatchRadius : _stats.DribblePickupRadius;

            if (horizDist > pickupRadius) return;
            if (_ball.Position.y > _stats.ControlMaxBallHeight && _role != PlayerRole.Goalkeeper) return;

            if (_ball.CurrentOwner == null)
            {
                _ball.SetOwner(this, 0.08f);
                Team.NotifyPossessionGained(this);
            }
            else if (_ball.CurrentOwner.TeamSide != _teamSide && Motor.IsTackling)
            {
                PlayerAgent prev = _ball.CurrentOwner;
                prev.Motor.ApplyStun(_stats.StunDuration);
                _ball.ReleaseOwner(0f);
                _ball.SetOwner(this, _ball.Config.TackleStealImmunitySeconds);
                Team.NotifyPossessionGained(this);
            }
        }
    }
}
