using System.Collections;
using NUnit.Framework;
using StrikeEleven.Core;
using StrikeEleven.Networking;
using StrikeEleven.Player;
using StrikeEleven.UI;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace StrikeEleven.Tests.PlayMode
{
    public class Phase6PlayModeTests
    {
        private const string SceneName = "Match5v5";

        private static IEnumerator LoadMatchScene()
        {
            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            yield return null;
            yield return null;
            Time.timeScale = 1f;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.timeScale = 1f;
            NetworkManager[] managers = Object.FindObjectsByType<NetworkManager>(FindObjectsSortMode.None);
            foreach (NetworkManager nm in managers)
            {
                if (nm != null && nm.IsListening) nm.Shutdown();
            }
            yield return null;
            managers = Object.FindObjectsByType<NetworkManager>(FindObjectsSortMode.None);
            foreach (NetworkManager nm in managers)
            {
                if (nm != null) Object.Destroy(nm.gameObject);
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator StadiumAndArticulatedPlayers_All10HaveLimbsAndZeroDefaultMaterials()
        {
            yield return LoadMatchScene();

            Assert.IsNotNull(Object.FindFirstObjectByType<CrowdCelebrator>(), "Missing CrowdCelebrator.");
            Assert.IsNotNull(Object.FindFirstObjectByType<GoalReplayRecorder>(), "Missing GoalReplayRecorder.");
            Assert.IsNotNull(Object.FindFirstObjectByType<MatchRadarHUD>(FindObjectsInactive.Include), "Missing MatchRadarHUD.");

            ArticulatedPlayerAnimator[] animators = Object.FindObjectsByType<ArticulatedPlayerAnimator>(FindObjectsSortMode.None);
            Assert.AreEqual(10, animators.Length, "Expected 10 articulated players.");
            foreach (ArticulatedPlayerAnimator anim in animators)
            {
                Assert.IsNotNull(anim.transform.Find("VisualRoot/TorsoPivot"), $"Missing TorsoPivot on {anim.name}");
                Assert.IsNotNull(anim.transform.Find("VisualRoot/TorsoPivot/HeadPivot"), $"Missing HeadPivot on {anim.name}");
                Assert.IsNotNull(anim.transform.Find("VisualRoot/TorsoPivot/LeftArmPivot"), $"Missing LeftArmPivot on {anim.name}");
                Assert.IsNotNull(anim.transform.Find("VisualRoot/TorsoPivot/RightArmPivot"), $"Missing RightArmPivot on {anim.name}");
                Assert.IsNotNull(anim.transform.Find("VisualRoot/LeftLegPivot"), $"Missing LeftLegPivot on {anim.name}");
                Assert.IsNotNull(anim.transform.Find("VisualRoot/RightLegPivot"), $"Missing RightLegPivot on {anim.name}");
            }

            Renderer[] renderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            Assert.Greater(renderers.Length, 100, "Expected stadium + articulated player renderers.");
            foreach (Renderer r in renderers)
            {
                if (r.sharedMaterial != null)
                {
                    Assert.AreNotEqual("Default-Material", r.sharedMaterial.name,
                        $"Renderer '{r.gameObject.name}' uses Default-Material.");
                }
            }
        }

        [UnityTest]
        public IEnumerator RadarAndTitleShell_AreWiredAndRespondToPauseResume()
        {
            yield return LoadMatchScene();

            MatchManager mm = Object.FindFirstObjectByType<MatchManager>();
            MatchHUD hud = Object.FindFirstObjectByType<MatchHUD>();
            Assert.IsNotNull(mm);
            Assert.IsNotNull(hud);

            Assert.IsTrue(mm.IsAtTitleMenu, "Expected Match5v5 to open at Title Menu.");
            Assert.IsTrue(hud.TitlePanel != null && hud.TitlePanel.activeSelf, "Expected TitlePanel active on load.");
            Assert.IsNotNull(hud.HostButton, "Missing HostButton.");
            Assert.IsNotNull(hud.JoinButton, "Missing JoinButton.");
            Assert.IsNotNull(hud.JoinAddressInput, "Missing JoinAddressInput.");

            mm.StartNewMatch();
            yield return null;
            Assert.IsFalse(mm.IsAtTitleMenu);
            Assert.IsFalse(hud.TitlePanel.activeSelf);

            mm.SetPaused(true);
            Assert.IsTrue(mm.IsPaused);
            Assert.AreEqual(0f, Time.timeScale, 0.001f);
            Assert.IsTrue(hud.PausePanel.activeSelf);

            mm.SetPaused(false);
            Assert.IsFalse(mm.IsPaused);
            Assert.AreEqual(1f, Time.timeScale, 0.001f);
            Assert.IsFalse(hud.PausePanel.activeSelf);
        }

        [UnityTest]
        public IEnumerator NgoHostMode_SpawnsBridgeAndReplicatesGoalScore()
        {
            yield return LoadMatchScene();

            NetworkManager nm = Object.FindFirstObjectByType<NetworkManager>();
            NetworkMatchBridge bridge = Object.FindFirstObjectByType<NetworkMatchBridge>();
            MatchManager mm = Object.FindFirstObjectByType<MatchManager>();
            Assert.IsNotNull(nm, "Missing NetworkManager in Match5v5 scene.");
            Assert.IsNotNull(bridge, "Missing NetworkMatchBridge in Match5v5 scene.");
            Assert.IsNotNull(mm, "Missing MatchManager in Match5v5 scene.");

            bool started = nm.StartHost();
            Assert.IsTrue(started, "NetworkManager.StartHost() failed.");

            float elapsed = 0f;
            while (!bridge.IsSpawned && elapsed < 2.0f)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            Assert.IsTrue(bridge.IsSpawned, "NetworkMatchBridge failed to spawn in Host mode.");

            mm.ForcePlayingForImmediatePlay();
            yield return null;

            mm.ReportGoalScored(TeamSide.Home);
            yield return null;
            yield return null;

            Assert.AreEqual(1, bridge.HomeScore.Value, "Goal score did not replicate into NetworkVariable HomeScore.");
            Assert.AreEqual(0, bridge.AwayScore.Value);

            nm.Shutdown();
            yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator FinalPolish_RunInBackgroundAudioAndControlsToggle_AreConfigured()
        {
            yield return LoadMatchScene();

            Assert.IsTrue(Application.runInBackground, "Expected runInBackground=true for dual-window 1v1 testing.");

            MatchManager mm = Object.FindFirstObjectByType<MatchManager>();
            Assert.IsNotNull(mm);

            AudioSource[] sources = mm.GetComponentsInChildren<AudioSource>(includeInactive: true);
            Assert.GreaterOrEqual(sources.Length, 2, "Expected SFX AudioSource + looping Crowd AudioSource.");

            MatchHUD hud = Object.FindFirstObjectByType<MatchHUD>();
            Assert.IsNotNull(hud);
            Transform hudRoot = hud.GameplayHudRoot != null ? hud.GameplayHudRoot.transform : hud.transform;

            Transform overheadT = hudRoot.Find("OverheadPowerBar");
            Assert.IsNotNull(overheadT, "Missing OverheadPowerBar under GameplayHudRoot.");
            Assert.IsNotNull(hudRoot.Find("ControlsHint"), "Missing ControlsHint under GameplayHudRoot.");

            bool initialScheme = mm.UseWasdControls;
            mm.ToggleControlsScheme();
            Assert.AreNotEqual(initialScheme, mm.UseWasdControls);
            mm.ToggleControlsScheme();
            Assert.AreEqual(initialScheme, mm.UseWasdControls);
        }

        [UnityTest]
        public IEnumerator Blender3DAssets_All5FbxModelsAreLiveWithZeroDefaultMaterials()
        {
            yield return LoadMatchScene();

            string[] requiredMeshes =
            {
                "SoccerBall_32Panel",
                "GoalFrame_Posts",
                "GoalFrame_Net",
                "Mesh_Torso",
                "Mesh_Head",
                "Mesh_ArmL",
                "Mesh_ArmR",
                "Mesh_LegL",
                "Mesh_LegR",
                "StadiumStand_Canopy",
                "FloodlightTower_3D"
            };

            MeshFilter[] filters = Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None);
            foreach (string expected in requiredMeshes)
            {
                bool found = false;
                foreach (MeshFilter mf in filters)
                {
                    if (mf != null && mf.sharedMesh != null && mf.sharedMesh.name == expected)
                    {
                        Assert.Greater(mf.sharedMesh.vertexCount, 12, $"Mesh '{expected}' has unexpectedly low vertex count.");
                        found = true;
                        break;
                    }
                }
                Assert.IsTrue(found, $"Expected live Blender FBX mesh '{expected}' in Match5v5 scene.");
            }

            Renderer[] renderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            foreach (Renderer r in renderers)
            {
                if (r == null || r.sharedMaterials == null) continue;
                foreach (Material m in r.sharedMaterials)
                {
                    if (m != null)
                    {
                        Assert.AreNotEqual("Default-Material", m.name,
                            $"Renderer '{r.gameObject.name}' uses Default-Material.");
                    }
                }
            }
        }

        [UnityTest]
        public IEnumerator SeniorEngineeringAudit_CleanShellGainLayerPauseDuckingAndZeroRaycastWaste()
        {
            yield return LoadMatchScene();

            MatchManager mm = Object.FindFirstObjectByType<MatchManager>();
            MatchHUD hud = Object.FindFirstObjectByType<MatchHUD>();
            Assert.IsNotNull(mm);
            Assert.IsNotNull(hud);

            Assert.IsNotNull(hud.GameplayHudRoot, "Missing GameplayHudRoot.");
            Assert.IsFalse(hud.GameplayHudRoot.activeSelf, "Gameplay HUD should stay hidden while at Title Menu.");
            Assert.IsNotNull(hud.FullTimeMainMenuButton, "Missing FullTimeMainMenuButton.");

            mm.StartNewMatch();
            yield return null;
            Assert.IsTrue(hud.GameplayHudRoot.activeSelf, "Gameplay HUD should appear once match starts.");

            mm.SetSfxVolume(0.75f);
            mm.SetCrowdVolume(0.6f);
            Assert.AreEqual(0.75f, mm.SfxVolume, 0.001f);
            Assert.AreEqual(0.6f, mm.CrowdVolume, 0.001f);

            mm.ForcePlayingForImmediatePlay();
            yield return null;
            mm.SetPaused(false);
            mm.SetCrowdVolume(1f);
            float unpausedVol = mm.CrowdSource != null ? mm.CrowdSource.volume : 0f;
            Assert.Greater(unpausedVol, 0.01f, "Expected live CrowdSource volume during match.");

            mm.SetPaused(true);
            float pausedVol = mm.CrowdSource != null ? mm.CrowdSource.volume : 0f;
            Assert.LessOrEqual(pausedVol, unpausedVol * 0.55f, "Expected -6 dB pause ducking on CrowdSource.");

            mm.SetPaused(false);
            mm.SetSfxVolume(1f);
            mm.SetCrowdVolume(1f);

            TMPro.TextMeshProUGUI scoreLabel = GameObject.Find("ScoreText")?.GetComponent<TMPro.TextMeshProUGUI>();
            TMPro.TextMeshProUGUI clockLabel = GameObject.Find("ClockText")?.GetComponent<TMPro.TextMeshProUGUI>();
            Assert.IsNotNull(scoreLabel);
            Assert.IsNotNull(clockLabel);
            Assert.IsFalse(scoreLabel.raycastTarget, "ScoreText should have raycastTarget disabled.");
            Assert.IsFalse(clockLabel.raycastTarget, "ClockText should have raycastTarget disabled.");
        }
    }
}
