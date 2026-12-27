using System.IO;
using StrikeEleven.Ball;
using StrikeEleven.Core;
using StrikeEleven.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace StrikeEleven.Editor
{
    public static class StrikeElevenVisualVerifier
    {
        private const string ScenePath = "Assets/_Project/Scenes/Match5v5.unity";
        private const string ArtifactDir = "C:/Users/Admin/.gemini/antigravity/brain/ac255efa-3ef5-4ee1-834e-ce09d18636c0";
        private const int Width = 1280;
        private const int Height = 720;

        [MenuItem("StrikeEleven/Capture Phase 11 Audit Screenshots")]
        public static void CaptureAuditScreenshotsMenu()
        {
            CaptureInternal(exitOnComplete: false);
        }

        public static void CaptureAuditScreenshotsBatch()
        {
            CaptureInternal(exitOnComplete: true);
        }

        private static void CaptureInternal(bool exitOnComplete)
        {
            bool ok = true;
            try
            {
                if (!Directory.Exists(ArtifactDir))
                {
                    Directory.CreateDirectory(ArtifactDir);
                }

                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

                Camera mainCam = Camera.main;
                if (mainCam == null)
                {
                    Debug.LogError("[StrikeEleven][Verify] Main Camera not found.");
                    if (exitOnComplete && Application.isBatchMode) EditorApplication.Exit(1);
                    return;
                }

                // Disable CinemachineBrain so manual verification viewpoints stay exact
                var brain = mainCam.GetComponent("CinemachineBrain") as Behaviour;
                if (brain != null) brain.enabled = false;

                var urpData = mainCam.GetComponent<UniversalAdditionalCameraData>();
                if (urpData != null) urpData.renderPostProcessing = true;

                GameObject homeFwdGo = GameObject.Find("Home_Forward");
                GameObject ballGo = GameObject.Find("Ball");
                Vector3 savedHomeFwdPos = homeFwdGo != null ? homeFwdGo.transform.position : new Vector3(-1.6f, 0f, 0f);
                Quaternion savedHomeFwdRot = homeFwdGo != null ? homeFwdGo.transform.rotation : Quaternion.LookRotation(Vector3.right, Vector3.up);
                if (homeFwdGo != null)
                {
                    Transform ring = homeFwdGo.transform.Find("ActiveRing");
                    if (ring != null) ring.gameObject.SetActive(true);
                }
                if (ballGo != null)
                {
                    ballGo.transform.position = new Vector3(0f, 0.24f, 0f);
                }

                // Shot 1: Broadcast 5v5 Gameplay overview (all 10 players in kickoff formation)
                RenderShot(
                    mainCam,
                    new Vector3(0f, 20.5f, -25.5f),
                    new Vector3(0f, 0.5f, 1.0f),
                    38f,
                    Path.Combine(ArtifactDir, "unity_verify_broadcast_5v5.png"));

                // Shot 2: 14-Joint Player Close-Up (3/4 front view, mid-stride pose)
                if (homeFwdGo != null)
                {
                    // Rotate slightly toward camera so face, eyes, hair, kit, limbs and active ring chevron are clear
                    homeFwdGo.transform.SetPositionAndRotation(savedHomeFwdPos, Quaternion.Euler(0f, 155f, 0f));
                    PoseStride(homeFwdGo.transform);
                    if (ballGo != null)
                    {
                        ballGo.transform.position = homeFwdGo.transform.position + new Vector3(0.55f, 0.24f, -0.82f);
                    }
                    Vector3 pPos = homeFwdGo.transform.position;
                    RenderShot(
                        mainCam,
                        pPos + new Vector3(1.55f, 1.48f, -2.55f),
                        pPos + new Vector3(0.18f, 0.88f, -0.15f),
                        40f,
                        Path.Combine(ArtifactDir, "unity_verify_player_closeup.png"));
                    homeFwdGo.transform.SetPositionAndRotation(savedHomeFwdPos, savedHomeFwdRot);
                }

                // Shot 3: Championship Trophy Ceremony
                TrophyCeremonyController ceremony = Object.FindFirstObjectByType<TrophyCeremonyController>();
                GameObject homeTeamGo = GameObject.Find("Team_Home");
                GameObject awayTeamGo = GameObject.Find("Team_Away");
                TeamManager homeTeam = homeTeamGo != null ? homeTeamGo.GetComponent<TeamManager>() : null;
                TeamManager awayTeam = awayTeamGo != null ? awayTeamGo.GetComponent<TeamManager>() : null;

                if (ceremony != null && ceremony.PodiumRoot != null)
                {
                    ceremony.PodiumRoot.SetActive(true);
                    ceremony.PodiumRoot.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

                    if (homeTeam != null && homeTeam.Players != null)
                    {
                        Vector3[] slots =
                        {
                            new Vector3(0f, 0.52f, 0.0f),
                            new Vector3(-1.25f, 0.52f, 0.05f),
                            new Vector3(1.25f, 0.52f, 0.05f),
                            new Vector3(-2.25f, 0.52f, 0.35f),
                            new Vector3(2.25f, 0.52f, 0.35f)
                        };
                        PlayerAgent captain = homeTeam.FindByRole(PlayerRole.Forward) ?? (homeTeam.Players.Count > 0 ? homeTeam.Players[0] : null);
                        int slotIdx = 1;
                        for (int i = 0; i < homeTeam.Players.Count; i++)
                        {
                            PlayerAgent p = homeTeam.Players[i];
                            if (p == null) continue;
                            bool isCap = p == captain;
                            Vector3 pos = isCap ? slots[0] : slots[Mathf.Min(slotIdx++, slots.Length - 1)];
                            p.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, 180f, 0f));
                            Transform ring = p.transform.Find("ActiveRing");
                            if (ring != null) ring.gameObject.SetActive(false);
                            PoseCelebrate(p.transform, isCap);
                        }
                    }

                    if (awayTeam != null && awayTeam.Players != null)
                    {
                        for (int i = 0; i < awayTeam.Players.Count; i++)
                        {
                            PlayerAgent p = awayTeam.Players[i];
                            if (p == null) continue;
                            Vector3 pos = i < 3
                                ? new Vector3(-3.8f - i * 0.95f, 0f, -0.8f + i * 0.55f)
                                : new Vector3(3.8f + (i - 3) * 0.95f, 0f, -0.6f + (i - 3) * 0.55f);
                            Vector3 look = new Vector3(0f, 0f, 0.1f) - pos;
                            look.y = 0f;
                            p.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(look.normalized, Vector3.up));
                            Transform ring = p.transform.Find("ActiveRing");
                            if (ring != null) ring.gameObject.SetActive(false);
                            PoseRunnerUp(p.transform);
                        }
                    }

                    if (ceremony.TrophyTransform != null)
                    {
                        ceremony.TrophyTransform.gameObject.SetActive(true);
                        ceremony.TrophyTransform.SetPositionAndRotation(new Vector3(0f, 2.52f, -0.05f), Quaternion.Euler(0f, 18f, 0f));
                    }

                    if (ballGo != null)
                    {
                        ballGo.transform.position = new Vector3(0f, 0.24f, -2.15f);
                    }

                    RenderShot(
                        mainCam,
                        new Vector3(0.35f, 2.65f, -9.4f),
                        new Vector3(0f, 1.65f, 0.2f),
                        38f,
                        Path.Combine(ArtifactDir, "unity_verify_trophy_ceremony.png"));
                }

                // Shot 4: Phase 12 FD Shot VFX, Shockwave Ring & Pass Target Ring preview
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                mainCam = Camera.main;
                if (mainCam != null)
                {
                    var brain4 = mainCam.GetComponent("CinemachineBrain") as Behaviour;
                    if (brain4 != null) brain4.enabled = false;
                    var urp4 = mainCam.GetComponent<UniversalAdditionalCameraData>();
                    if (urp4 != null) urp4.renderPostProcessing = true;

                    GameObject fwd4 = GameObject.Find("Home_Forward");
                    GameObject midL4 = GameObject.Find("Home_MidfielderLeft");
                    GameObject ball4 = GameObject.Find("Ball");
                    GameObject shockGo = GameObject.Find("KickShockwaveRing");
                    GameObject passRingGo = GameObject.Find("PassTargetRing");
                    GameObject burstGo = GameObject.Find("KickImpactBurst");

                    if (fwd4 != null && ball4 != null)
                    {
                        Transform ring4 = fwd4.transform.Find("ActiveRing");
                        if (ring4 != null) ring4.gameObject.SetActive(true);
                        PoseKickFollowThrough(fwd4.transform);
                        Vector3 impactPos = fwd4.transform.position + new Vector3(0.85f, 0.28f, 0f);
                        ball4.transform.position = fwd4.transform.position + new Vector3(2.4f, 0.85f, 0.25f);

                        // Search inactive children under --- SYSTEMS --- safely
                        Transform systems = GameObject.Find("--- SYSTEMS ---")?.transform;
                        if (shockGo == null && systems != null) shockGo = systems.Find("KickShockwaveRing")?.gameObject;
                        if (passRingGo == null && systems != null) passRingGo = systems.Find("PassTargetRing")?.gameObject;
                        if (burstGo == null && systems != null) burstGo = systems.Find("KickImpactBurst")?.gameObject;

                        if (shockGo != null)
                        {
                            shockGo.SetActive(true);
                            shockGo.transform.position = new Vector3(impactPos.x, 0.05f, impactPos.z);
                            shockGo.transform.localScale = new Vector3(2.4f, 2.4f, 1f);
                        }
                        if (passRingGo != null && midL4 != null)
                        {
                            passRingGo.SetActive(true);
                            passRingGo.transform.position = new Vector3(midL4.transform.position.x, 0.032f, midL4.transform.position.z);
                        }
                        if (burstGo != null)
                        {
                            var ps = burstGo.GetComponent<ParticleSystem>();
                            if (ps != null)
                            {
                                burstGo.transform.SetPositionAndRotation(impactPos, Quaternion.LookRotation(Vector3.right, Vector3.up));
                                ps.Emit(36);
                                ps.Simulate(0.14f, withChildren: true, restart: false);
                            }
                        }

                        RenderShot(
                            mainCam,
                            fwd4.transform.position + new Vector3(2.2f, 2.8f, -6.8f),
                            fwd4.transform.position + new Vector3(0.8f, 0.85f, 0.2f),
                            40f,
                            Path.Combine(ArtifactDir, "unity_verify_shot_fx_fd.png"));
                    }
                }

                // Re-open clean scene without saving temporary poses
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                Debug.Log("[StrikeEleven][Verify] Captured all 4 Phase 12 audit screenshots.");
            }
            catch (System.Exception ex)
            {
                ok = false;
                Debug.LogException(ex);
            }

            if (exitOnComplete && Application.isBatchMode)
            {
                EditorApplication.Exit(ok ? 0 : 1);
            }
        }

        private static void RenderShot(Camera cam, Vector3 pos, Vector3 lookAt, float fov, string outputPath)
        {
            cam.transform.position = pos;
            cam.transform.LookAt(lookAt);
            cam.fieldOfView = fov;

            var rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 1;
            var prevTarget = cam.targetTexture;
            var prevActive = RenderTexture.active;

            cam.targetTexture = rt;
            RenderTexture.active = rt;
            // Warm up URP SRP Batcher on first frame to avoid single-frame batch glitches
            cam.Render();
            cam.Render();

            var tex = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
            tex.Apply();

            byte[] png = tex.EncodeToPNG();
            File.WriteAllBytes(outputPath, png);

            cam.targetTexture = prevTarget;
            RenderTexture.active = prevActive;
            Object.DestroyImmediate(tex);
            rt.Release();
            Object.DestroyImmediate(rt);

            Debug.Log($"[StrikeEleven][Verify] Saved {outputPath} ({png.Length} bytes)");
        }

        private static void PoseStride(Transform root)
        {
            SetRot(root, "VisualRoot/TorsoPivot", 6f, -8f, 0f);
            SetRot(root, "VisualRoot/TorsoPivot/HeadPivot", -4f, 6f, 0f);
            SetRot(root, "VisualRoot/TorsoPivot/LeftArmPivot", -34f, 0f, 8f);
            SetRot(root, "VisualRoot/TorsoPivot/LeftArmPivot/LeftElbowPivot", -58f, 0f, 0f);
            SetRot(root, "VisualRoot/TorsoPivot/RightArmPivot", 28f, 0f, -8f);
            SetRot(root, "VisualRoot/TorsoPivot/RightArmPivot/RightElbowPivot", -46f, 0f, 0f);
            SetRot(root, "VisualRoot/LeftLegPivot", 36f, 0f, 0f);
            SetRot(root, "VisualRoot/LeftLegPivot/LeftKneePivot", 16f, 0f, 0f);
            SetRot(root, "VisualRoot/RightLegPivot", -32f, 0f, 0f);
            SetRot(root, "VisualRoot/RightLegPivot/RightKneePivot", 64f, 0f, 0f);
        }

        private static void PoseCelebrate(Transform root, bool isCaptain)
        {
            float armPitch = isCaptain ? -158f : -148f;
            SetRot(root, "VisualRoot/TorsoPivot", isCaptain ? -4f : 0f, 0f, 0f);
            SetRot(root, "VisualRoot/TorsoPivot/HeadPivot", -12f, 0f, 0f);
            SetRot(root, "VisualRoot/TorsoPivot/LeftArmPivot", armPitch, 0f, isCaptain ? 8f : 16f);
            SetRot(root, "VisualRoot/TorsoPivot/LeftArmPivot/LeftElbowPivot", -22f, 0f, 0f);
            SetRot(root, "VisualRoot/TorsoPivot/RightArmPivot", armPitch, 0f, isCaptain ? -8f : -16f);
            SetRot(root, "VisualRoot/TorsoPivot/RightArmPivot/RightElbowPivot", -22f, 0f, 0f);
            SetRot(root, "VisualRoot/LeftLegPivot", -6f, 0f, 0f);
            SetRot(root, "VisualRoot/LeftLegPivot/LeftKneePivot", 14f, 0f, 0f);
            SetRot(root, "VisualRoot/RightLegPivot", -6f, 0f, 0f);
            SetRot(root, "VisualRoot/RightLegPivot/RightKneePivot", 14f, 0f, 0f);
        }

        private static void PoseRunnerUp(Transform root)
        {
            SetRot(root, "VisualRoot/TorsoPivot", 4f, 0f, 0f);
            SetRot(root, "VisualRoot/TorsoPivot/HeadPivot", 16f, 0f, 0f);
            SetRot(root, "VisualRoot/TorsoPivot/LeftArmPivot", 8f, 0f, 4f);
            SetRot(root, "VisualRoot/TorsoPivot/LeftArmPivot/LeftElbowPivot", -32f, 0f, 0f);
            SetRot(root, "VisualRoot/TorsoPivot/RightArmPivot", 8f, 0f, -4f);
            SetRot(root, "VisualRoot/TorsoPivot/RightArmPivot/RightElbowPivot", -32f, 0f, 0f);
            SetRot(root, "VisualRoot/LeftLegPivot", 0f, 0f, 0f);
            SetRot(root, "VisualRoot/LeftLegPivot/LeftKneePivot", 5f, 0f, 0f);
            SetRot(root, "VisualRoot/RightLegPivot", 0f, 0f, 0f);
            SetRot(root, "VisualRoot/RightLegPivot/RightKneePivot", 5f, 0f, 0f);
        }

        private static void PoseKickFollowThrough(Transform root)
        {
            SetRot(root, "VisualRoot/TorsoPivot", -14f, 12f, -5f);
            SetRot(root, "VisualRoot/TorsoPivot/HeadPivot", 8f, -10f, 0f);
            SetRot(root, "VisualRoot/TorsoPivot/LeftArmPivot", -42f, 0f, 24f);
            SetRot(root, "VisualRoot/TorsoPivot/LeftArmPivot/LeftElbowPivot", -45f, 0f, 0f);
            SetRot(root, "VisualRoot/TorsoPivot/RightArmPivot", 34f, 0f, -18f);
            SetRot(root, "VisualRoot/TorsoPivot/RightArmPivot/RightElbowPivot", -35f, 0f, 0f);
            SetRot(root, "VisualRoot/LeftLegPivot", 16f, 0f, 0f);
            SetRot(root, "VisualRoot/LeftLegPivot/LeftKneePivot", 24f, 0f, 0f);
            SetRot(root, "VisualRoot/RightLegPivot", -58f, 0f, 0f);
            SetRot(root, "VisualRoot/RightLegPivot/RightKneePivot", 8f, 0f, 0f);
        }

        private static void SetRot(Transform root, string path, float x, float y, float z)
        {
            Transform t = root.Find(path);
            if (t != null) t.localRotation = Quaternion.Euler(x, y, z);
        }
    }
}
