using System.Collections;
using NUnit.Framework;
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
    }
}
