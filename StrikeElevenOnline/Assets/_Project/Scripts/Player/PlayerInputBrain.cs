using StrikeEleven.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace StrikeEleven.Player
{
    public class PlayerInputBrain : MonoBehaviour, IPlayerBrain
    {
        [Tooltip("false = Chuan FC Online PC (Arrow di chuyen, A/S/W/D/Z+D/Q+W/Q/E/C hanh dong). true = WASD di chuyen, U/J/I/K/L/O hanh dong.")]
        [SerializeField] private bool _useWasdMovement = false;

        public enum ChargeAction : byte
        {
            None = 0,
            GroundPass = 1,
            ThroughBall = 2,
            Shot = 3,
            FinesseShot = 4,
            LobPass = 5,
            LoftedThroughBall = 6,
            PowerDriveShot = 7,
            LowDrivenShot = 8
        }

        private InputActionMap _actionMap;
        private InputAction _moveAction;
        private InputAction _sprintAction;
        private InputAction _jockeyAction;
        private InputAction _switchOrRunAction;
        private InputAction _passAction;
        private InputAction _throughAction;
        private InputAction _lobAction;
        private InputAction _shootAction;
        private InputAction _finesseAction;
        private InputAction _powerShotAction;
        private InputAction _pauseAction;
        private InputAction _skipReplayAction;

        private PlayerAgent _agent;
        private ChargeAction _activeCharge = ChargeAction.None;
        private float _chargeTimer;
        private float _switchGraceTimer;
        private Vector3 _lastAimDir = Vector3.right;
        private bool _hasExplicitMoveAim;
        private bool _qUsedForLoft;

        // One-touch / loose-ball input buffer (10A/12) + double-tap detectors (10B)
        private ChargeAction _bufferedAction = ChargeAction.None;
        private float _bufferedPower;
        private Vector3 _bufferedAim = Vector3.right;
        private bool _bufferedExplicitAim;
        private float _bufferTimer;
        private float _lastShootTapTime = -10f;
        private float _lastSprintTapTime = -10f;

        public bool IsHumanControlled => true;
        public bool UseWasdMovement => _useWasdMovement;
        public bool IsCharging => _activeCharge != ChargeAction.None;
        public ChargeAction ActiveChargeAction => _activeCharge;
        public bool HasBufferedAction => _bufferedAction != ChargeAction.None && _bufferTimer > 0f;
        public Vector3 CurrentAimDirection => _lastAimDir;
        public bool HasExplicitAim => _hasExplicitMoveAim;
        public float ChargeNormalized
        {
            get
            {
                if (_agent == null || _agent.Stats == null || _activeCharge == ChargeAction.None) return 0f;
                return Mathf.Clamp01(_chargeTimer / Mathf.Max(0.1f, _agent.Stats.MaxChargeTime));
            }
        }
        public bool IsFinesseModifierHeld => _finesseAction != null && _finesseAction.IsPressed();
        public bool IsPowerShotModifierHeld => _powerShotAction != null && _powerShotAction.IsPressed();
        public bool IsPausePressedThisFrame => _pauseAction != null && _pauseAction.WasPressedThisFrame();
        public bool IsSkipReplayPressedThisFrame => _skipReplayAction != null && _skipReplayAction.WasPressedThisFrame();

        public void TriggerBufferedActionForTest(ChargeAction action, float power01, Vector3 aimDir)
        {
            _bufferedAction = action;
            _bufferedPower = Mathf.Clamp(power01, 0.12f, 1f);
            _bufferedAim = aimDir.sqrMagnitude > 0.01f ? aimDir.normalized : Vector3.right;
            _bufferedExplicitAim = true;
            _bufferTimer = 0.55f;
            TryFlushBufferedAction();
        }

        public void SetUseWasdMovement(bool useWasd)
        {
            _useWasdMovement = useWasd;
            CancelCharge();
            BuildInputActions();
        }

        private void Awake()
        {
            BuildInputActions();
        }

        private void OnEnable()
        {
            _actionMap?.Enable();
        }

        private void OnDisable()
        {
            _actionMap?.Disable();
        }

        private void OnDestroy()
        {
            _actionMap?.Dispose();
        }

        private void BuildInputActions()
        {
            _actionMap?.Dispose();
            _actionMap = new InputActionMap("StrikeElevenGameplay");

            _moveAction = _actionMap.AddAction("Move", InputActionType.Value);
            if (_useWasdMovement)
            {
                _moveAction.AddCompositeBinding("2DVector")
                    .With("Up", "<Keyboard>/w")
                    .With("Down", "<Keyboard>/s")
                    .With("Left", "<Keyboard>/a")
                    .With("Right", "<Keyboard>/d");
                _moveAction.AddCompositeBinding("2DVector")
                    .With("Up", "<Keyboard>/upArrow")
                    .With("Down", "<Keyboard>/downArrow")
                    .With("Left", "<Keyboard>/leftArrow")
                    .With("Right", "<Keyboard>/rightArrow");

                _sprintAction = _actionMap.AddAction("Sprint", InputActionType.Button, "<Keyboard>/leftShift");
                _jockeyAction = _actionMap.AddAction("Jockey", InputActionType.Button, "<Keyboard>/o");
                _switchOrRunAction = _actionMap.AddAction("SwitchOrRun", InputActionType.Button, "<Keyboard>/q");
                _lobAction = _actionMap.AddAction("Lob", InputActionType.Button, "<Keyboard>/u");
                _passAction = _actionMap.AddAction("Pass", InputActionType.Button, "<Keyboard>/j");
                _throughAction = _actionMap.AddAction("Through", InputActionType.Button, "<Keyboard>/i");
                _shootAction = _actionMap.AddAction("Shoot", InputActionType.Button, "<Keyboard>/k");
                _finesseAction = _actionMap.AddAction("Finesse", InputActionType.Button, "<Keyboard>/l");
                _powerShotAction = _actionMap.AddAction("PowerShot", InputActionType.Button, "<Keyboard>/h");
            }
            else
            {
                _moveAction.AddCompositeBinding("2DVector")
                    .With("Up", "<Keyboard>/upArrow")
                    .With("Down", "<Keyboard>/downArrow")
                    .With("Left", "<Keyboard>/leftArrow")
                    .With("Right", "<Keyboard>/rightArrow");

                _sprintAction = _actionMap.AddAction("Sprint", InputActionType.Button);
                _sprintAction.AddBinding("<Keyboard>/e");
                _sprintAction.AddBinding("<Keyboard>/leftShift");

                _jockeyAction = _actionMap.AddAction("Jockey", InputActionType.Button, "<Keyboard>/c");
                _switchOrRunAction = _actionMap.AddAction("SwitchOrRun", InputActionType.Button, "<Keyboard>/q");
                _lobAction = _actionMap.AddAction("Lob", InputActionType.Button, "<Keyboard>/a");
                _passAction = _actionMap.AddAction("Pass", InputActionType.Button, "<Keyboard>/s");
                _throughAction = _actionMap.AddAction("Through", InputActionType.Button, "<Keyboard>/w");
                _shootAction = _actionMap.AddAction("Shoot", InputActionType.Button, "<Keyboard>/d");
                _finesseAction = _actionMap.AddAction("Finesse", InputActionType.Button, "<Keyboard>/z");
                _powerShotAction = _actionMap.AddAction("PowerShot", InputActionType.Button, "<Keyboard>/f");
            }

            _pauseAction = _actionMap.AddAction("Pause", InputActionType.Button, "<Keyboard>/escape");
            _skipReplayAction = _actionMap.AddAction("SkipReplay", InputActionType.Button);
            _skipReplayAction.AddBinding("<Keyboard>/space");
            _skipReplayAction.AddBinding("<Keyboard>/enter");

            _actionMap.Enable();
        }

        public Vector2 ReadMoveInput() => _moveAction != null ? _moveAction.ReadValue<Vector2>() : Vector2.zero;
        public bool IsSprintHeld() => _sprintAction != null && _sprintAction.IsPressed();
        public bool IsJockeyHeld() => _jockeyAction != null && _jockeyAction.IsPressed();
        public bool IsContainHeld() => _passAction != null && _passAction.IsPressed();
        public bool WasSwitchPressed() => _switchOrRunAction != null && _switchOrRunAction.WasPressedThisFrame();
        public bool WasShootPressed() => _shootAction != null && _shootAction.WasPressedThisFrame();
        public bool IsPassHeld() => _passAction != null && _passAction.IsPressed();
        public bool WasPassPressed() => _passAction != null && _passAction.WasPressedThisFrame();
        public bool IsThroughHeld() => _throughAction != null && _throughAction.IsPressed();
        public bool WasThroughPressed() => _throughAction != null && _throughAction.WasPressedThisFrame();
        public bool IsLobHeld() => _lobAction != null && _lobAction.IsPressed();
        public bool WasLobPressed() => _lobAction != null && _lobAction.WasPressedThisFrame();
        public bool IsShootHeld() => _shootAction != null && _shootAction.IsPressed();
        public bool IsSwitchHeld() => _switchOrRunAction != null && _switchOrRunAction.IsPressed();

        public void Bind(PlayerAgent agent)
        {
            _agent = agent;
        }

        public void OnActivated()
        {
            CancelCharge();
            float grace = _agent != null && _agent.Stats != null ? _agent.Stats.PostSwitchGraceSeconds : 0.15f;
            _switchGraceTimer = grace;
        }

        public void OnDeactivated()
        {
            CancelCharge();
        }

        public void ResetState()
        {
            CancelCharge();
            ClearBuffer();
            _switchGraceTimer = 0f;
            _lastAimDir = Vector3.right;
            _hasExplicitMoveAim = false;
            _bufferedExplicitAim = false;
            _qUsedForLoft = false;
            _lastShootTapTime = -10f;
            _lastSprintTapTime = -10f;
        }

        public void Tick(float deltaTime)
        {
            if (_agent == null || _agent.Stats == null || _actionMap == null) return;

            if (_switchGraceTimer > 0f)
            {
                _switchGraceTimer = Mathf.Max(0f, _switchGraceTimer - deltaTime);
            }
            if (_bufferTimer > 0f)
            {
                _bufferTimer = Mathf.Max(0f, _bufferTimer - deltaTime);
                if (_bufferTimer <= 0f) ClearBuffer();
            }

            Vector2 moveInput = _moveAction.ReadValue<Vector2>();
            bool sprintHeld = _sprintAction.IsPressed();
            bool jockeyHeld = _jockeyAction.IsPressed();
            bool hasBall = _agent.HasBall;
            bool canOffenseInput = hasBall || IsLooseOrIncomingBallReachable();

            Vector3 moveWorld = new Vector3(moveInput.x, 0f, moveInput.y);
            _hasExplicitMoveAim = moveWorld.sqrMagnitude > 0.04f;
            if (_hasExplicitMoveAim)
            {
                _lastAimDir = moveWorld.normalized;
            }
            else if (_agent.transform.forward.sqrMagnitude > 0.04f)
            {
                _lastAimDir = new Vector3(_agent.transform.forward.x, 0f, _agent.transform.forward.z).normalized;
            }

            // Double-tap Sprint triggers Knock-On burst dribble touch
            if (_sprintAction.WasPressedThisFrame() && hasBall)
            {
                float now = Time.unscaledTime;
                if (now - _lastSprintTapTime <= 0.28f)
                {
                    _agent.Ball?.TriggerKnockOn(_agent, _lastAimDir);
                }
                _lastSprintTapTime = now;
            }

            if (_switchOrRunAction.WasReleasedThisFrame())
            {
                if (hasBall && !_qUsedForLoft)
                {
                    _agent.Actions.TriggerForwardRun(_lastAimDir);
                }
                _qUsedForLoft = false;
            }

            if (!hasBall && _switchOrRunAction.WasPressedThisFrame() && _agent.Team != null)
            {
                _agent.Team.SwitchToBestDefender(_agent);
                return;
            }

            float jockeyMult = _agent.Ball != null && _agent.Ball.Config != null
                ? _agent.Ball.Config.JockeySpeedMultiplier
                : 0.72f;
            Vector3 faceTarget = _agent.Ball != null ? _agent.Ball.Position : (_agent.transform.position + _lastAimDir);
            _agent.Motor.SetJockey(jockeyHeld, faceTarget, jockeyMult);

            // Auto-execute buffered 1-touch action as soon as ball enters striking range
            TryFlushBufferedAction();

            if (canOffenseInput)
            {
                HandleOffenseInputs(deltaTime, moveWorld, sprintHeld);
            }
            else
            {
                CancelCharge();
                HandleDefenseInputs(moveWorld, sprintHeld);
            }
        }

        private bool IsLooseOrIncomingBallReachable()
        {
            if (_agent == null || _agent.Ball == null) return false;
            var owner = _agent.Ball.CurrentOwner;
            if (owner != null && owner.TeamSide != _agent.TeamSide) return false;

            Vector3 diff = _agent.Ball.Position - _agent.transform.position;
            float horizDist = new Vector2(diff.x, diff.z).magnitude;
            if (horizDist <= 3.6f && _agent.Ball.Position.y <= 1.85f) return true;
            if (_agent.Ball.IntendedReceiver == _agent && horizDist <= 8.0f) return true;
            return false;
        }

        private void HandleOffenseInputs(float dt, Vector3 moveWorld, bool sprintHeld)
        {
            if (_activeCharge == ChargeAction.None)
            {
                if (_shootAction.WasPressedThisFrame())
                {
                    float now = Time.unscaledTime;
                    bool isDoubleTap = (now - _lastShootTapTime) <= 0.25f;
                    _lastShootTapTime = now;

                    if (IsPowerShotModifierHeld)
                    {
                        _activeCharge = ChargeAction.PowerDriveShot;
                    }
                    else if (IsFinesseModifierHeld)
                    {
                        _activeCharge = ChargeAction.FinesseShot;
                    }
                    else if (isDoubleTap)
                    {
                        _activeCharge = ChargeAction.LowDrivenShot;
                    }
                    else
                    {
                        _activeCharge = ChargeAction.Shot;
                    }
                    _chargeTimer = 0f;
                }
                else if (_lobAction.WasPressedThisFrame())
                {
                    _activeCharge = ChargeAction.LobPass;
                    _chargeTimer = 0f;
                }
                else if (_passAction.WasPressedThisFrame())
                {
                    _activeCharge = ChargeAction.GroundPass;
                    _chargeTimer = 0f;
                }
                else if (_throughAction.WasPressedThisFrame())
                {
                    bool qHeld = _switchOrRunAction.IsPressed();
                    _activeCharge = qHeld ? ChargeAction.LoftedThroughBall : ChargeAction.ThroughBall;
                    if (qHeld) _qUsedForLoft = true;
                    _chargeTimer = 0f;
                }
            }
            else
            {
                _chargeTimer += dt;
                // Allow mid-charge upgrade if user presses F/Z after tapping D
                if (_activeCharge == ChargeAction.Shot)
                {
                    if (IsPowerShotModifierHeld) _activeCharge = ChargeAction.PowerDriveShot;
                    else if (IsFinesseModifierHeld) _activeCharge = ChargeAction.FinesseShot;
                }

                bool released = IsChargeKeyReleased(_activeCharge);
                bool maxed = _chargeTimer >= _agent.Stats.MaxChargeTime;

                if (released || maxed)
                {
                    ReleaseChargedAction();
                }
            }

            Vector3 finalMove = IsCharging ? moveWorld * 0.45f : moveWorld;
            bool neutralStick = moveWorld.sqrMagnitude < 0.04f;
            if (neutralStick && _agent.Ball != null)
            {
                bool shouldStepForBuffer = HasBufferedAction && !_agent.Actions.CanStrikeBall;
                bool shouldAutoReceive = _agent.Ball.IntendedReceiver == _agent && !_agent.HasBall;
                if (shouldStepForBuffer || shouldAutoReceive)
                {
                    float lead = shouldAutoReceive ? 0.16f : 0.12f;
                    Vector3 intercept = _agent.Ball.Position + _agent.Ball.Velocity * lead;
                    Vector3 toBall = intercept - _agent.transform.position;
                    toBall.y = 0f;
                    if (toBall.sqrMagnitude > 0.06f)
                    {
                        finalMove = toBall.normalized;
                    }
                }
            }
            _agent.Motor.SetMoveInput(finalMove, sprintHeld && !IsCharging, hasBall: _agent.HasBall);
        }

        private void HandleDefenseInputs(Vector3 moveWorld, bool sprintHeld)
        {
            Vector3 finalMove = moveWorld;

            if (_passAction.IsPressed() && _agent.Ball != null)
            {
                Vector3 toBall = _agent.Ball.Position - _agent.transform.position;
                toBall.y = 0f;
                finalMove = toBall.magnitude > 1.6f
                    ? Vector3.Lerp(moveWorld, toBall.normalized, 0.72f)
                    : moveWorld * 0.5f;
            }

            if (_switchGraceTimer <= 0f && _shootAction.WasPressedThisFrame())
            {
                _agent.Actions.ExecuteStandingTackle(finalMove);
            }

            _agent.Motor.SetMoveInput(finalMove, sprintHeld, hasBall: false);
        }

        private bool IsChargeKeyReleased(ChargeAction action)
        {
            return action switch
            {
                ChargeAction.GroundPass => !_passAction.IsPressed(),
                ChargeAction.ThroughBall => !_throughAction.IsPressed(),
                ChargeAction.LoftedThroughBall => !_throughAction.IsPressed(),
                ChargeAction.LobPass => !_lobAction.IsPressed(),
                ChargeAction.Shot => !_shootAction.IsPressed(),
                ChargeAction.FinesseShot => !_shootAction.IsPressed(),
                ChargeAction.PowerDriveShot => !_shootAction.IsPressed(),
                ChargeAction.LowDrivenShot => !_shootAction.IsPressed(),
                _ => true
            };
        }

        private void ReleaseChargedAction()
        {
            float power01 = Mathf.Clamp(_chargeTimer / Mathf.Max(0.1f, _agent.Stats.MaxChargeTime), 0.18f, 1f);
            ChargeAction executed = _activeCharge;
            bool explicitAim = _hasExplicitMoveAim;
            CancelCharge();

            if (!ExecuteActionNow(executed, power01, _lastAimDir, explicitAim))
            {
                _bufferedAction = executed;
                _bufferedPower = power01;
                _bufferedAim = _lastAimDir;
                _bufferedExplicitAim = explicitAim;
                _bufferTimer = 0.55f;
            }
        }

        private void TryFlushBufferedAction()
        {
            if (_bufferedAction == ChargeAction.None || _bufferTimer <= 0f || _agent == null) return;
            if (ExecuteActionNow(_bufferedAction, _bufferedPower, _bufferedAim, _bufferedExplicitAim))
            {
                ClearBuffer();
            }
        }

        private bool ExecuteActionNow(ChargeAction executed, float power01, Vector3 aimDir, bool hasExplicitAim = true)
        {
            if (_agent == null || _agent.Actions == null) return false;
            return executed switch
            {
                ChargeAction.GroundPass => _agent.Actions.ExecuteGroundPass(aimDir, power01, hasExplicitAim),
                ChargeAction.ThroughBall => _agent.Actions.ExecuteThroughBall(aimDir, power01, hasExplicitAim),
                ChargeAction.LoftedThroughBall => _agent.Actions.ExecuteLoftedThroughBall(aimDir, power01, hasExplicitAim),
                ChargeAction.LobPass => _agent.Actions.ExecuteLobPass(aimDir, power01, hasExplicitAim),
                ChargeAction.Shot => _agent.Actions.ExecutePowerShot(aimDir, power01),
                ChargeAction.FinesseShot => _agent.Actions.ExecuteFinesseShot(aimDir, power01),
                ChargeAction.PowerDriveShot => _agent.Actions.ExecutePowerDriveShot(aimDir, power01),
                ChargeAction.LowDrivenShot => _agent.Actions.ExecuteLowDrivenShot(aimDir, power01),
                _ => false
            };
        }

        private void ClearBuffer()
        {
            _bufferedAction = ChargeAction.None;
            _bufferedPower = 0f;
            _bufferedExplicitAim = false;
            _bufferTimer = 0f;
        }

        private void CancelCharge()
        {
            _activeCharge = ChargeAction.None;
            _chargeTimer = 0f;
        }
    }
}
