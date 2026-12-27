using System.Collections;
using NUnit.Framework;
using StrikeEleven.Ball;
using StrikeEleven.Core;
using StrikeEleven.Player;
using StrikeEleven.UI;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace StrikeEleven.Tests.PlayMode
{
    public class Phase10PlayModeTests
    {
        private const string SceneName = "Match5v5";

        private static IEnumerator LoadMatchScene()
        {
            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            yield return null;
            yield return null;
            Time.timeScale = 1f;
        }

        [UnityTest]
        public IEnumerator All10Players_Have14JointKneeAndElbowPivots()
        {
            yield return LoadMatchScene();

            ArticulatedPlayerAnimator[] animators = Object.FindObjectsByType<ArticulatedPlayerAnimator>(FindObjectsSortMode.None);
            Assert.AreEqual(10, animators.Length);
            foreach (var anim in animators)
            {
                Assert.IsNotNull(anim.LeftKneePivot, $"Missing LeftKneePivot on {anim.name}");
                Assert.IsNotNull(anim.RightKneePivot, $"Missing RightKneePivot on {anim.name}");
                Assert.IsNotNull(anim.LeftElbowPivot, $"Missing LeftElbowPivot on {anim.name}");
                Assert.IsNotNull(anim.RightElbowPivot, $"Missing RightElbowPivot on {anim.name}");
            }
        }

        [UnityTest]
        public IEnumerator CrowdCelebrator_HasAtLeast200GpuInstancedHumanoidSpectators()
        {
            yield return LoadMatchScene();

            CrowdCelebrator crowd = Object.FindFirstObjectByType<CrowdCelebrator>();
            Assert.IsNotNull(crowd);
            Assert.GreaterOrEqual(crowd.SpectatorCount, 200, "Expected dense 3D humanoid crowd (>= 200 fans).");
            crowd.SetMode(CrowdMode.GoalWave);
            Assert.AreEqual(CrowdMode.GoalWave, crowd.Mode);
            crowd.SetMode(CrowdMode.Championship);
            Assert.AreEqual(CrowdMode.Championship, crowd.Mode);
        }

        [UnityTest]
        public IEnumerator VietnameseFontAndControlsGuide_AreLoadedAndFunctional()
        {
            yield return LoadMatchScene();

            MatchHUD hud = Object.FindFirstObjectByType<MatchHUD>();
            Assert.IsNotNull(hud);
            Assert.IsNotNull(hud.GuidePanel, "Missing ControlsGuidePanel.");
            Assert.IsFalse(hud.GuidePanel.activeSelf);

            hud.ShowGuidePanel();
            Assert.IsTrue(hud.GuidePanel.activeSelf);
            hud.HideGuidePanel();
            Assert.IsFalse(hud.GuidePanel.activeSelf);

            TextMeshProUGUI scoreLabel = GameObject.Find("MatchHUD_Canvas")?.transform
                .Find("GameplayHudRoot/TopScoreboard/ScoreText")?.GetComponent<TextMeshProUGUI>();
            Assert.IsNotNull(scoreLabel);
            Assert.IsNotNull(scoreLabel.font);
            foreach (char ch in new[] { 'Ă', 'Â', 'Đ', 'Ê', 'Ô', 'Ơ', 'Ư', 'Ắ', 'Ệ', 'Ộ', 'Ợ', 'Ự' })
            {
                Assert.IsTrue(scoreLabel.font.HasCharacter(ch, true, true),
                    $"Vietnamese font '{scoreLabel.font.name}' is missing glyph '{ch}'.");
            }
        }

        [UnityTest]
        public IEnumerator MatchManager_DecisiveWin_TriggersTrophyCeremonyAndRecordsTrophy()
        {
            yield return LoadMatchScene();

            MatchManager mm = Object.FindFirstObjectByType<MatchManager>();
            Assert.IsNotNull(mm);
            Assert.IsNotNull(mm.TrophyCeremony, "Missing TrophyCeremonyController.");

            int prevTrophies = mm.CareerProfile != null ? mm.CareerProfile.TrophiesWon : 0;
            mm.ForcePlayingForImmediatePlay();
            yield return null;

            mm.SetScoreForTest(2, 1);
            mm.FinishMatch();
            yield return null;

            Assert.AreEqual(MatchState.TrophyCeremony, mm.State);
            Assert.IsTrue(mm.TrophyCeremony.IsActive);
            Assert.IsTrue(mm.TrophyCeremony.PodiumRoot.activeSelf);
            Assert.IsTrue(mm.TrophyCeremony.TrophyTransform.gameObject.activeSelf);
            Assert.AreEqual(CrowdMode.Championship, Object.FindFirstObjectByType<CrowdCelebrator>().Mode);
            if (mm.CareerProfile != null)
            {
                Assert.AreEqual(prevTrophies + 1, mm.CareerProfile.TrophiesWon);
            }

            // Cleanup back to menu
            mm.OpenMainMenu();
            yield return null;
            Assert.IsFalse(mm.TrophyCeremony.PodiumRoot.activeSelf);
        }

        [UnityTest]
        public IEnumerator All10Players_HaveHumanScaleWorldRendererBounds()
        {
            yield return LoadMatchScene();

            PlayerAgent[] agents = Object.FindObjectsByType<PlayerAgent>(FindObjectsSortMode.None);
            Assert.AreEqual(10, agents.Length, "Expected exactly 10 players in Match5v5.");

            foreach (PlayerAgent agent in agents)
            {
                MeshRenderer[] renderers = agent.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
                bool hasBounds = false;
                Bounds combined = default;
                int bodyRendererCount = 0;

                foreach (MeshRenderer mr in renderers)
                {
                    if (mr.name == "ActiveRing" || mr.name == "RunBadge") continue;
                    bodyRendererCount++;
                    if (!hasBounds)
                    {
                        combined = mr.bounds;
                        hasBounds = true;
                    }
                    else
                    {
                        combined.Encapsulate(mr.bounds);
                    }
                }

                Assert.GreaterOrEqual(bodyRendererCount, 8, $"Expected >= 8 articulated body MeshRenderers on {agent.name}.");
                Assert.IsTrue(hasBounds, $"No body bounds found on {agent.name}.");
                Assert.GreaterOrEqual(combined.size.y, 1.55f, $"Player {agent.name} height too small: {combined.size.y:F3}m.");
                Assert.LessOrEqual(combined.size.y, 2.15f, $"Player {agent.name} height too tall: {combined.size.y:F3}m.");
                float horizMax = Mathf.Max(combined.size.x, combined.size.z);
                float horizMin = Mathf.Min(combined.size.x, combined.size.z);
                Assert.GreaterOrEqual(horizMax, 0.45f, $"Player {agent.name} shoulder width too small: {horizMax:F3}m.");
                Assert.GreaterOrEqual(horizMin, 0.24f, $"Player {agent.name} depth too small: {horizMin:F3}m.");
                Assert.GreaterOrEqual(combined.min.y, -0.08f, $"Player {agent.name} boots sunk below pitch: min.y={combined.min.y:F3}m.");
                Assert.LessOrEqual(combined.min.y, 0.12f, $"Player {agent.name} floating above pitch: min.y={combined.min.y:F3}m.");
            }
        }

        [UnityTest]
        public IEnumerator Spectators_AndTrophyCeremonyMeshes_HaveRealMeterWorldBounds()
        {
            yield return LoadMatchScene();

            GameObject stadium = GameObject.Find("Stadium_Arena");
            Assert.IsNotNull(stadium, "Missing Stadium_Arena.");

            int validFanCount = 0;
            foreach (MeshRenderer mr in stadium.GetComponentsInChildren<MeshRenderer>(includeInactive: true))
            {
                if (!mr.name.StartsWith("Fan_")) continue;
                Assert.IsTrue(mr.gameObject.activeInHierarchy, $"Spectator {mr.name} is inactive.");
                Assert.GreaterOrEqual(mr.bounds.size.y, 0.95f, $"Spectator {mr.name} too short: {mr.bounds.size.y:F3}m.");
                Assert.LessOrEqual(mr.bounds.size.y, 2.10f, $"Spectator {mr.name} too tall: {mr.bounds.size.y:F3}m.");
                validFanCount++;
            }
            Assert.GreaterOrEqual(validFanCount, 200, $"Expected >= 200 active 3D humanoid MeshRenderer fans, got {validFanCount}.");

            MatchManager mm = Object.FindFirstObjectByType<MatchManager>();
            Assert.IsNotNull(mm);
            mm.ForcePlayingForImmediatePlay();
            yield return null;
            mm.SetScoreForTest(2, 0);
            mm.FinishMatch();
            yield return null;

            MeshRenderer podiumMr = mm.TrophyCeremony.PodiumRoot.GetComponentInChildren<MeshRenderer>(includeInactive: false);
            Assert.IsNotNull(podiumMr, "Missing active ChampionPodium MeshRenderer.");
            Assert.GreaterOrEqual(podiumMr.bounds.size.x, 4.5f, $"Podium width too small: {podiumMr.bounds.size.x:F3}m.");
            Assert.LessOrEqual(podiumMr.bounds.size.x, 7.5f, $"Podium width too large: {podiumMr.bounds.size.x:F3}m.");
            Assert.GreaterOrEqual(podiumMr.bounds.size.y, 2.5f, $"Podium height too small: {podiumMr.bounds.size.y:F3}m.");
            Assert.LessOrEqual(podiumMr.bounds.size.y, 4.5f, $"Podium height too large: {podiumMr.bounds.size.y:F3}m.");

            MeshRenderer trophyMr = mm.TrophyCeremony.TrophyTransform.GetComponentInChildren<MeshRenderer>(includeInactive: false);
            Assert.IsNotNull(trophyMr, "Missing active ChampionshipTrophy MeshRenderer.");
            Assert.GreaterOrEqual(trophyMr.bounds.size.y, 0.45f, $"Trophy height too small: {trophyMr.bounds.size.y:F3}m.");
            Assert.LessOrEqual(trophyMr.bounds.size.y, 0.85f, $"Trophy height too large: {trophyMr.bounds.size.y:F3}m.");

            mm.OpenMainMenu();
            yield return null;
        }

        [UnityTest]
        public IEnumerator FreeBall_SeparatesFromPlayer_WhenRunningAway_AndNeverSticks()
        {
            yield return LoadMatchScene();

            MatchManager mm = Object.FindFirstObjectByType<MatchManager>();
            Assert.IsNotNull(mm);
            mm.ForcePlayingForImmediatePlay();
            yield return new WaitForFixedUpdate();

            PlayerAgent fwd = mm.HomeTeam.FindByRole(PlayerRole.Forward);
            Assert.IsNotNull(fwd);
            BallPhysics ball = mm.Ball;
            Assert.IsNotNull(ball);

            // Isolate ball & Home_Forward in open pitch (disable AI team stealing the loose ball during test)
            mm.AwayTeam.SetMatchPlayable(false);
            fwd.SetBrain(null);
            ball.ResetTo(new Vector3(0f, 0.24f, 0f));
            fwd.Motor.ResetMotor(new Vector3(-0.75f, 0f, 0f), Quaternion.LookRotation(Vector3.right, Vector3.up));
            ball.SetOwner(fwd, 0f);
            Assert.AreEqual(fwd, ball.CurrentOwner);

            // Sprint away in -X direction (away from the ball!) for ~0.55s of real PhysX ticks
            float elapsed = 0f;
            while (elapsed < 0.55f)
            {
                fwd.Motor.SetMoveInput(Vector3.left, sprint: true, hasBall: ball.CurrentOwner == fwd);
                yield return new WaitForFixedUpdate();
                elapsed += Time.fixedDeltaTime;
            }

            float dist = Vector3.Distance(
                new Vector3(fwd.transform.position.x, 0f, fwd.transform.position.z),
                new Vector3(ball.Position.x, 0f, ball.Position.z));
            Assert.IsNull(ball.CurrentOwner, "Running away from ball must release ownership cleanly.");
            Assert.AreEqual(BallControlMode.FreeBall, ball.ControlMode);
            Assert.Greater(dist, 2.5f, $"Expected player to walk free from ball (> 2.5m), got {dist:F2}m.");

            mm.OpenMainMenu();
            yield return null;
        }

        [UnityTest]
        public IEnumerator BackwardPass_ClearsKickerOwnCapsule_AndTravelsCleanly()
        {
            yield return LoadMatchScene();

            MatchManager mm = Object.FindFirstObjectByType<MatchManager>();
            Assert.IsNotNull(mm);
            mm.ForcePlayingForImmediatePlay();
            yield return new WaitForFixedUpdate();

            mm.AwayTeam.SetMatchPlayable(false);
            PlayerAgent fwd = mm.HomeTeam.FindByRole(PlayerRole.Forward);
            fwd.SetBrain(null);
            BallPhysics ball = mm.Ball;
            Assert.IsNotNull(fwd);
            Assert.IsNotNull(ball);

            // Place ball 0.75m IN FRONT of kicker (+X), then pass 180 deg backward (-X) right across kicker's capsule!
            float kickerX = -1.6f;
            fwd.Motor.ResetMotor(new Vector3(kickerX, 0f, 0f), Quaternion.LookRotation(Vector3.right, Vector3.up));
            ball.ResetTo(new Vector3(kickerX + 0.75f, 0.24f, 0f));
            ball.SetOwner(fwd, 0f);
            Physics.SyncTransforms();

            ball.Kick(fwd, new Vector3(-18f, 0.35f, 0f), Vector3.zero, KickType.GroundPass, 0.7f, null);

            float elapsed = 0f;
            while (elapsed < 0.38f)
            {
                fwd.Motor.SetMoveInput(Vector3.zero, sprint: false, hasBall: false);
                yield return new WaitForFixedUpdate();
                elapsed += Time.fixedDeltaTime;
            }

            Assert.AreNotEqual(fwd, ball.CurrentOwner, "Backward-passed ball must NOT bounce back and stick to kicker.");
            Assert.Less(ball.Position.x, kickerX - 2.8f,
                $"Expected backward pass to clear kicker capsule and travel < {kickerX - 2.8f:F2}, got x={ball.Position.x:F2}.");

            mm.OpenMainMenu();
            yield return null;
        }

        [UnityTest]
        public IEnumerator ShotVfx_BurstShockwavePassRingAndCallout_AreWiredAndTriggerOnFD()
        {
            yield return LoadMatchScene();

            MatchManager mm = Object.FindFirstObjectByType<MatchManager>();
            MatchHUD hud = Object.FindFirstObjectByType<MatchHUD>();
            Assert.IsNotNull(mm);
            Assert.IsNotNull(hud);
            Assert.IsNotNull(mm.KickImpactBurst, "Missing KickImpactBurst ParticleSystem.");
            Assert.IsNotNull(mm.KickShockwaveRing, "Missing KickShockwaveRing.");
            Assert.IsNotNull(mm.PassTargetRing, "Missing PassTargetRing.");
            Assert.IsNotNull(hud.ShotCalloutText, "Missing ShotCalloutText.");

            mm.ForcePlayingForImmediatePlay();
            yield return null;

            PlayerAgent fwd = mm.HomeTeam.FindByRole(PlayerRole.Forward);
            mm.Ball.ResetTo(fwd.transform.position + fwd.transform.forward * 0.7f + Vector3.up * 0.24f);
            mm.Ball.SetOwner(fwd, 0f);
            Assert.IsTrue(fwd.Actions.ExecutePowerDriveShot(Vector3.right, 0.85f));
            yield return null;

            Assert.IsTrue(mm.KickShockwaveRing.gameObject.activeSelf, "KickShockwaveRing should activate on FD shot.");
            Assert.IsTrue(hud.ShotCalloutText.gameObject.activeSelf, "ShotCalloutText should appear on FD shot.");
            Assert.AreEqual(VietnameseStrings.CalloutPowerDrive, hud.ShotCalloutText.text);

            mm.Ball.ResetTo(fwd.transform.position + fwd.transform.forward * 0.7f + Vector3.up * 0.24f);
            mm.Ball.SetOwner(fwd, 0f);
            Assert.IsTrue(fwd.Actions.ExecuteFinesseShot(new Vector3(1f, 0f, 0.6f), 0.8f));
            yield return null;
            Assert.AreEqual(VietnameseStrings.CalloutFinesse, hud.ShotCalloutText.text);

            mm.OpenMainMenu();
            yield return null;
        }
    }
}
