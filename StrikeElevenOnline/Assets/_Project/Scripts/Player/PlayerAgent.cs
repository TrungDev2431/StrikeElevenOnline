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
        [SerializeField] private MonoBehaviour _teamBehaviour;
        [SerializeField] private MonoBehaviour _opponentTeamBehaviour;
        [SerializeField] private BallPhysics _ball;
        [SerializeField] private PitchConfigSO _pitch;
        [SerializeField] private PlayerStatsSO _stats;
        [SerializeField] private MonoBehaviour _defaultAiBrainBehaviour;
        [SerializeField] private GameObject _activeRing;
        [SerializeField] private GameObject _runBadge;
        [SerializeField] private Transform _visualRoot;
        [SerializeField] private ArticulatedPlayerAnimator _animator;

        private PlayerMotor _motor;
        private BallActions _actions;
        private ITeamContext _teamOverride;
        private ITeamContext _opponentTeamOverride;
        private IPlayerBrain _defaultAiBrainOverride;
        private IPlayerBrain _activeBrain;

        public TeamSide TeamSide => _teamSide;
        public PlayerRole Role => _role;
        public ITeamContext Team => _teamOverride ?? (_teamBehaviour as ITeamContext);
        public ITeamContext OpponentTeam => _opponentTeamOverride ?? (_opponentTeamBehaviour as ITeamContext);
        public PlayerMotor Motor => _motor != null ? _motor : (_motor = GetComponent<PlayerMotor>());
        public BallActions Actions => _actions != null ? _actions : (_actions = GetComponent<BallActions>());
        public BallPhysics Ball => _ball;
        public PitchConfigSO Pitch => _pitch;
        public PlayerStatsSO Stats => _stats;
        public IPlayerBrain ActiveBrain => _activeBrain;
        private IPlayerBrain DefaultAiBrain => _defaultAiBrainOverride ?? (_defaultAiBrainBehaviour as IPlayerBrain);
        public Vector3 FormationAnchor { get; private set; }
        public bool IsHoldingBallInHands { get; private set; }
        public bool IsHumanControlled => _activeBrain != null && _activeBrain.IsHumanControlled;
        public bool HasBall => _ball != null && _ball.CurrentOwner == this;
        public DefensiveAssignment DefensiveRole { get; set; }

        private float _runBadgeTimer;

        private void Awake()
        {
            CacheComponents();
            if (_pitch != null)
            {
                FormationAnchor = _pitch.GetKickoffPosition(_teamSide, _role);
            }
            if (_activeRing != null) _activeRing.SetActive(false);
            if (_runBadge != null) _runBadge.SetActive(false);

            IPlayerBrain defaultBrain = DefaultAiBrain;
            if (_activeBrain == null && defaultBrain != null)
            {
                defaultBrain.Bind(this);
                SetBrain(defaultBrain);
            }
        }

        private void CacheComponents()
        {
            if (_motor == null) _motor = GetComponent<PlayerMotor>();
            if (_actions == null) _actions = GetComponent<BallActions>();
            if (_animator == null) _animator = GetComponent<ArticulatedPlayerAnimator>();
        }

        public void TriggerKickAnim()
        {
            TriggerKickAnim(KickType.GroundPass);
        }

        public void TriggerKickAnim(KickType type)
        {
            CacheComponents();
            _animator?.TriggerKickAnim(type);
        }

        public void SetCelebrating(bool celebrating)
        {
            CacheComponents();
            _animator?.SetCelebrating(celebrating);
        }

        public void SetTrophyCeremonyPose(bool active, bool isChampion, bool isCaptain)
        {
            CacheComponents();
            _animator?.SetTrophyCeremonyPose(active, isChampion, isCaptain);
        }

        public void SetActiveRingVisible(bool visible)
        {
            if (_activeRing != null) _activeRing.SetActive(visible);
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
            _teamOverride = team;
            _teamBehaviour = team as MonoBehaviour;
            _opponentTeamOverride = opponentTeam;
            _opponentTeamBehaviour = opponentTeam as MonoBehaviour;
            _ball = ball;
            _pitch = pitch;
            _stats = stats;
            _defaultAiBrainOverride = defaultAiBrain;
            _defaultAiBrainBehaviour = defaultAiBrain as MonoBehaviour;
            _activeRing = activeRing;
            _runBadge = runBadge;
            _visualRoot = visualRoot;

            if (_pitch != null)
            {
                FormationAnchor = _pitch.GetKickoffPosition(side, role);
            }

            if (_motor != null) _motor.Configure(stats, visualRoot);
            if (_actions != null) _actions.Initialize(this, ball, pitch, ballConfig, stats);

            if (defaultAiBrain != null)
            {
                defaultAiBrain.Bind(this);
                SetBrain(defaultAiBrain);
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
            SetBrain(DefaultAiBrain);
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
            Vector3 flatDiff = new Vector3(diff.x, 0f, diff.z);
            float horizDist = flatDiff.magnitude;
            float pickupRadius = _role == PlayerRole.Goalkeeper ? _stats.GkCatchRadius : 0.95f;

            if (horizDist > pickupRadius) return;
            if (_ball.Position.y > _stats.ControlMaxBallHeight && _role != PlayerRole.Goalkeeper) return;

            if (_ball.CurrentOwner == null)
            {
                // Avoid vacuuming a free ball back onto feet when running directly away from it
                if (_role != PlayerRole.Goalkeeper && horizDist >= 0.55f && Motor != null && Motor.HorizontalVelocity.sqrMagnitude > 0.2f)
                {
                    float dot = Vector3.Dot(Motor.HorizontalVelocity.normalized, flatDiff / horizDist);
                    if (dot <= -0.35f) return;
                }
                _ball.SetOwner(this, 0.06f);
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
