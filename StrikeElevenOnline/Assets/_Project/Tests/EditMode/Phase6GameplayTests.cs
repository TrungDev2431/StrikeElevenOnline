using System.Collections.Generic;
using NUnit.Framework;
using StrikeEleven.Ball;
using StrikeEleven.Config;
using StrikeEleven.Core;
using StrikeEleven.Player;
using UnityEngine;

namespace StrikeEleven.Tests.EditMode
{
    public class Phase6GameplayTests
    {
        private class StubTeam : ITeamContext
        {
            public TeamSide Side { get; set; }
            public bool IsMatchPlayable => true;
            public List<PlayerAgent> List { get; } = new List<PlayerAgent>();
            public IReadOnlyList<PlayerAgent> Players => List;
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

        private (PlayerAgent kicker, PlayerAgent target, BallPhysics ball) CreatePair()
        {
            var ballGo = new GameObject("Ball");
            var ball = ballGo.AddComponent<BallPhysics>();
            ball.Configure(_ballCfg, _pitch, null, null);
            _created.Add(ballGo);

            var home = new StubTeam { Side = TeamSide.Home };
            var away = new StubTeam { Side = TeamSide.Away };

            var kGo = new GameObject("Kicker");
            kGo.transform.position = Vector3.zero;
            var kicker = kGo.AddComponent<PlayerAgent>();
            kicker.Initialize(TeamSide.Home, PlayerRole.MidfielderLeft, home, away, ball, _pitch, _ballCfg, _stats, null, null, null, null);
            _created.Add(kGo);

            var tGo = new GameObject("Target");
            tGo.transform.position = new Vector3(12f, 0f, 0f);
            var target = tGo.AddComponent<PlayerAgent>();
            target.Initialize(TeamSide.Home, PlayerRole.Forward, home, away, ball, _pitch, _ballCfg, _stats, null, null, null, null);
            _created.Add(tGo);

            home.List.Add(kicker);
            home.List.Add(target);
            ball.SetOwner(kicker, 0f);
            return (kicker, target, ball);
        }

        [Test]
        public void LobPass_LaunchesWithHighArcVelocity()
        {
            var (kicker, target, ball) = CreatePair();
            bool ok = kicker.Actions.ExecuteLobPass(Vector3.right, 0.7f);
            Assert.IsTrue(ok);
            Assert.Greater(ball.Velocity.y, 6.0f, "Lob pass should have high upward arc velocity.");
            Assert.Greater(ball.Velocity.x, 10.0f);
            Assert.AreEqual(target, ball.IntendedReceiver);
        }

        [Test]
        public void LoftedThroughBall_LeadsTargetWithArc()
        {
            var (kicker, target, ball) = CreatePair();
            bool ok = kicker.Actions.ExecuteLoftedThroughBall(Vector3.right, 0.75f);
            Assert.IsTrue(ok);
            Assert.Greater(ball.Velocity.y, 7.0f, "Lofted through ball should launch with clear vertical arc.");
            Assert.Greater(ball.Velocity.x, 12.0f);
            Assert.AreEqual(target, ball.IntendedReceiver);
        }

        [Test]
        public void GoalReplayRecorder_CapturesAndReadsFramesInOrder()
        {
            var go = new GameObject("Recorder");
            var rec = go.AddComponent<GoalReplayRecorder>();
            _created.Add(go);

            for (int i = 0; i < 120; i++)
            {
                rec.RecordFrameDirect(new Vector3(i, 0.2f, 0f), Quaternion.identity, new Vector3[0], new Quaternion[0]);
            }

            Assert.AreEqual(GoalReplayRecorder.MaxFrames, rec.FrameCount);
            Assert.AreEqual(119f, rec.GetFrame(rec.FrameCount - 1).BallPos.x, 0.01f);
            Assert.AreEqual(120 - GoalReplayRecorder.MaxFrames, rec.GetFrame(0).BallPos.x, 0.01f);
        }

        [Test]
        public void LocalCareerProfile_RecordsWinDrawLossAndRoundTripsJson()
        {
            var p = new LocalCareerProfileData();
            LocalCareerProfile.RecordMatchResult(p, 3, 1);
            LocalCareerProfile.RecordMatchResult(p, 2, 2);
            LocalCareerProfile.RecordMatchResult(p, 0, 1);
            p.AudioMuted = true;

            string json = LocalCareerProfile.Serialize(p);
            LocalCareerProfileData copy = LocalCareerProfile.Deserialize(json);

            Assert.AreEqual(3, copy.MatchesPlayed);
            Assert.AreEqual(1, copy.Wins);
            Assert.AreEqual(1, copy.Draws);
            Assert.AreEqual(1, copy.Losses);
            Assert.AreEqual(5, copy.GoalsFor);
            Assert.AreEqual(4, copy.GoalsAgainst);
            Assert.IsTrue(copy.AudioMuted);
        }
    }
}
