using System.Collections.Generic;
using NUnit.Framework;
using StrikeEleven.Ball;
using StrikeEleven.Config;
using StrikeEleven.Core;
using StrikeEleven.Player;
using UnityEngine;

namespace StrikeEleven.Tests.EditMode
{
    public class BallPhysicsAndActionsTests
    {
        private class StubTeamContext : ITeamContext
        {
            public TeamSide Side { get; set; }
            public bool IsMatchPlayable { get; set; } = true;
            public List<PlayerAgent> MutablePlayers { get; } = new List<PlayerAgent>();
            public IReadOnlyList<PlayerAgent> Players => MutablePlayers;
            public PlayerAgent BallCarrier { get; set; }
            public void NotifyPassSent(PlayerAgent receiver) { }
            public void NotifyPossessionGained(PlayerAgent owner) { }
            public bool SwitchToBestDefender(PlayerAgent exclude = null) => false;
            public bool CommandTeammateForwardRun(PlayerAgent carrier, Vector3 aimDir) => false;
        }

        private readonly List<Object> _created = new List<Object>();
        private PitchConfigSO _pitch;
        private BallPhysicsConfigSO _ballCfg;
        private PlayerStatsSO _stats;

        [SetUp]
        public void SetUp()
        {
            _pitch = ScriptableObject.CreateInstance<PitchConfigSO>();
            _ballCfg = ScriptableObject.CreateInstance<BallPhysicsConfigSO>();
            _stats = ScriptableObject.CreateInstance<PlayerStatsSO>();
            _created.Add(_pitch);
            _created.Add(_ballCfg);
            _created.Add(_stats);
        }

        [TearDown]
        public void TearDown()
        {
            for (int i = _created.Count - 1; i >= 0; i--)
            {
                if (_created[i] != null) Object.DestroyImmediate(_created[i]);
            }
            _created.Clear();
        }

        private BallPhysics CreateBall(Vector3 pos)
        {
            var go = new GameObject("TestBall");
            go.transform.position = pos;
            var bp = go.AddComponent<BallPhysics>();
            bp.Configure(_ballCfg, _pitch, null, null);
            _created.Add(go);
            return bp;
        }

        private PlayerAgent CreateAgent(string name, TeamSide side, PlayerRole role, Vector3 pos, BallPhysics ball, ITeamContext team, ITeamContext opp)
        {
            var go = new GameObject(name);
            go.transform.position = pos;
            var agent = go.AddComponent<PlayerAgent>();
            agent.Initialize(side, role, team, opp, ball, _pitch, _ballCfg, _stats, null, null, null, null);
            _created.Add(go);
            return agent;
        }

        [Test]
        public void MagnusForce_CurlsInward_FromBothWings_HomeAndAway()
        {
            foreach (int attackX in new[] { 1, -1 })
            {
                Vector3 vel = new Vector3(attackX * 22f, 0f, 0f);

                // Left wing (Z > 0) -> far post has Z < 0 -> force.z must be positive (Wait: bend inward toward Z = 0 from outside!)
                float farPostFromLeft = -(_pitch.GoalWidth * 0.38f);
                float spinLeft = BallActions.ComputeInwardFinesseSpinSign(attackX, farPostFromLeft) * 20f;
                Vector3 forceFromLeft = BallPhysics.ComputeMagnusForce(_ballCfg.MagnusCoefficient, new Vector3(0f, spinLeft, 0f), vel);
                // Launch goes slightly toward farPostZ (< 0), so inward curve back toward Z=0 pulls OPPOSITE to sign(farPostZ)
                Assert.Greater(forceFromLeft.z * -Mathf.Sign(farPostFromLeft), 0f, $"attackX={attackX} farPost<0 must curve inward (+Z)");

                float farPostFromRight = _pitch.GoalWidth * 0.38f;
                float spinRight = BallActions.ComputeInwardFinesseSpinSign(attackX, farPostFromRight) * 20f;
                Vector3 forceFromRight = BallPhysics.ComputeMagnusForce(_ballCfg.MagnusCoefficient, new Vector3(0f, spinRight, 0f), vel);
                Assert.Greater(forceFromRight.z * -Mathf.Sign(farPostFromRight), 0f, $"attackX={attackX} farPost>0 must curve inward (-Z)");
            }
        }

        [Test]
        public void PassScoring_PrefersAlignedUnblockedTeammate()
        {
            var ball = CreateBall(Vector3.zero);
            var home = new StubTeamContext { Side = TeamSide.Home };
            var away = new StubTeamContext { Side = TeamSide.Away };

            var passer = CreateAgent("Passer", TeamSide.Home, PlayerRole.Forward, Vector3.zero, ball, home, away);
            var blockedMate = CreateAgent("BlockedMate", TeamSide.Home, PlayerRole.MidfielderLeft, new Vector3(10f, 0f, 3.0f), ball, home, away);
            var openMate = CreateAgent("OpenMate", TeamSide.Home, PlayerRole.MidfielderRight, new Vector3(10f, 0f, -3.0f), ball, home, away);
            var blocker = CreateAgent("Blocker", TeamSide.Away, PlayerRole.Defender, new Vector3(5f, 0f, 1.5f), ball, away, home);

            home.MutablePlayers.AddRange(new[] { passer, blockedMate, openMate });
            away.MutablePlayers.Add(blocker);

            PlayerAgent chosen = passer.Actions.FindBestPassTarget(Vector3.right, isThroughBall: false);
            Assert.AreEqual(openMate, chosen);
        }

        [Test]
        public void BallPhysics_KickImmunity_BlocksImmediateSelfReclaim()
        {
            var ball = CreateBall(new Vector3(0.4f, 0.25f, 0f));
            var home = new StubTeamContext { Side = TeamSide.Home };
            var away = new StubTeamContext { Side = TeamSide.Away };
            var kicker = CreateAgent("Kicker", TeamSide.Home, PlayerRole.Forward, Vector3.zero, ball, home, away);
            var opponent = CreateAgent("Opponent", TeamSide.Away, PlayerRole.Defender, new Vector3(4f, 0f, 0f), ball, away, home);

            ball.SetOwner(kicker);
            ball.Kick(kicker, new Vector3(20f, 0f, 0f), Vector3.zero, KickType.GroundPass, 0.6f, null);

            Assert.IsFalse(ball.CanBeClaimedBy(kicker));
            Assert.Greater(ball.KickImmunityRemaining, 0f);
            Assert.IsTrue(ball.CanBeClaimedBy(opponent));
        }

        [Test]
        public void PlayerMotor_SprintDrainsAndRegensStamina()
        {
            var go = new GameObject("MotorTest");
            var motor = go.AddComponent<PlayerMotor>();
            motor.Configure(_stats, null);
            _created.Add(go);

            Assert.AreEqual(1f, motor.StaminaNormalized, 0.001f);

            motor.SetMoveInput(Vector3.right, sprint: true, hasBall: false);
            for (int i = 0; i < 60; i++) motor.StepStamina(0.05f);
            Assert.Less(motor.StaminaNormalized, 0.35f);

            motor.SetMoveInput(Vector3.zero, sprint: false, hasBall: false);
            float drained = motor.StaminaNormalized;
            for (int i = 0; i < 40; i++) motor.StepStamina(0.05f);
            Assert.Greater(motor.StaminaNormalized, drained);
        }
    }
}
