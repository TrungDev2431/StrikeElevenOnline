using System.Collections;
using NUnit.Framework;
using StrikeEleven.Ball;
using StrikeEleven.Core;
using StrikeEleven.Player;
using StrikeEleven.UI;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace StrikeEleven.Tests.PlayMode
{
    public class MatchLoopPlayModeTests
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
        public IEnumerator Match5v5Scene_LoadsAll10Players_Ball_Hud_AndZeroDefaultMaterials()
        {
            yield return LoadMatchScene();

            PlayerAgent[] agents = Object.FindObjectsByType<PlayerAgent>(FindObjectsSortMode.None);
            Assert.AreEqual(10, agents.Length, "Expected 5v5 (10 PlayerAgent instances).");

            Assert.IsNotNull(Object.FindFirstObjectByType<BallPhysics>(), "Missing BallPhysics.");
            Assert.IsNotNull(Object.FindFirstObjectByType<MatchManager>(), "Missing MatchManager.");
            Assert.IsNotNull(Object.FindFirstObjectByType<MatchHUD>(), "Missing MatchHUD.");
            Assert.IsNotNull(Object.FindFirstObjectByType<CinemachineCamera>(), "Missing CinemachineCamera.");
            Assert.IsNotNull(TMPro.TMP_Settings.defaultFontAsset, "Missing TMP default font asset (TMP Essentials not imported).");

            Renderer[] renderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            Assert.Greater(renderers.Length, 15);
            foreach (Renderer r in renderers)
            {
                if (r.sharedMaterial != null)
                {
                    Assert.AreNotEqual("Default-Material", r.sharedMaterial.name,
                        $"Renderer '{r.gameObject.name}' uses Default-Material.");
                }
            }

            foreach (GameObject go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            {
                MonoBehaviour[] mbs = go.GetComponents<MonoBehaviour>();
                foreach (MonoBehaviour mb in mbs)
                {
                    Assert.IsNotNull(mb, $"Missing script on GameObject '{go.name}'.");
                }
            }
        }

        [UnityTest]
        public IEnumerator GoalTrigger_DoubleReport_ScoresExactlyOnce()
        {
            yield return LoadMatchScene();

            MatchManager mm = Object.FindFirstObjectByType<MatchManager>();
            Assert.IsNotNull(mm);
            mm.ForcePlayingForImmediatePlay();
            yield return null;

            mm.ReportGoalScored(TeamSide.Home);
            mm.ReportGoalScored(TeamSide.Home);
            yield return null;

            Assert.AreEqual(1, mm.HomeScore);
            Assert.AreEqual(0, mm.AwayScore);
            Assert.AreEqual(MatchState.GoalCelebration, mm.State);
        }

        [UnityTest]
        public IEnumerator BallPhysics_KickImmunity_PreventsImmediateSelfRegrab()
        {
            yield return LoadMatchScene();

            MatchManager mm = Object.FindFirstObjectByType<MatchManager>();
            Assert.IsNotNull(mm);
            mm.ForcePlayingForImmediatePlay();

            PlayerAgent kicker = mm.HomeTeam.FindByRole(PlayerRole.Forward);
            Assert.IsNotNull(kicker);

            Vector3 startPos = kicker.transform.position + Vector3.right * 0.7f;
            mm.Ball.ResetTo(startPos);
            mm.Ball.SetOwner(kicker, 0f);
            mm.Ball.Kick(kicker, new Vector3(22f, 0.5f, 0f), Vector3.zero, KickType.GroundPass, 0.8f, null);

            float elapsed = 0f;
            while (elapsed < 0.14f)
            {
                elapsed += Time.fixedDeltaTime;
                yield return new WaitForFixedUpdate();
            }

            Assert.AreNotEqual(kicker, mm.Ball.CurrentOwner, "Kicker immediately reclaimed own kicked ball.");
            Assert.Greater(mm.Ball.Position.x, startPos.x + 1.0f, "Ball did not travel forward after kick.");
        }

        [UnityTest]
        public IEnumerator Goalkeeper_Catch_DistributesBallWithinTwoSeconds()
        {
            yield return LoadMatchScene();

            MatchManager mm = Object.FindFirstObjectByType<MatchManager>();
            Assert.IsNotNull(mm);
            mm.ForcePlayingForImmediatePlay();

            PlayerAgent gk = mm.HomeTeam.FindByRole(PlayerRole.Goalkeeper);
            Assert.IsNotNull(gk);

            mm.Ball.ResetTo(gk.transform.position + Vector3.right * 0.55f);
            mm.Ball.SetOwner(gk, 0.2f);
            yield return null;

            float elapsed = 0f;
            bool released = false;
            while (elapsed < 2.2f)
            {
                elapsed += Time.deltaTime;
                yield return null;
                if (mm.Ball.CurrentOwner != gk)
                {
                    released = true;
                    break;
                }
            }

            Assert.IsTrue(released, "Goalkeeper stayed stuck holding the ball past 2.2s.");
        }

        [UnityTest]
        public IEnumerator MatchManager_Rematch_ResetsScoresAndClock()
        {
            yield return LoadMatchScene();

            MatchManager mm = Object.FindFirstObjectByType<MatchManager>();
            Assert.IsNotNull(mm);
            mm.ForcePlayingForImmediatePlay();
            yield return null;

            mm.ReportGoalScored(TeamSide.Away);
            Assert.AreEqual(1, mm.AwayScore);

            mm.Rematch();
            yield return null;

            Assert.AreEqual(0, mm.HomeScore);
            Assert.AreEqual(0, mm.AwayScore);
            Assert.GreaterOrEqual(mm.TimeRemaining, 179f);
            Assert.AreEqual(MatchState.PreMatchCountdown, mm.State);
        }
    }
}
