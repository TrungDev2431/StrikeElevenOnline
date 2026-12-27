using StrikeEleven.Core;
using StrikeEleven.Player;
using UnityEngine;

namespace StrikeEleven.Networking
{
    public class NetworkInputBrain : MonoBehaviour, IPlayerBrain
    {
        private PlayerAgent _agent;
        private NetworkPlayerInput _latestInput;
        private Vector3 _lastAimDir = Vector3.left;

        private bool _pendingSwitchOrRun;
        private bool _pendingTackle;
        private byte _pendingReleasedAction;
        private float _pendingReleasedPower01;
        private float _switchGraceTimer;

        public bool IsHumanControlled => true;
        public bool IsCharging => _latestInput.IsCharging;
        public float ChargeNormalized => _latestInput.ChargeNormalized;
        public bool IsFinesseModifierHeld => _latestInput.FinesseHeld;

        public void Bind(PlayerAgent agent)
        {
            _agent = agent;
        }

        public void OnActivated()
        {
            _pendingReleasedAction = 0;
            _pendingReleasedPower01 = 0f;
            float grace = _agent != null && _agent.Stats != null ? _agent.Stats.PostSwitchGraceSeconds : 0.15f;
            _switchGraceTimer = grace;
        }

        public void OnDeactivated()
        {
            _pendingReleasedAction = 0;
            _pendingReleasedPower01 = 0f;
        }

        public void ResetState()
        {
            _latestInput = default;
            _lastAimDir = Vector3.left;
            _pendingSwitchOrRun = false;
            _pendingTackle = false;
            _pendingReleasedAction = 0;
            _pendingReleasedPower01 = 0f;
            _switchGraceTimer = 0f;
        }

        public void SubmitInput(NetworkPlayerInput input)
        {
            _latestInput = input;

            if (input.SwitchOrRunPressed)
            {
                _pendingSwitchOrRun = true;
            }
            if (input.TacklePressed)
            {
                _pendingTackle = true;
            }
            if (input.ReleasedAction != 0)
            {
                _pendingReleasedAction = input.ReleasedAction;
                _pendingReleasedPower01 = Mathf.Clamp(input.ReleasedPower01, 0.12f, 1f);
            }
        }

        public void Tick(float deltaTime)
        {
            if (_agent == null || _agent.Stats == null) return;

            if (_switchGraceTimer > 0f)
            {
                _switchGraceTimer = Mathf.Max(0f, _switchGraceTimer - deltaTime);
            }

            Vector3 moveWorld = new Vector3(_latestInput.Move.x, 0f, _latestInput.Move.y);
            if (moveWorld.sqrMagnitude > 1f) moveWorld.Normalize();

            if (moveWorld.sqrMagnitude > 0.04f)
            {
                _lastAimDir = moveWorld.normalized;
            }
            else if (_agent.transform.forward.sqrMagnitude > 0.04f)
            {
                _lastAimDir = new Vector3(_agent.transform.forward.x, 0f, _agent.transform.forward.z).normalized;
            }

            bool hasBall = _agent.HasBall;
            float jockeyMult = _agent.Ball != null && _agent.Ball.Config != null
                ? _agent.Ball.Config.JockeySpeedMultiplier
                : 0.72f;
            Vector3 faceTarget = _agent.Ball != null ? _agent.Ball.Position : (_agent.transform.position + _lastAimDir);
            _agent.Motor.SetJockey(_latestInput.Jockey, faceTarget, jockeyMult);

            if (!hasBall && _pendingSwitchOrRun && _agent.Team != null)
            {
                _pendingSwitchOrRun = false;
                _agent.Team.SwitchToBestDefender(_agent);
                return;
            }

            if (hasBall)
            {
                if (_pendingSwitchOrRun)
                {
                    _pendingSwitchOrRun = false;
                    _agent.Actions.TriggerForwardRun(_lastAimDir);
                }

                if (_switchGraceTimer <= 0f && _pendingReleasedAction != 0)
                {
                    var action = (PlayerInputBrain.ChargeAction)_pendingReleasedAction;
                    float power = _pendingReleasedPower01;
                    _pendingReleasedAction = 0;
                    _pendingReleasedPower01 = 0f;
                    ExecuteChargedAction(action, power);
                }

                _pendingTackle = false;
                Vector3 finalMove = _latestInput.IsCharging ? moveWorld * 0.45f : moveWorld;
                _agent.Motor.SetMoveInput(finalMove, _latestInput.Sprint && !_latestInput.IsCharging, hasBall: true);
            }
            else
            {
                _pendingReleasedAction = 0;
                _pendingReleasedPower01 = 0f;
                Vector3 finalMove = moveWorld;

                if (_latestInput.Contain && _agent.Ball != null)
                {
                    Vector3 toBall = _agent.Ball.Position - _agent.transform.position;
                    toBall.y = 0f;
                    finalMove = toBall.magnitude > 1.6f
                        ? Vector3.Lerp(moveWorld, toBall.normalized, 0.72f)
                        : moveWorld * 0.5f;
                }

                if (_pendingTackle)
                {
                    _pendingTackle = false;
                    if (_switchGraceTimer <= 0f)
                    {
                        _agent.Actions.ExecuteStandingTackle(finalMove);
                    }
                }

                _agent.Motor.SetMoveInput(finalMove, _latestInput.Sprint, hasBall: false);
            }
        }

        private void ExecuteChargedAction(PlayerInputBrain.ChargeAction action, float power01)
        {
            switch (action)
            {
                case PlayerInputBrain.ChargeAction.GroundPass:
                    _agent.Actions.ExecuteGroundPass(_lastAimDir, power01);
                    break;
                case PlayerInputBrain.ChargeAction.ThroughBall:
                    _agent.Actions.ExecuteThroughBall(_lastAimDir, power01);
                    break;
                case PlayerInputBrain.ChargeAction.LoftedThroughBall:
                    _agent.Actions.ExecuteLoftedThroughBall(_lastAimDir, power01);
                    break;
                case PlayerInputBrain.ChargeAction.LobPass:
                    _agent.Actions.ExecuteLobPass(_lastAimDir, power01);
                    break;
                case PlayerInputBrain.ChargeAction.Shot:
                    _agent.Actions.ExecutePowerShot(_lastAimDir, power01);
                    break;
                case PlayerInputBrain.ChargeAction.FinesseShot:
                    _agent.Actions.ExecuteFinesseShot(_lastAimDir, power01);
                    break;
                case PlayerInputBrain.ChargeAction.PowerDriveShot:
                    _agent.Actions.ExecutePowerDriveShot(_lastAimDir, power01);
                    break;
                case PlayerInputBrain.ChargeAction.LowDrivenShot:
                    _agent.Actions.ExecuteLowDrivenShot(_lastAimDir, power01);
                    break;
            }
        }
    }
}
