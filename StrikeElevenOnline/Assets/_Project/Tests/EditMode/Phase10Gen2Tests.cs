using System.Collections.Generic;
using NUnit.Framework;
using StrikeEleven.Ball;
using StrikeEleven.Config;
using StrikeEleven.Core;
using StrikeEleven.Networking;
using StrikeEleven.Player;
using StrikeEleven.UI;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace StrikeEleven.Tests.EditMode
{
    public class Phase10Gen2Tests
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

        private (PlayerAgent kicker, BallPhysics ball) CreateKickerAndBall(Vector3 ballOffset)
        {
            var ballGo = new GameObject("Ball_10");
            ballGo.transform.position = ballOffset;
            var ball = ballGo.AddComponent<BallPhysics>();
            ball.Configure(_ballCfg, _pitch, null, null);
            _created.Add(ballGo);

            var home = new StubTeam { Side = TeamSide.Home };
            var away = new StubTeam { Side = TeamSide.Away };
            var kGo = new GameObject("Kicker_10");
            kGo.transform.position = Vector3.zero;
            var kicker = kGo.AddComponent<PlayerAgent>();
            kicker.Initialize(TeamSide.Home, PlayerRole.Forward, home, away, ball, _pitch, _ballCfg, _stats, null, null, null, null);
            home.List.Add(kicker);
            _created.Add(kGo);
            return (kicker, ball);
        }

        [Test]
        public void KnockOn_PropelsBallForwardIndependentlyWithSpin()
        {
            var (kicker, ball) = CreateKickerAndBall(new Vector3(0.8f, 0.24f, 0f));
            ball.SetOwner(kicker, 0f);
            Assert.AreEqual(BallControlMode.TouchDribble, ball.ControlMode);

            ball.TriggerKnockOn(kicker, Vector3.right);
            Assert.IsTrue(ball.IsKnockOnActive);
            Assert.Greater(ball.Velocity.x, 10f);
            Assert.Greater(ball.Body.angularVelocity.sqrMagnitude, 1f);
        }

        [Test]
        public void ShootingSkills_FD_FasterThanNormal_ZD_SteersByAim_DD_StaysLow()
        {
            var (kicker, ball) = CreateKickerAndBall(new Vector3(0.75f, 0.24f, 0f));

            ball.SetOwner(kicker, 0f);
            Assert.IsTrue(kicker.Actions.ExecutePowerShot(Vector3.right, 0.85f));
            float normalSpeed = ball.Velocity.magnitude;

            ball.ResetTo(new Vector3(0.75f, 0.24f, 0f));
            ball.SetOwner(kicker, 0f);
            Assert.IsTrue(kicker.Actions.ExecutePowerDriveShot(Vector3.right, 0.85f));
            float fdSpeed = ball.Velocity.magnitude;
            Assert.AreEqual(KickType.PowerDriveFD, ball.LastKickType);
            Assert.Greater(fdSpeed, normalSpeed + 6f, "FD Power Drive must be noticeably faster than normal D shot.");

            ball.ResetTo(new Vector3(0.75f, 0.24f, 0f));
            ball.SetOwner(kicker, 0f);
            Assert.IsTrue(kicker.Actions.ExecuteLowDrivenShot(Vector3.right, 0.9f));
            Assert.AreEqual(KickType.LowDrivenDD, ball.LastKickType);
            Assert.LessOrEqual(ball.Velocity.y, 1.0f, "DD Low Driven shot must stay low along the turf.");

            ball.ResetTo(new Vector3(0.75f, 0.24f, 0f));
            ball.SetOwner(kicker, 0f);
            Assert.IsTrue(kicker.Actions.ExecuteFinesseShot(new Vector3(1f, 0f, -0.8f), 0.75f));
            float spinLeftCorner = ball.Body.angularVelocity.y;

            ball.ResetTo(new Vector3(0.75f, 0.24f, 0f));
            ball.SetOwner(kicker, 0f);
            Assert.IsTrue(kicker.Actions.ExecuteFinesseShot(new Vector3(1f, 0f, 0.8f), 0.75f));
            float spinRightCorner = ball.Body.angularVelocity.y;

            Assert.Less(spinLeftCorner * spinRightCorner, 0f, "ZD Finesse spin must flip direction based on aimed corner.");
        }

        [Test]
        public void OneTouchBuffer_ExecutesWhenLooseBallInStrikingRange()
        {
            var (kicker, ball) = CreateKickerAndBall(new Vector3(1.1f, 0.24f, 0f));
            var brainGo = new GameObject("Brain_10");
            var brain = brainGo.AddComponent<PlayerInputBrain>();
            _created.Add(brainGo);
            kicker.SetBrain(brain);

            Assert.IsFalse(kicker.HasBall);
            Assert.IsTrue(kicker.Actions.CanStrikeBall, "Loose ball at 1.1m should allow 1-touch strike.");
            brain.TriggerBufferedActionForTest(PlayerInputBrain.ChargeAction.PowerDriveShot, 0.8f, Vector3.right);
            Assert.AreEqual(KickType.PowerDriveFD, ball.LastKickType);
            Assert.Greater(ball.Velocity.x, 25f);
        }

        [Test]
        public void ProceduralSfxFactory_GeneratesAll11ValidClips()
        {
            AudioClip[] clips =
            {
                ProceduralSfxFactory.CreateWhistleClip(),
                ProceduralSfxFactory.CreateKickClip(),
                ProceduralSfxFactory.CreateFinesseWhooshClip(),
                ProceduralSfxFactory.CreateTackleSlideClip(),
                ProceduralSfxFactory.CreatePostClangClip(),
                ProceduralSfxFactory.CreateGoalCheerClip(),
                ProceduralSfxFactory.CreateCountdownBeepClip(),
                ProceduralSfxFactory.CreateCrowdAmbienceLoopClip(),
                ProceduralSfxFactory.CreateUiClickClip(),
                ProceduralSfxFactory.CreatePowerShotBoomClip(),
                ProceduralSfxFactory.CreateVictoryFanfareClip()
            };

            foreach (AudioClip clip in clips)
            {
                Assert.IsNotNull(clip);
                _created.Add(clip);
                Assert.Greater(clip.samples, 0);
                float[] data = new float[clip.samples];
                Assert.IsTrue(clip.GetData(data, 0));
                float peak = 0f;
                for (int i = 0; i < data.Length; i++) peak = Mathf.Max(peak, Mathf.Abs(data[i]));
                Assert.Greater(peak, 0.01f, $"Clip {clip.name} appears silent.");
            }
        }

        [Test]
        public void VietnameseStrings_AndTrophiesWonProfile_AreValid()
        {
            Assert.IsTrue(VietnameseStrings.FullVietnameseCharset.Contains("Ơ"));
            Assert.IsTrue(VietnameseStrings.FullVietnameseCharset.Contains("Ư"));
            Assert.IsTrue(VietnameseStrings.FullVietnameseCharset.Contains("Đ"));
            Assert.IsTrue(VietnameseStrings.FullVietnameseCharset.Contains("Ệ"));
            VietnameseStrings.GetGuideColumns(false, out string c1, out string c2, out string c3);
            Assert.IsTrue(c3.Contains("FD") && c3.Contains("ZD"));

            var p = new LocalCareerProfileData();
            LocalCareerProfile.RecordMatchResult(p, 2, 0);
            Assert.AreEqual(1, p.TrophiesWon);
            var copy = LocalCareerProfile.Deserialize(LocalCareerProfile.Serialize(p));
            Assert.AreEqual(1, copy.TrophiesWon);
        }

        [Test]
        public void NetworkPlayerInput_RoundTripsPowerDriveFlag()
        {
            var src = new NetworkPlayerInput
            {
                Move = Vector2.right,
                ReleasedAction = (byte)PlayerInputBrain.ChargeAction.PowerDriveShot,
                ReleasedPower01 = 0.9f
            };
            src.SetFlag(NetworkPlayerInput.FlagPowerShotHeld, true);

            using var writer = new FastBufferWriter(128, Allocator.Temp);
            writer.WriteValueSafe(src);
            using var reader = new FastBufferReader(writer, Allocator.Temp);
            reader.ReadValueSafe(out NetworkPlayerInput dst);

            Assert.IsTrue(dst.PowerShotHeld);
            Assert.AreEqual((byte)PlayerInputBrain.ChargeAction.PowerDriveShot, dst.ReleasedAction);
        }

        [Test]
        public void VietnameseStrings_OnlineStatusesAndTwoLineHints_AreLocalized()
        {
            Assert.IsFalse(VietnameseStrings.FullVietnameseCharset.Contains("↔"), "Unused glyph should be removed from charset.");
            Assert.IsTrue(VietnameseStrings.FormatOnlineHosting(7777).Contains("7777"));
            Assert.IsTrue(VietnameseStrings.FormatOnlineHosting(7777).Contains("phòng"));
            Assert.IsTrue(VietnameseStrings.FormatOnlineConnecting("127.0.0.1", 7777).Contains("127.0.0.1:7777"));
            Assert.IsTrue(VietnameseStrings.FormatOnlineConnectFailed("127.0.0.1", 7777).Contains("Không thể"));
            Assert.IsTrue(VietnameseStrings.OnlineDisconnected.Contains("ngắt kết nối"));
            Assert.IsTrue(VietnameseStrings.OnlineMissingTransport.Contains("Thiếu"));
            Assert.IsTrue(VietnameseStrings.OnlineHostFailed.Contains("Không thể"));

            foreach (bool useWasd in new[] { false, true })
            {
                foreach (var state in new[] { (false, false), (true, false), (true, true) })
                {
                    string hint = VietnameseStrings.GetContextualHint(state.Item1, state.Item2, useWasd);
                    string[] lines = hint.Split('\n');
                    Assert.AreEqual(2, lines.Length, $"Expected balanced 2-line hint for wasd={useWasd}, state={state}: '{hint}'");
                    Assert.IsTrue(lines[0].Length > 10 && lines[1].Length > 10);
                }
            }
        }

        [Test]
        public void NeutralKickoffPass_FindsTeammateBehindForward_AndLaunchesBallFreely()
        {
            var ballGo = new GameObject("Ball_KickoffPass");
            ballGo.transform.position = new Vector3(-0.9f, 0.24f, 0f);
            var ball = ballGo.AddComponent<BallPhysics>();
            ball.Configure(_ballCfg, _pitch, null, null);
            _created.Add(ballGo);

            var home = new StubTeam { Side = TeamSide.Home };
            var away = new StubTeam { Side = TeamSide.Away };

            var fwdGo = new GameObject("Home_Fwd");
            fwdGo.transform.position = new Vector3(-1.6f, 0f, 0f);
            fwdGo.transform.rotation = Quaternion.LookRotation(Vector3.right, Vector3.up);
            var fwd = fwdGo.AddComponent<PlayerAgent>();
            fwd.Initialize(TeamSide.Home, PlayerRole.Forward, home, away, ball, _pitch, _ballCfg, _stats, null, null, null, null);
            _created.Add(fwdGo);

            var midGo = new GameObject("Home_MidL");
            midGo.transform.position = new Vector3(-6.5f, 0f, 7.2f);
            var mid = midGo.AddComponent<PlayerAgent>();
            mid.Initialize(TeamSide.Home, PlayerRole.MidfielderLeft, home, away, ball, _pitch, _ballCfg, _stats, null, null, null, null);
            _created.Add(midGo);

            home.List.Add(fwd);
            home.List.Add(mid);
            ball.SetOwner(fwd, 0f);

            bool passed = fwd.Actions.ExecuteGroundPass(Vector3.right, 0.5f, hasExplicitAim: false);
            Assert.IsTrue(passed, "Kickoff neutral pass must find teammate behind forward.");
            Assert.IsNull(ball.CurrentOwner, "Ball must immediately detach on pass.");
            Assert.AreEqual(BallControlMode.FreeBall, ball.ControlMode);
            Assert.AreEqual(mid, ball.IntendedReceiver);
            Assert.GreaterOrEqual(ball.Velocity.magnitude, 12f);
            Assert.Less(ball.Velocity.x, 0f, "Ball must launch backward toward Home_MidL.");
        }

        [Test]
        public void InputProfiles_LocalP1AndP2_HaveZeroKeyOverlap_AndPreserve1PPresets()
        {
            var go1 = new GameObject("P1Brain");
            var go2 = new GameObject("P2Brain");
            var p1 = go1.AddComponent<PlayerInputBrain>();
            var p2 = go2.AddComponent<PlayerInputBrain>();
            _created.Add(go1);
            _created.Add(go2);

            p1.SetInputProfile(PlayerInputBrain.InputProfile.LocalP1Wasd);
            p2.SetInputProfile(PlayerInputBrain.InputProfile.LocalP2Arrows);

            HashSet<string> p1Paths = CollectGameplayBindingPaths(p1.ActionMap);
            HashSet<string> p2Paths = CollectGameplayBindingPaths(p2.ActionMap);

            Assert.IsTrue(p1Paths.Contains("<Keyboard>/w"));
            Assert.IsTrue(p1Paths.Contains("<Keyboard>/a"));
            Assert.IsTrue(p1Paths.Contains("<Keyboard>/s"));
            Assert.IsTrue(p1Paths.Contains("<Keyboard>/d"));
            Assert.IsTrue(p1Paths.Contains("<Keyboard>/f"));
            Assert.IsTrue(p1Paths.Contains("<Keyboard>/g"));

            Assert.IsTrue(p2Paths.Contains("<Keyboard>/upArrow"));
            Assert.IsTrue(p2Paths.Contains("<Keyboard>/downArrow"));
            Assert.IsTrue(p2Paths.Contains("<Keyboard>/leftArrow"));
            Assert.IsTrue(p2Paths.Contains("<Keyboard>/rightArrow"));
            Assert.IsTrue(p2Paths.Contains("<Keyboard>/j"));
            Assert.IsTrue(p2Paths.Contains("<Keyboard>/k"));

            p1Paths.IntersectWith(p2Paths);
            Assert.AreEqual(0, p1Paths.Count,
                $"Local P1 and P2 share conflicting bindings: {string.Join(", ", p1Paths)}");
        }

        private static HashSet<string> CollectGameplayBindingPaths(InputActionMap map)
        {
            var set = new HashSet<string>();
            if (map == null) return set;
            foreach (InputAction action in map.actions)
            {
                if (action.name == "Pause" || action.name == "SkipReplay") continue;
                foreach (InputBinding binding in action.bindings)
                {
                    if (binding.isComposite) continue;
                    if (!string.IsNullOrEmpty(binding.effectivePath))
                    {
                        set.Add(binding.effectivePath);
                    }
                }
            }
            return set;
        }

        [Test]
        public void GroundPass_AimsStrictlyTowardTeammateInArrowDirection_AndDetachesWithLowTurfRoll()
        {
            var ballGo = new GameObject("Ball_StrictPass");
            Vector3 startBallPos = new Vector3(0.5f, 0.24f, 0f);
            ballGo.transform.position = startBallPos;
            var ball = ballGo.AddComponent<BallPhysics>();
            ball.Configure(_ballCfg, _pitch, null, null);
            _created.Add(ballGo);

            var home = new StubTeam { Side = TeamSide.Home };
            var away = new StubTeam { Side = TeamSide.Away };

            PlayerAgent Make(string name, PlayerRole role, Vector3 pos)
            {
                var go = new GameObject(name);
                go.transform.position = pos;
                var ag = go.AddComponent<PlayerAgent>();
                ag.Initialize(TeamSide.Home, role, home, away, ball, _pitch, _ballCfg, _stats, null, null, null, null);
                home.List.Add(ag);
                _created.Add(go);
                return ag;
            }

            PlayerAgent passer = Make("Passer", PlayerRole.Forward, Vector3.zero);
            PlayerAgent mateUpRight = Make("MateUpRight", PlayerRole.MidfielderLeft, new Vector3(8f, 0f, 8f));
            Make("MateDownRight", PlayerRole.MidfielderRight, new Vector3(8f, 0f, -8f));
            Make("MateBack", PlayerRole.Defender, new Vector3(-8f, 0f, 0f));

            ball.SetOwner(passer, 0f);
            Assert.IsTrue(passer.Actions.ExecuteGroundPass(new Vector3(0.7f, 0f, 0.7f), 0.5f, hasExplicitAim: true));
            Assert.IsNull(ball.CurrentOwner);
            Assert.AreEqual(BallControlMode.FreeBall, ball.ControlMode);
            Assert.AreEqual(mateUpRight, ball.IntendedReceiver);
            Assert.LessOrEqual(ball.Velocity.y, 0.25f, "Ground pass must roll low along the turf.");

            Vector3 expectedDir = mateUpRight.transform.position - startBallPos;
            expectedDir.y = 0f;
            Vector3 flatVel = new Vector3(ball.Velocity.x, 0f, ball.Velocity.z);
            Assert.Greater(Vector3.Dot(flatVel.normalized, expectedDir.normalized), 0.96f);
        }

        [Test]
        public void VietnameseStrings_Local2PGuideAndHints_AreLocalizedAndTwoLines()
        {
            string hint2P = VietnameseStrings.GetLocalTwoPlayerHint();
            Assert.AreEqual(2, hint2P.Split('\n').Length);
            Assert.IsTrue(hint2P.Contains("WASD") && hint2P.Contains("Mũi tên") && hint2P.Contains("P1") && hint2P.Contains("P2"));

            VietnameseStrings.GetGuideColumns(false, true, out string c1, out string c2, out string c3);
            Assert.IsTrue(c1.Contains("P1") && c1.Contains("WASD"));
            Assert.IsTrue(c2.Contains("P2") && c2.Contains("Mũi tên"));
            Assert.IsTrue(c3.Contains("FD") && c3.Contains("ZD"));

            string offBall1P = VietnameseStrings.GetContextualHint(false, false, false);
            Assert.IsTrue(offBall1P.Contains("S") && offBall1P.Contains("Đổi người"));
        }
    }
}
