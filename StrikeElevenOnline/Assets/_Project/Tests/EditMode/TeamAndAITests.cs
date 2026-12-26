using System.Collections.Generic;
using NUnit.Framework;
using StrikeEleven.AI;
using StrikeEleven.Ball;
using StrikeEleven.Config;
using StrikeEleven.Core;
using StrikeEleven.Player;
using UnityEngine;

namespace StrikeEleven.Tests.EditMode
{
    public class TeamAndAITests
    {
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

        [Test]
        public void GoalkeeperIntercept_DetectsIncomingShotWithinGoalMouth()
        {
            bool hit = GoalkeeperAI.TryPredictGoalLineIntercept(
                goalLineX: -24f,
                attackX: 1,
                goalWidth: _pitch.GoalWidth,
                ballPos: new Vector3(-12f, 1.0f, 0f),
                ballVel: new Vector3(-20f, 0f, 2.0f),
                out float interceptZ,
                out float timeToLine);

            Assert.IsTrue(hit);
            Assert.AreEqual(0.6f, timeToLine, 0.01f);
            Assert.AreEqual(1.2f, interceptZ, 0.01f);
        }

        [Test]
        public void GoalkeeperIntercept_IgnoresShotMovingAwayFromGoal()
        {
            bool hit = GoalkeeperAI.TryPredictGoalLineIntercept(
                goalLineX: -24f,
                attackX: 1,
                goalWidth: _pitch.GoalWidth,
                ballPos: new Vector3(-12f, 1.0f, 0f),
                ballVel: new Vector3(15f, 0f, 0f),
                out _,
                out _);

            Assert.IsFalse(hit);
        }

        [Test]
        public void TeamManager_AntiClumping_AssignsSinglePrimaryPresser()
        {
            var ballGo = new GameObject("Ball");
            ballGo.transform.position = Vector3.zero;
            var ball = ballGo.AddComponent<BallPhysics>();
            ball.Configure(_ballCfg, _pitch, null, null);
            _created.Add(ballGo);

            var teamGo = new GameObject("Team_Away");
            var team = teamGo.AddComponent<TeamManager>();
            team.Initialize(TeamSide.Away, false, null, ball, _pitch, _stats, null);
            _created.Add(teamGo);

            var roles = new[] { PlayerRole.Goalkeeper, PlayerRole.Defender, PlayerRole.MidfielderLeft, PlayerRole.MidfielderRight, PlayerRole.Forward };
            var positions = new[]
            {
                new Vector3(22f, 0f, 0f),
                new Vector3(12f, 0f, 0f),
                new Vector3(6f, 0f, 2f),
                new Vector3(4f, 0f, -1f),
                new Vector3(2f, 0f, 0f)
            };

            var list = new List<PlayerAgent>();
            for (int i = 0; i < roles.Length; i++)
            {
                var pGo = new GameObject($"Away_{roles[i]}");
                pGo.transform.position = positions[i];
                var agent = pGo.AddComponent<PlayerAgent>();
                agent.Initialize(TeamSide.Away, roles[i], team, null, ball, _pitch, _ballCfg, _stats, null, null, null, null);
                list.Add(agent);
                _created.Add(pGo);
            }
            team.RegisterPlayers(list);
            team.RefreshDefensiveAssignments();

            int pressers = 0;
            int covers = 0;
            int zonals = 0;
            foreach (var p in list)
            {
                if (p.DefensiveRole == DefensiveAssignment.PrimaryPresser) pressers++;
                if (p.DefensiveRole == DefensiveAssignment.SecondaryCover) covers++;
                if (p.DefensiveRole == DefensiveAssignment.ZonalMarker) zonals++;
            }

            Assert.AreEqual(1, pressers);
            Assert.AreEqual(1, covers);
            Assert.AreEqual(2, zonals);
            Assert.AreEqual(DefensiveAssignment.PrimaryPresser, team.FindByRole(PlayerRole.Forward).DefensiveRole);
            Assert.AreEqual(DefensiveAssignment.None, team.FindByRole(PlayerRole.Goalkeeper).DefensiveRole);
        }

        [Test]
        public void TeamManager_SmartSwitch_ExcludesGoalkeeperWhenOutfieldAvailable()
        {
            var ballGo = new GameObject("Ball");
            ballGo.transform.position = new Vector3(-21f, 0.25f, 0f);
            var ball = ballGo.AddComponent<BallPhysics>();
            ball.Configure(_ballCfg, _pitch, null, null);
            _created.Add(ballGo);

            var inputGo = new GameObject("InputBrain");
            var input = inputGo.AddComponent<PlayerInputBrain>();
            _created.Add(inputGo);

            var teamGo = new GameObject("Team_Home");
            var team = teamGo.AddComponent<TeamManager>();
            team.Initialize(TeamSide.Home, true, null, ball, _pitch, _stats, input);
            _created.Add(teamGo);

            var gkGo = new GameObject("Home_GK");
            gkGo.transform.position = new Vector3(-22f, 0f, 0f);
            var gk = gkGo.AddComponent<PlayerAgent>();
            gk.Initialize(TeamSide.Home, PlayerRole.Goalkeeper, team, null, ball, _pitch, _ballCfg, _stats, null, null, null, null);
            _created.Add(gkGo);

            var defGo = new GameObject("Home_DEF");
            defGo.transform.position = new Vector3(-16f, 0f, 0f);
            var def = defGo.AddComponent<PlayerAgent>();
            def.Initialize(TeamSide.Home, PlayerRole.Defender, team, null, ball, _pitch, _ballCfg, _stats, null, null, null, null);
            _created.Add(defGo);

            team.RegisterPlayers(new List<PlayerAgent> { gk, def });

            bool switched = team.SwitchToBestDefender();
            Assert.IsTrue(switched);
            Assert.AreEqual(def, team.ActivePlayer);
        }
    }
}
