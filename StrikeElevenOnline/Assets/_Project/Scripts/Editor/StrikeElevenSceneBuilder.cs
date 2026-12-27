using System.Collections.Generic;
using System.IO;
using StrikeEleven.AI;
using StrikeEleven.Ball;
using StrikeEleven.Config;
using StrikeEleven.Core;
using StrikeEleven.Networking;
using StrikeEleven.Player;
using StrikeEleven.UI;
using TMPro;
using Unity.Cinemachine;
using Unity.Cinemachine.TargetTracking;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

namespace StrikeEleven.Editor
{
    public static class StrikeElevenSceneBuilder
    {
        private const string RootPath = "Assets/_Project";
        private const string ScenePath = RootPath + "/Scenes/Match5v5.unity";

        private static double _tmpDeadline;

        public static void ImportTmpEssentialsBatch()
        {
            if (AssetDatabase.IsValidFolder("Assets/TextMesh Pro"))
            {
                Debug.Log("[StrikeEleven] TMP Essential Resources already imported.");
                if (Application.isBatchMode) EditorApplication.Exit(0);
                return;
            }

            string cacheDir = Path.Combine(Directory.GetCurrentDirectory(), "Library", "PackageCache");
            string[] matches = Directory.Exists(cacheDir)
                ? Directory.GetFiles(cacheDir, "TMP Essential Resources.unitypackage", SearchOption.AllDirectories)
                : System.Array.Empty<string>();

            if (matches.Length == 0)
            {
                Debug.LogError("[StrikeEleven] Could not find TMP Essential Resources.unitypackage in PackageCache.");
                if (Application.isBatchMode) EditorApplication.Exit(1);
                return;
            }

            AssetDatabase.importPackageCompleted += OnTmpPackageCompleted;
            AssetDatabase.importPackageFailed += OnTmpPackageFailed;
            AssetDatabase.importPackageCancelled += OnTmpPackageCancelled;
            _tmpDeadline = EditorApplication.timeSinceStartup + 60.0;
            EditorApplication.update += PollTmpImportTimeout;
            AssetDatabase.ImportPackage(matches[0], interactive: false);
        }

        private static void UnhookTmpCallbacks()
        {
            AssetDatabase.importPackageCompleted -= OnTmpPackageCompleted;
            AssetDatabase.importPackageFailed -= OnTmpPackageFailed;
            AssetDatabase.importPackageCancelled -= OnTmpPackageCancelled;
            EditorApplication.update -= PollTmpImportTimeout;
        }

        private static void OnTmpPackageCompleted(string packageName)
        {
            UnhookTmpCallbacks();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
            Debug.Log($"[StrikeEleven] TMP import completed: {packageName}");
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }

        private static void OnTmpPackageFailed(string packageName, string errorMessage)
        {
            UnhookTmpCallbacks();
            Debug.LogError($"[StrikeEleven] TMP import failed ({packageName}): {errorMessage}");
            if (Application.isBatchMode) EditorApplication.Exit(1);
        }

        private static void OnTmpPackageCancelled(string packageName)
        {
            UnhookTmpCallbacks();
            Debug.LogError($"[StrikeEleven] TMP import cancelled: {packageName}");
            if (Application.isBatchMode) EditorApplication.Exit(1);
        }

        private static void PollTmpImportTimeout()
        {
            if (AssetDatabase.IsValidFolder("Assets/TextMesh Pro"))
            {
                OnTmpPackageCompleted("TMP Essential Resources (folder detected)");
                return;
            }
            if (EditorApplication.timeSinceStartup > _tmpDeadline)
            {
                UnhookTmpCallbacks();
                Debug.LogError("[StrikeEleven] Timed out waiting for TMP Essential Resources import.");
                if (Application.isBatchMode) EditorApplication.Exit(2);
            }
        }

        [MenuItem("StrikeEleven/Build 5v5 Vertical Slice Scene")]
        public static void BuildFull5v5SceneMenu()
        {
            BuildFull5v5SceneInternal();
        }

        public static void BuildFull5v5SceneBatch()
        {
            BuildFull5v5SceneInternal();
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }

        private static void BuildFull5v5SceneInternal()
        {
            ConfigurePlayerSettings();
            EnsureFolders();
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
            SetupTagsAndLayers();
            ConfigureCollisionMatrix();

            var pitch = CreateOrLoadAsset<PitchConfigSO>(RootPath + "/ScriptableObjects/PitchConfig.asset");
            var ballCfg = CreateOrLoadAsset<BallPhysicsConfigSO>(RootPath + "/ScriptableObjects/BallPhysicsConfig.asset");
            var stats = CreateOrLoadAsset<PlayerStatsSO>(RootPath + "/ScriptableObjects/PlayerStats.asset");
            var rules = CreateOrLoadAsset<MatchRulesSO>(RootPath + "/ScriptableObjects/MatchRules.asset");

            var rpAsset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");
            if (rpAsset != null)
            {
                rpAsset.shadowDistance = 80f;
                EditorUtility.SetDirty(rpAsset);
            }

            // Sync Phase 10/12 physics & rules defaults onto existing assets
            ballCfg.GroundDamping = 0.72f;
            ballCfg.MagnusCoefficient = 0.155f;
            ballCfg.MaxSpeed = 44f;
            ballCfg.MaxSpinRadPerSec = 36f;
            ballCfg.TouchStrideInterval = 0.26f;
            ballCfg.SoftControlMaxDistance = 1.35f;
            ballCfg.KnockOnMaxDistance = 2.65f;
            ballCfg.FirstTouchDamping = 0.22f;
            ballCfg.KickImmunitySeconds = 0.35f;
            ballCfg.MinPassSpeed = 13.0f;
            ballCfg.MaxPassSpeed = 23.0f;
            ballCfg.MinThroughSpeed = 14.5f;
            ballCfg.MaxThroughSpeed = 25.5f;
            ballCfg.FinesseSpeedMultiplier = 0.90f;
            ballCfg.FinesseSpinRadPerSec = 32f;
            ballCfg.PowerDriveMinSpeed = 28f;
            ballCfg.PowerDriveMaxSpeed = 42f;
            ballCfg.TrailMinSpeed = 9.5f;
            EditorUtility.SetDirty(ballCfg);

            rules.TrophyCeremonySeconds = 7.5f;
            rules.EnableGoldenGoalOnDraw = true;
            rules.GoldenGoalDurationSeconds = 45f;
            rules.PowerDriveImpulse = 0.78f;
            rules.PowerDriveHitStopSeconds = 0.075f;
            EditorUtility.SetDirty(rules);

            Dictionary<string, Mesh> ballMeshes = LoadFbxMeshes(RootPath + "/Models/SoccerBall_32Panel.fbx");
            Dictionary<string, Mesh> goalMeshes = LoadFbxMeshes(RootPath + "/Models/GoalFrame_3D.fbx");
            Dictionary<string, Mesh> playerMeshes = LoadFbxMeshes(RootPath + "/Models/StylizedPlayer_3D.fbx");
            Dictionary<string, Mesh> standMeshes = LoadFbxMeshes(RootPath + "/Models/StadiumStand_Canopy.fbx");
            Dictionary<string, Mesh> towerMeshes = LoadFbxMeshes(RootPath + "/Models/FloodlightTower_3D.fbx");
            Dictionary<string, Mesh> specMeshes = LoadFbxMeshes(RootPath + "/Models/SpectatorHumanoid_3D.fbx");
            Dictionary<string, Mesh> trophyMeshes = LoadFbxMeshes(RootPath + "/Models/ChampionshipTrophy_3D.fbx");
            Dictionary<string, Mesh> podiumMeshes = LoadFbxMeshes(RootPath + "/Models/ChampionPodium_3D.fbx");

            Texture2D ballTex = CreateOrLoadBallTexture(RootPath + "/Materials/Ball_Pattern.png");
            Texture2D netTex = CreateOrLoadNetTexture(RootPath + "/Materials/GoalNet_Grid.png");
            Texture2D ringTex = CreateOrLoadActiveRingTexture(RootPath + "/Materials/ActiveRing_Halo.png");
            Texture2D whiteRingTex = CreateOrLoadWhiteRingMaskTexture(RootPath + "/Materials/Ring_WhiteMask.png");
            Texture2D sparkTex = CreateOrLoadSoftSparkTexture(RootPath + "/Materials/KickSpark_Soft.png");
            Texture2D adTex = CreateOrLoadAdBoardTexture(RootPath + "/Materials/AdBoard_Banner.png");
            Texture2D microGrassTex = CreateOrLoadMicroGrassTexture(RootPath + "/Materials/Turf_MicroGrass.png");
            Texture2D grassNorm = LoadTextureAsset(RootPath + "/Textures/Grass_Normal_1k.jpg", isNormalMap: true);
            Material skyboxMat = CreateOrLoadPanoramicSkybox(RootPath + "/Textures/StadiumSky_1k.hdr", RootPath + "/Materials/Mat_StadiumSkybox.mat");

            var matTurfLight = CreateOrLoadTurfPbrMat("Mat_TurfLight", new Color(0.24f, 0.62f, 0.28f), microGrassTex, grassNorm, new Vector2(1.4f, 6.5f), 0f);
            var matTurfDark = CreateOrLoadTurfPbrMat("Mat_TurfDark", new Color(0.17f, 0.48f, 0.21f), microGrassTex, grassNorm, new Vector2(1.4f, 6.5f), 0f);
            var matSurround = CreateOrLoadTurfPbrMat("Mat_Surround", new Color(0.12f, 0.36f, 0.16f), microGrassTex, grassNorm, new Vector2(10f, 8f), 0f);
            var matLine = CreateOrLoadUrpMat("Mat_Line", Palette.ChalkWhite, 0.1f);
            var matPost = CreateOrLoadUrpMat("Mat_GoalPost", Palette.GoalPost, 0.4f);
            var matNet = CreateOrLoadUrpTransparentMat("Mat_GoalNet", Palette.ChalkWhite, netTex, new Vector2(1.6f, 1.6f));
            var matBall = CreateOrLoadUrpMat("Mat_Ball", Palette.BallWhite, 0.38f, emission: false, mainTex: ballTex);
            var matBallWhite = CreateOrLoadUrpMat("Mat_BallWhite", Palette.BallWhite, 0.38f);
            var matBallBlack = CreateOrLoadUrpMat("Mat_BallBlack", Palette.DarkHair, 0.35f);
            var matRoofMetal = CreateOrLoadUrpMat("Mat_RoofMetal", Palette.GoalPost, 0.48f);
            var matShadow = CreateOrLoadUrpTransparentMat("Mat_ShadowBlob", Palette.ShadowBlob, null, Vector2.one);
            var matRing = CreateOrLoadUnlitTransparentMat("Mat_ActiveRing", Palette.ActiveRing * 1.15f, ringTex);
            var matRingAway = CreateOrLoadUnlitTransparentMat("Mat_ActiveRingAway", new Color(1f, 0.34f, 0.28f, 1f), ringTex);
            var matRunBadge = CreateOrLoadUrpMat("Mat_RunBadge", Palette.RunIndicator, 0.2f, emission: true);
            var matSkin = CreateOrLoadUrpMat("Mat_Skin", Palette.SkinTone, 0.18f);
            var matHair = CreateOrLoadUrpMat("Mat_Hair", Palette.DarkHair, 0.14f);
            var matBoot = CreateOrLoadUrpMat("Mat_Boot", Palette.DarkHair, 0.42f);
            var matVisor = CreateOrLoadUrpMat("Mat_Visor", Palette.VisorGlow, 0.5f, emission: true);
            var matEyes = CreateOrLoadUrpMat("Mat_Eyes", Palette.DarkHair, 0.65f);
            var matConfetti = CreateOrLoadUrpMat("Mat_Confetti", Palette.AccentGold, 0.3f, emission: true);
            var matStand = CreateOrLoadUrpMat("Mat_StadiumStand", Palette.HudBorder, 0.15f);
            var matAdBoard = CreateOrLoadUrpMat("Mat_AdBoard", Color.white, 0.30f, emission: false, mainTex: adTex);
            matAdBoard.SetTextureScale("_BaseMap", new Vector2(10f, 1f));
            EditorUtility.SetDirty(matAdBoard);
            var matPole = CreateOrLoadUrpMat("Mat_FloodlightPole", Palette.DarkHair, 0.3f);
            var matLamp = CreateOrLoadUrpMat("Mat_FloodlightLamp", Palette.SunWarm, 0.2f, emission: true);
            var matGold = CreateOrLoadMetallicMat("Mat_TrophyGold", Palette.AccentGold, 0.62f, 0.80f, emission: false);
            matGold.EnableKeyword("_EMISSION");
            matGold.SetColor("_EmissionColor", Palette.AccentGold * 0.28f);
            EditorUtility.SetDirty(matGold);
            var matMarble = CreateOrLoadMetallicMat("Mat_MarbleDark", Palette.DarkHair, 0.12f, 0.78f);
            var matStage = CreateOrLoadMetallicMat("Mat_StageDark", Palette.HudBorder, 0.25f, 0.45f);
            var matBannerBlue = CreateOrLoadUrpMat("Mat_BannerBlue", Palette.HomePrimary, 0.35f, emission: true);

            var pmBall = CreateOrLoadPhysicsMat("BallPhysicsMat", 0.28f, 0.22f, 0.58f, PhysicsMaterialCombine.Average);
            var pmPitch = CreateOrLoadPhysicsMat("PitchPhysicsMat", 0.48f, 0.42f, 0.14f, PhysicsMaterialCombine.Average);
            var pmNet = CreateOrLoadPhysicsMat("NetPhysicsMat", 0.60f, 0.60f, 0.12f, PhysicsMaterialCombine.Minimum);
            var pmPlayer = CreateOrLoadPhysicsMat("PlayerPhysicsMat", 0.35f, 0.35f, 0.05f, PhysicsMaterialCombine.Minimum);

            var matShockwave = CreateOrLoadUnlitTransparentMat("Mat_KickShockwave", new Color(1f, 0.45f, 0.08f, 0.96f), whiteRingTex);
            var matPassTarget = CreateOrLoadUnlitTransparentMat("Mat_PassTargetRing", Palette.AccentGold, whiteRingTex);
            var matPassTargetP2 = CreateOrLoadUnlitTransparentMat("Mat_PassTargetRingP2", new Color(1f, 0.44f, 0.34f, 0.95f), whiteRingTex);

            VolumeProfile postProfile = CreateOrLoadPostProfile(RootPath + "/Materials/MatchPostProfile.asset");
            Sprite fillSprite = CreateOrLoadWhiteFillSprite(RootPath + "/Materials/UI_WhiteFill.png");
            TMP_FontAsset viFont = CreateOrLoadVietnameseTmpFont(RootPath + "/Fonts/BeVietnamPro-Bold.ttf", RootPath + "/Fonts/BeVietnamPro_VI_SDF.asset");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "Match5v5";

            BuildLightingAndVolume(postProfile, skyboxMat);
            BuildPitch(pitch, matTurfLight, matTurfDark, matSurround, matLine, pmPitch);
            CrowdCelebrator crowd = BuildStadiumArena(pitch, matStand, matRoofMetal, matAdBoard, matPole, matLamp, matSkin, matHair, standMeshes, towerMeshes, specMeshes);
            BuildArcadeWalls(pitch, pmNet);

            var systemsRoot = new GameObject("--- SYSTEMS ---");
            var matchManager = new GameObject("MatchManager").AddComponent<MatchManager>();
            matchManager.transform.SetParent(systemsRoot.transform);
            var impulseSource = matchManager.gameObject.AddComponent<CinemachineImpulseSource>();
            var audioSource = matchManager.gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;

            var crowdAudioGo = new GameObject("CrowdAmbienceSource");
            crowdAudioGo.transform.SetParent(matchManager.transform, false);
            var crowdAudioSource = crowdAudioGo.AddComponent<AudioSource>();
            crowdAudioSource.playOnAwake = false;
            crowdAudioSource.loop = true;

            var replayRecorder = new GameObject("GoalReplayRecorder").AddComponent<GoalReplayRecorder>();
            replayRecorder.transform.SetParent(systemsRoot.transform);

            ParticleSystem confetti = BuildGoalConfetti(systemsRoot.transform, matConfetti);
            ParticleSystem kickBurst = BuildKickImpactBurst(systemsRoot.transform, sparkTex);
            Transform kickShockwave = BuildGroundEffectRing(systemsRoot.transform, "KickShockwaveRing", matShockwave, 1.0f);
            Transform passTargetRing = BuildGroundEffectRing(systemsRoot.transform, "PassTargetRing", matPassTarget, 1.75f);
            Transform passTargetRingP2 = BuildGroundEffectRing(systemsRoot.transform, "PassTargetRingP2", matPassTargetP2, 1.75f);

            BuildGoal(pitch, TeamSide.Home, matPost, matNet, pmNet, matchManager, goalMeshes);
            BuildGoal(pitch, TeamSide.Away, matPost, matNet, pmNet, matchManager, goalMeshes);

            BallPhysics ball = BuildBall(ballCfg, pitch, matBall, matBallWhite, matBallBlack, matShadow, pmBall, ballMeshes);

            var inputBrain = new GameObject("PlayerInputBrain").AddComponent<PlayerInputBrain>();
            inputBrain.transform.SetParent(systemsRoot.transform);

            var awayLocalInputBrain = new GameObject("Player2InputBrain").AddComponent<PlayerInputBrain>();
            awayLocalInputBrain.transform.SetParent(systemsRoot.transform);
            awayLocalInputBrain.SetInputProfile(PlayerInputBrain.InputProfile.LocalP2Arrows);
            awayLocalInputBrain.enabled = false;

            var homeTeam = new GameObject("Team_Home").AddComponent<TeamManager>();
            homeTeam.transform.SetParent(systemsRoot.transform);
            var awayTeam = new GameObject("Team_Away").AddComponent<TeamManager>();
            awayTeam.transform.SetParent(systemsRoot.transform);

            homeTeam.Initialize(TeamSide.Home, true, awayTeam, ball, pitch, stats, inputBrain);
            awayTeam.Initialize(TeamSide.Away, false, homeTeam, ball, pitch, stats, null);

            homeTeam.RegisterPlayers(SpawnSquad(TeamSide.Home, homeTeam, awayTeam, ball, pitch, ballCfg, stats, matSkin, matHair, matBoot, matVisor, matEyes, matRing, matRunBadge, playerMeshes, pmPlayer));
            awayTeam.RegisterPlayers(SpawnSquad(TeamSide.Away, awayTeam, homeTeam, ball, pitch, ballCfg, stats, matSkin, matHair, matBoot, matVisor, matEyes, matRingAway, matRunBadge, playerMeshes, pmPlayer));

            SaveReusablePrefabs(ball.gameObject, homeTeam, awayTeam);

            replayRecorder.Configure(ball, homeTeam, awayTeam);
            CinemachineCamera broadcastVcam = BuildBroadcastCamera(ball.transform, homeTeam, pitch, skyboxMat != null, out BroadcastCameraTarget cameraTarget);
            TrophyCeremonyController ceremony = BuildTrophyCeremony(systemsRoot.transform, trophyMeshes, podiumMeshes, matGold, matMarble, matStage, matBannerBlue, matConfetti);

            MatchHUD hud = BuildHud(matchManager, ball, homeTeam, awayTeam, pitch, fillSprite, viFont);
            EnsureEventSystem();

            matchManager.Configure(
                pitch, rules, ball, homeTeam, awayTeam, hud,
                impulseSource, confetti, audioSource, crowd, replayRecorder, startAtTitleMenu: true, crowdSource: crowdAudioSource);
            matchManager.ConfigurePhase10(ceremony, broadcastVcam);
            matchManager.ConfigurePhase12(kickBurst, kickShockwave, passTargetRing);
            matchManager.ConfigurePhase13(awayLocalInputBrain, passTargetRingP2, cameraTarget);

            var netSessionGo = new GameObject("NetworkSession");
            var utp = netSessionGo.AddComponent<UnityTransport>();
            utp.SetConnectionData("127.0.0.1", OnlineSessionController.DefaultPort, "0.0.0.0");
            var netMgr = netSessionGo.AddComponent<NetworkManager>();
            netMgr.NetworkConfig = new NetworkConfig
            {
                NetworkTransport = utp,
                EnableSceneManagement = true
            };
            var remoteAwayBrain = netSessionGo.AddComponent<NetworkInputBrain>();
            var sessionController = netSessionGo.AddComponent<OnlineSessionController>();
            sessionController.Configure(netMgr, utp, matchManager, hud);

            var bridgeGo = new GameObject("NetworkMatchBridge");
            var netObj = bridgeGo.AddComponent<NetworkObject>();
            var bridge = bridgeGo.AddComponent<NetworkMatchBridge>();
            bridge.Configure(matchManager, homeTeam, awayTeam, ball, inputBrain, remoteAwayBrain, hud);

            MarkDirtyRecursive(matchManager, homeTeam, awayTeam, ball, hud, replayRecorder, crowd);
            EditorUtility.SetDirty(utp);
            EditorUtility.SetDirty(netMgr);
            EditorUtility.SetDirty(remoteAwayBrain);
            EditorUtility.SetDirty(awayLocalInputBrain);
            EditorUtility.SetDirty(cameraTarget);
            EditorUtility.SetDirty(sessionController);
            EditorUtility.SetDirty(netObj);
            EditorUtility.SetDirty(bridge);
            EditorSceneManager.MarkSceneDirty(scene);

            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);

            // Re-open saved scene so NetworkObject.OnValidate() computes a non-zero GlobalObjectIdHash
            Scene savedScene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            NetworkObject reloadedNetObj = Object.FindFirstObjectByType<NetworkObject>();
            if (reloadedNetObj != null)
            {
                reloadedNetObj.SendMessage("OnValidate", SendMessageOptions.DontRequireReceiver);
                EditorUtility.SetDirty(reloadedNetObj);
                EditorSceneManager.MarkSceneDirty(savedScene);
                EditorSceneManager.SaveScene(savedScene, ScenePath);
            }
            RegisterSceneInBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);

            Debug.Log($"[StrikeEleven][Phase10] Built Gen2 5v5 scene (14-joint players, GPU crowd, PBR turf/sky, VI TMP font, trophy ceremony) at {ScenePath}.");
        }

        private static void ConfigureFbxImportSettings(string fbxPath)
        {
            var importer = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
            if (importer == null) return;

            bool changed = false;
            if (importer.materialImportMode != ModelImporterMaterialImportMode.None)
            {
                importer.materialImportMode = ModelImporterMaterialImportMode.None;
                changed = true;
            }
            if (importer.importAnimation)
            {
                importer.importAnimation = false;
                changed = true;
            }
            if (importer.importCameras)
            {
                importer.importCameras = false;
                changed = true;
            }
            if (importer.importLights)
            {
                importer.importLights = false;
                changed = true;
            }
            if (!importer.useFileUnits)
            {
                importer.useFileUnits = true;
                changed = true;
            }
            if (importer.useFileScale)
            {
                importer.useFileScale = false;
                changed = true;
            }
            if (Mathf.Abs(importer.globalScale - 1f) > 0.0001f)
            {
                importer.globalScale = 1f;
                changed = true;
            }
            if (changed) importer.SaveAndReimport();
        }

        private static Dictionary<string, Mesh> LoadFbxMeshes(string fbxPath)
        {
            ConfigureFbxImportSettings(fbxPath);
            var map = new Dictionary<string, Mesh>();
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(fbxPath);
            foreach (Object asset in assets)
            {
                if (asset is Mesh m && !map.ContainsKey(m.name))
                {
                    map[m.name] = m;
                }
            }
            return map;
        }

        private static Mesh GetMesh(Dictionary<string, Mesh> map, string name)
        {
            return map != null && map.TryGetValue(name, out Mesh m) ? m : null;
        }

        private static GameObject AttachFbxMesh(Transform parent, string name, Mesh mesh, Vector3 localPos, Quaternion localRot, Material[] materials)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = localRot;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterials = materials;
            return go;
        }

        private static void ConfigurePlayerSettings()
        {
            PlayerSettings.companyName = "StrikeElevenStudio";
            PlayerSettings.productName = "StrikeEleven Online";
            PlayerSettings.runInBackground = true;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
        }

        private static void SaveReusablePrefabs(GameObject ballGo, TeamManager homeTeam, TeamManager awayTeam)
        {
            string prefabDir = RootPath + "/Prefabs";
            if (ballGo != null)
            {
                PrefabUtility.SaveAsPrefabAsset(ballGo, $"{prefabDir}/Ball.prefab");
            }
            PlayerAgent homeSample = homeTeam != null ? homeTeam.FindByRole(PlayerRole.Forward) : null;
            if (homeSample != null)
            {
                PrefabUtility.SaveAsPrefabAsset(homeSample.gameObject, $"{prefabDir}/Player_Home.prefab");
            }
            PlayerAgent awaySample = awayTeam != null ? awayTeam.FindByRole(PlayerRole.Forward) : null;
            if (awaySample != null)
            {
                PrefabUtility.SaveAsPrefabAsset(awaySample.gameObject, $"{prefabDir}/Player_Away.prefab");
            }
        }

        private static void MarkDirtyRecursive(
            MatchManager mm, TeamManager home, TeamManager away, BallPhysics ball,
            MatchHUD hud, GoalReplayRecorder replay, CrowdCelebrator crowd)
        {
            EditorUtility.SetDirty(mm);
            EditorUtility.SetDirty(home);
            EditorUtility.SetDirty(away);
            EditorUtility.SetDirty(ball);
            EditorUtility.SetDirty(hud);
            EditorUtility.SetDirty(replay);
            EditorUtility.SetDirty(crowd);

            foreach (var p in home.Players)
            {
                EditorUtility.SetDirty(p);
                EditorUtility.SetDirty(p.Actions);
                var anim = p.GetComponent<ArticulatedPlayerAnimator>();
                if (anim != null) EditorUtility.SetDirty(anim);
            }
            foreach (var p in away.Players)
            {
                EditorUtility.SetDirty(p);
                EditorUtility.SetDirty(p.Actions);
                var anim = p.GetComponent<ArticulatedPlayerAnimator>();
                if (anim != null) EditorUtility.SetDirty(anim);
            }
        }

        private static void EnsureFolders()
        {
            string[] dirs =
            {
                RootPath + "/Scenes",
                RootPath + "/Materials",
                RootPath + "/ScriptableObjects",
                RootPath + "/Prefabs",
                RootPath + "/Models",
                RootPath + "/Fonts",
                RootPath + "/Textures"
            };
            foreach (string dir in dirs)
            {
                if (AssetDatabase.IsValidFolder(dir)) continue;
                string parent = Path.GetDirectoryName(dir)?.Replace("\\", "/");
                string leaf = Path.GetFileName(dir);
                if (!string.IsNullOrEmpty(parent) && !string.IsNullOrEmpty(leaf))
                    AssetDatabase.CreateFolder(parent, leaf);
            }
        }

        private static void SetupTagsAndLayers()
        {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (assets == null || assets.Length == 0) return;

            var tagManager = new SerializedObject(assets[0]);
            var tagsProp = tagManager.FindProperty("tags");
            foreach (string t in new[] { "Ball", "PlayerHome", "PlayerAway", "GoalHome", "GoalAway" })
                AddTagIfMissing(tagsProp, t);

            var layersProp = tagManager.FindProperty("layers");
            SetLayer(layersProp, 6, "Pitch");
            SetLayer(layersProp, 7, "Ball");
            SetLayer(layersProp, 8, "Player");
            SetLayer(layersProp, 9, "GoalNet");
            SetLayer(layersProp, 10, "GoalTrigger");
            SetLayer(layersProp, 11, "Boundary");

            tagManager.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AddTagIfMissing(SerializedProperty tagsProp, string tag)
        {
            for (int i = 0; i < tagsProp.arraySize; i++)
                if (tagsProp.GetArrayElementAtIndex(i).stringValue == tag) return;
            int idx = tagsProp.arraySize;
            tagsProp.InsertArrayElementAtIndex(idx);
            tagsProp.GetArrayElementAtIndex(idx).stringValue = tag;
        }

        private static void SetLayer(SerializedProperty layersProp, int index, string name)
        {
            if (index >= 0 && index < layersProp.arraySize)
                layersProp.GetArrayElementAtIndex(index).stringValue = name;
        }

        private static void ConfigureCollisionMatrix()
        {
            int triggerLayer = LayerMask.NameToLayer("GoalTrigger");
            int ballLayer = LayerMask.NameToLayer("Ball");
            if (triggerLayer < 0 || ballLayer < 0) return;
            for (int layer = 0; layer < 32; layer++)
                Physics.IgnoreLayerCollision(triggerLayer, layer, layer != ballLayer);
        }

        private static T CreateOrLoadAsset<T>(string path) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }
            return asset;
        }

        private static Texture2D CreateOrLoadBallTexture(string path)
        {
            if (!File.Exists(path))
            {
                const int w = 256;
                const int h = 128;
                var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        bool band = ((x / 32) + (y / 32)) % 2 == 0;
                        float cx = (x % 32) - 16f;
                        float cy = (y % 32) - 16f;
                        bool spot = (cx * cx + cy * cy) < 58f && band;
                        tex.SetPixel(x, y, spot ? Palette.DarkHair : Palette.BallWhite);
                    }
                }
                tex.Apply();
                File.WriteAllBytes(path, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Texture2D CreateOrLoadNetTexture(string path)
        {
            if (!File.Exists(path))
            {
                const int s = 64;
                var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
                Color clear = new Color(Palette.ChalkWhite.r, Palette.ChalkWhite.g, Palette.ChalkWhite.b, 0.08f);
                Color thread = new Color(Palette.ChalkWhite.r, Palette.ChalkWhite.g, Palette.ChalkWhite.b, 0.78f);
                for (int y = 0; y < s; y++)
                {
                    for (int x = 0; x < s; x++)
                    {
                        bool grid = (x % 16 < 2) || (y % 16 < 2);
                        tex.SetPixel(x, y, grid ? thread : clear);
                    }
                }
                tex.Apply();
                File.WriteAllBytes(path, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Texture2D CreateOrLoadWhiteRingMaskTexture(string path)
        {
            const int s = 128;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            for (int y = 0; y < s; y++)
            {
                float ny = (y / (float)(s - 1)) * 2f - 1f;
                for (int x = 0; x < s; x++)
                {
                    float nx = (x / (float)(s - 1)) * 2f - 1f;
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    float alpha = 0f;
                    if (r >= 0.60f && r < 0.72f)
                    {
                        alpha = Mathf.Lerp(0f, 0.72f, (r - 0.60f) / 0.12f);
                    }
                    else if (r >= 0.72f && r <= 0.88f)
                    {
                        alpha = 1f;
                    }
                    else if (r > 0.88f && r <= 0.97f)
                    {
                        alpha = Mathf.Lerp(1f, 0f, (r - 0.88f) / 0.09f);
                    }
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Texture2D CreateOrLoadSoftSparkTexture(string path)
        {
            const int s = 64;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            for (int y = 0; y < s; y++)
            {
                float ny = (y / (float)(s - 1)) * 2f - 1f;
                for (int x = 0; x < s; x++)
                {
                    float nx = (x / (float)(s - 1)) * 2f - 1f;
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    float alpha = Mathf.Clamp01(1f - r);
                    alpha = alpha * alpha;
                    float core = Mathf.Clamp01(1f - r * 2.1f);
                    float rgb = Mathf.Lerp(0.95f, 1f, core);
                    tex.SetPixel(x, y, new Color(rgb, rgb, rgb, alpha));
                }
            }
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Texture2D CreateOrLoadActiveRingTexture(string path)
        {
            const int s = 128;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            for (int y = 0; y < s; y++)
            {
                float ny = (y / (float)(s - 1)) * 2f - 1f;
                for (int x = 0; x < s; x++)
                {
                    float nx = (x / (float)(s - 1)) * 2f - 1f;
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    float alpha = 0f;
                    if (r >= 0.66f && r < 0.73f)
                    {
                        alpha = Mathf.Lerp(0f, 0.55f, (r - 0.66f) / 0.07f);
                    }
                    else if (r >= 0.73f && r <= 0.90f)
                    {
                        alpha = 0.95f;
                    }
                    else if (r > 0.90f && r <= 0.96f)
                    {
                        alpha = Mathf.Lerp(0.95f, 0f, (r - 0.90f) / 0.06f);
                    }

                    // Forward directional chevron arrow at +Y (maps to +Z forward when Quad rotated 90 deg X)
                    if (ny >= 0.76f && ny <= 0.98f)
                    {
                        float halfW = (1f - (ny - 0.76f) / 0.22f) * 0.16f;
                        if (Mathf.Abs(nx) <= halfW)
                        {
                            alpha = Mathf.Max(alpha, 0.98f);
                        }
                    }

                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Texture2D CreateOrLoadAdBoardTexture(string path)
        {
            const int w = 256;
            const int h = 64;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
            {
                bool isTrim = y < 6 || y >= h - 6;
                for (int x = 0; x < w; x++)
                {
                    if (isTrim)
                    {
                        tex.SetPixel(x, y, Palette.DarkHair);
                        continue;
                    }
                    int stripe = (x + y / 2) % 128;
                    Color c = Palette.HomeSecondary;
                    if (stripe < 14) c = Palette.AccentGold;
                    else if (stripe >= 18 && stripe < 28) c = Palette.ActiveRing;
                    else if (stripe >= 48 && stripe < 82) c = Palette.HomePrimary;
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Texture2D CreateOrLoadMicroGrassTexture(string path)
        {
            const int s = 256;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            var rng = new System.Random(1337);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float fine = 0.88f + (float)rng.NextDouble() * 0.12f;
                    float blade = 0.94f + 0.06f * Mathf.Sin(x * 0.45f + y * 0.15f);
                    float v = Mathf.Clamp(fine * blade, 0.85f, 1.0f);
                    tex.SetPixel(x, y, new Color(v * 0.97f, v, v * 0.95f, 1f));
                }
            }
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.mipmapEnabled = true;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Material CreateOrLoadUnlitTransparentMat(string name, Color color, Texture2D mainTex)
        {
            string path = $"{RootPath}/Materials/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader unlitShader = Shader.Find("Universal Render Pipeline/Unlit");
            if (unlitShader == null) unlitShader = Shader.Find("Universal Render Pipeline/Lit");
            if (mat == null)
            {
                mat = new Material(unlitShader);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.shader = unlitShader;
            mat.SetColor("_BaseColor", color);
            if (mainTex != null) mat.SetTexture("_BaseMap", mainTex);
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = 3000;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateOrLoadUrpMat(string name, Color color, float smoothness, bool emission = false, Texture2D mainTex = null)
        {
            string path = $"{RootPath}/Materials/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Smoothness", smoothness);
            if (mainTex != null) mat.SetTexture("_BaseMap", mainTex);
            if (emission)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", color * 1.1f);
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateOrLoadUrpTransparentMat(string name, Color color, Texture2D mainTex, Vector2 tiling)
        {
            var mat = CreateOrLoadUrpMat(name, color, 0.1f, emission: false, mainTex: mainTex);
            if (mainTex != null) mat.SetTextureScale("_BaseMap", tiling);
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.renderQueue = 3000;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static PhysicsMaterial CreateOrLoadPhysicsMat(
            string name, float dynamicFriction, float staticFriction, float bounciness, PhysicsMaterialCombine bounceCombine)
        {
            string path = $"{RootPath}/Materials/{name}.asset";
            var pm = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path);
            if (pm == null)
            {
                pm = new PhysicsMaterial(name);
                AssetDatabase.CreateAsset(pm, path);
            }
            pm.dynamicFriction = dynamicFriction;
            pm.staticFriction = staticFriction;
            pm.bounciness = bounciness;
            pm.frictionCombine = PhysicsMaterialCombine.Average;
            pm.bounceCombine = bounceCombine;
            EditorUtility.SetDirty(pm);
            return pm;
        }

        private static Sprite CreateOrLoadWhiteFillSprite(string assetPath)
        {
            if (!File.Exists(assetPath))
            {
                var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                var pixels = new Color[16];
                for (int i = 0; i < pixels.Length; i++) pixels[i] = Palette.HudText;
                tex.SetPixels(pixels);
                tex.Apply();
                File.WriteAllBytes(assetPath, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            }
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null && importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static VolumeProfile CreateOrLoadPostProfile(string path)
        {
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, path);
            }
            if (!profile.TryGet(out Tonemapping tonemapping)) tonemapping = profile.Add<Tonemapping>(true);
            tonemapping.mode.overrideState = true;
            tonemapping.mode.value = TonemappingMode.ACES;
            if (!profile.TryGet(out Bloom bloom)) bloom = profile.Add<Bloom>(true);
            bloom.threshold.overrideState = true;
            bloom.threshold.value = 1.15f;
            bloom.intensity.overrideState = true;
            bloom.intensity.value = 0.22f;
            if (!profile.TryGet(out ColorAdjustments colorAdj)) colorAdj = profile.Add<ColorAdjustments>(true);
            colorAdj.contrast.overrideState = true;
            colorAdj.contrast.value = 12f;
            colorAdj.saturation.overrideState = true;
            colorAdj.saturation.value = 12f;
            if (!profile.TryGet(out Vignette vignette)) vignette = profile.Add<Vignette>(true);
            vignette.intensity.overrideState = true;
            vignette.intensity.value = 0.18f;
            vignette.smoothness.overrideState = true;
            vignette.smoothness.value = 0.45f;
            EditorUtility.SetDirty(profile);
            return profile;
        }

        private static Texture2D LoadTextureAsset(string path, bool isNormalMap)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return null;
            bool changed = false;
            TextureImporterType desiredType = isNormalMap ? TextureImporterType.NormalMap : TextureImporterType.Default;
            if (importer.textureType != desiredType) { importer.textureType = desiredType; changed = true; }
            if (importer.wrapMode != TextureWrapMode.Repeat) { importer.wrapMode = TextureWrapMode.Repeat; changed = true; }
            if (importer.sRGBTexture == isNormalMap) { importer.sRGBTexture = !isNormalMap; changed = true; }
            if (!importer.mipmapEnabled) { importer.mipmapEnabled = true; changed = true; }
            if (changed) importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Material CreateOrLoadPanoramicSkybox(string hdrPath, string matPath)
        {
            var importer = AssetImporter.GetAtPath(hdrPath) as TextureImporter;
            if (importer == null) return null;
            if (importer.textureShape != TextureImporterShape.Texture2D || importer.sRGBTexture)
            {
                importer.textureShape = TextureImporterShape.Texture2D;
                importer.sRGBTexture = false;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }
            Texture hdrTex = AssetDatabase.LoadAssetAtPath<Texture>(hdrPath);
            Shader skyShader = Shader.Find("Skybox/Panoramic");
            if (hdrTex == null || skyShader == null) return null;

            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(skyShader);
                AssetDatabase.CreateAsset(mat, matPath);
            }
            mat.shader = skyShader;
            mat.SetTexture("_MainTex", hdrTex);
            mat.SetFloat("_Exposure", 0.92f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateOrLoadTurfPbrMat(string name, Color tint, Texture2D diff, Texture2D norm, Vector2 tiling, float whitenFactor = 0.35f)
        {
            Color baseCol = whitenFactor > 0f && diff != null ? Color.Lerp(tint, Color.white, whitenFactor) : tint;
            var mat = CreateOrLoadUrpMat(name, baseCol, 0.04f, false, diff);
            if (diff != null) mat.SetTextureScale("_BaseMap", tiling);
            if (norm != null)
            {
                mat.SetTexture("_BumpMap", norm);
                mat.SetTextureScale("_BumpMap", tiling);
                mat.SetFloat("_BumpScale", 0.35f);
                mat.EnableKeyword("_NORMALMAP");
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateOrLoadMetallicMat(string name, Color color, float metallic, float smoothness, bool emission = false)
        {
            var mat = CreateOrLoadUrpMat(name, color, smoothness, emission);
            mat.SetFloat("_Metallic", metallic);
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static TMP_FontAsset CreateOrLoadVietnameseTmpFont(string ttfPath, string assetPath)
        {
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
            if (existing != null && existing.HasCharacter('Ơ') && existing.HasCharacter('Ư') && existing.HasCharacter('Đ'))
            {
                EnsureTmpFallback(existing);
                return existing;
            }

            var importer = AssetImporter.GetAtPath(ttfPath) as TrueTypeFontImporter;
            if (importer == null)
            {
                Debug.LogWarning($"[StrikeEleven] Missing Vietnamese font at {ttfPath}, falling back to LiberationSans SDF.");
                return Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            }

            bool dirty = false;
            if (!importer.includeFontData) { importer.includeFontData = true; dirty = true; }
            if (dirty) importer.SaveAndReimport();

            Font sourceFont = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
            if (sourceFont == null)
            {
                return Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            }

            if (existing != null)
            {
                AssetDatabase.DeleteAsset(assetPath);
            }

            TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(
                sourceFont, 48, 5, GlyphRenderMode.SDFAA, 2048, 2048, AtlasPopulationMode.Dynamic, enableMultiAtlasSupport: true);
            if (fontAsset == null)
            {
                return Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            }

            fontAsset.name = "BeVietnamPro_VI_SDF";
            fontAsset.TryAddCharacters(VietnameseStrings.FullVietnameseCharset, out string missing);
            if (!string.IsNullOrEmpty(missing))
            {
                Debug.LogWarning($"[StrikeEleven] Missing glyphs in BeVietnamPro_VI_SDF: '{missing}'");
            }

            AssetDatabase.CreateAsset(fontAsset, assetPath);
            if (fontAsset.material != null)
            {
                fontAsset.material.name = fontAsset.name + " Material";
                AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
            }
            if (fontAsset.atlasTextures != null)
            {
                for (int i = 0; i < fontAsset.atlasTextures.Length; i++)
                {
                    if (fontAsset.atlasTextures[i] != null)
                    {
                        fontAsset.atlasTextures[i].name = $"{fontAsset.name} Atlas {i}";
                        AssetDatabase.AddObjectToAsset(fontAsset.atlasTextures[i], fontAsset);
                    }
                }
            }
            EditorUtility.SetDirty(fontAsset);
            AssetDatabase.SaveAssets();
            EnsureTmpFallback(fontAsset);
            return fontAsset;
        }

        private static void EnsureTmpFallback(TMP_FontAsset viFont)
        {
            if (viFont == null || TMP_Settings.instance == null) return;
            var fallbacks = TMP_Settings.fallbackFontAssets;
            if (fallbacks == null) return;
            if (!fallbacks.Contains(viFont))
            {
                fallbacks.Add(viFont);
                EditorUtility.SetDirty(TMP_Settings.instance);
            }
        }

        private static void BuildLightingAndVolume(VolumeProfile postProfile, Material skyboxMat)
        {
            var sunGo = new GameObject("SunLight");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = Palette.SunWarm;
            sun.intensity = 1.45f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.78f;
            sunGo.transform.rotation = Quaternion.Euler(46f, -32f, 0f);

            if (skyboxMat != null)
            {
                RenderSettings.skybox = skyboxMat;
            }
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Color.Lerp(Palette.SkyHorizon, Color.white, 0.35f);
            RenderSettings.ambientEquatorColor = Color.Lerp(Palette.SunWarm, Palette.FogCool, 0.45f);
            RenderSettings.ambientGroundColor = Color.Lerp(Palette.TurfDark, Palette.HudBorder, 0.40f);
            RenderSettings.ambientIntensity = 1.0f;
            RenderSettings.fog = true;
            RenderSettings.fogColor = Palette.FogCool;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 74f;
            RenderSettings.fogEndDistance = 165f;

            var volumeGo = new GameObject("GlobalVolume");
            var volume = volumeGo.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = postProfile;
        }

        private static CrowdCelebrator BuildStadiumArena(
            PitchConfigSO pitch, Material standMat, Material roofMat, Material adMat, Material poleMat, Material lampMat,
            Material skinMat, Material hairMat,
            Dictionary<string, Mesh> standMeshes, Dictionary<string, Mesh> towerMeshes, Dictionary<string, Mesh> specMeshes)
        {
            var root = new GameObject("Stadium_Arena");
            var crowd = root.AddComponent<CrowdCelebrator>();
            var spectators = new List<Transform>();

            var matHomeSpec = CreateOrLoadUrpMat("Mat_HomeJersey", Palette.HomePrimary, 0.25f);
            var matAwaySpec = CreateOrLoadUrpMat("Mat_AwayJersey", Palette.AwayPrimary, 0.25f);
            var matGoldSpec = CreateOrLoadUrpMat("Mat_HomeGk", Palette.HomeGk, 0.25f);
            var matPants = CreateOrLoadUrpMat("Mat_SpecPants", Palette.HudBorder, 0.15f);
            matHomeSpec.enableInstancing = true;
            matAwaySpec.enableInstancing = true;
            matGoldSpec.enableInstancing = true;
            skinMat.enableInstancing = true;
            hairMat.enableInstancing = true;
            matPants.enableInstancing = true;
            EditorUtility.SetDirty(matHomeSpec);
            EditorUtility.SetDirty(matAwaySpec);
            EditorUtility.SetDirty(matGoldSpec);
            EditorUtility.SetDirty(skinMat);
            EditorUtility.SetDirty(hairMat);
            EditorUtility.SetDirty(matPants);

            // Bien quang cao LED xung quanh san (dong kin 4 goc)
            float adDistZ = pitch.HalfWidth + 3.0f;
            float adDistX = pitch.HalfLength + 4.8f;
            CreateDecorCube(root.transform, "AdBoard_North", new Vector3(0f, 0.5f, adDistZ), new Vector3(pitch.HalfLength * 2f + 9.95f, 1.0f, 0.35f), adMat);
            CreateDecorCube(root.transform, "AdBoard_South", new Vector3(0f, 0.5f, -adDistZ), new Vector3(pitch.HalfLength * 2f + 9.95f, 1.0f, 0.35f), adMat);
            CreateDecorCube(root.transform, "AdBoard_West", new Vector3(-adDistX, 0.5f, 0f), new Vector3(0.35f, 1.0f, pitch.HalfWidth * 2f + 6.35f), adMat);
            CreateDecorCube(root.transform, "AdBoard_East", new Vector3(adDistX, 0.5f, 0f), new Vector3(0.35f, 1.0f, pitch.HalfWidth * 2f + 6.35f), adMat);

            Mesh standMesh = GetMesh(standMeshes, "StadiumStand_Canopy");
            Mesh towerMesh = GetMesh(towerMeshes, "FloodlightTower_3D");
            Mesh sitMesh = GetMesh(specMeshes, "Spectator_Sit");
            Mesh cheerMesh = GetMesh(specMeshes, "Spectator_Cheer");
            Mesh scarfMesh = GetMesh(specMeshes, "Spectator_Scarf");
            bool useMeshFans = sitMesh != null && cheerMesh != null && scarfMesh != null;

            const int sectionCount = 16;
            Transform[] sectionPivots = null;
            float[] sectionAzimuths = null;
            int totalFans = 0;
            if (useMeshFans)
            {
                sectionPivots = new Transform[sectionCount];
                sectionAzimuths = new float[sectionCount];
                for (int i = 0; i < sectionCount; i++)
                {
                    var secGo = new GameObject($"CrowdSection_{i}");
                    secGo.transform.SetParent(root.transform, false);
                    sectionPivots[i] = secGo.transform;
                    sectionAzimuths[i] = -Mathf.PI + ((i + 0.5f) / sectionCount) * (Mathf.PI * 2f);
                }
            }

            // Submesh order differs between Sit ([Jersey, Skin, Accent]) and Cheer/Scarf ([Accent, Jersey, Skin])
            Material[] homeFanMatsSit = { matHomeSpec, skinMat, matPants };
            Material[] awayFanMatsSit = { matAwaySpec, skinMat, matPants };
            Material[] neutralFanMatsSit = { matGoldSpec, skinMat, hairMat };
            Material[] homeFanMatsStand = { matPants, matHomeSpec, skinMat };
            Material[] awayFanMatsStand = { matPants, matAwaySpec, skinMat };
            Material[] neutralFanMatsStand = { hairMat, matGoldSpec, skinMat };
            Mesh[] fanMeshes = { sitMesh, cheerMesh, scarfMesh };

            float[] tierHeights = { 0.85f, 2.30f, 3.75f };
            float[] tierDepths = { -2.1f, 0f, 2.1f };
            var rng = new System.Random(2026);

            void AddFan(Vector3 pos, float yaw, byte teamBucket)
            {
                if (useMeshFans)
                {
                    float az = Mathf.Atan2(pos.z, pos.x);
                    int secIdx = Mathf.Clamp(Mathf.FloorToInt(((az + Mathf.PI) / (Mathf.PI * 2f)) * sectionCount), 0, sectionCount - 1);
                    int roll = rng.Next(100);
                    int variant = roll < 42 ? 0 : (roll < 76 ? 1 : 2);
                    Material[] mats = variant == 0
                        ? (teamBucket == 0 ? homeFanMatsSit : (teamBucket == 1 ? awayFanMatsSit : neutralFanMatsSit))
                        : (teamBucket == 0 ? homeFanMatsStand : (teamBucket == 1 ? awayFanMatsStand : neutralFanMatsStand));
                    var fanGo = AttachFbxMesh(
                        sectionPivots[secIdx],
                        $"Fan_{totalFans}",
                        fanMeshes[variant],
                        pos,
                        Quaternion.Euler(0f, yaw + ((float)rng.NextDouble() - 0.5f) * 8f, 0f),
                        mats);
                    var mr = fanGo.GetComponent<MeshRenderer>();
                    if (mr != null)
                    {
                        mr.shadowCastingMode = ShadowCastingMode.Off;
                        mr.receiveShadows = true;
                    }
                    totalFans++;
                }
                else
                {
                    Material sm = teamBucket == 0 ? matHomeSpec : (teamBucket == 1 ? matAwaySpec : matGoldSpec);
                    var sp = CreateDecorCube(root.transform, $"Spec_{spectators.Count}", pos + Vector3.up * 0.52f, new Vector3(0.75f, 1.04f, 0.65f), sm);
                    spectators.Add(sp.transform);
                }
            }

            if (standMesh != null)
            {
                // StadiumStand_Canopy submesh order: [Mat_StandConcrete, Mat_RoofMetal, Mat_AccentTrim]
                Material[] standMats = { standMat, roofMat, matHomeSpec };
                float zNorthCenter = pitch.HalfWidth + 8.5f;
                foreach (float sx in new[] { -16f, 0f, 16f })
                {
                    AttachFbxMesh(root.transform, $"StandCanopy_North_{sx:F0}", standMesh,
                        new Vector3(sx, 0f, zNorthCenter), Quaternion.Euler(0f, 180f, 0f), standMats);
                }

                // North main broadcast stand (3 tiers)
                for (int tier = 0; tier < 3; tier++)
                {
                    float y = tierHeights[tier];
                    float zSpec = zNorthCenter + tierDepths[tier];
                    for (float x = -pitch.HalfLength + 0.8f; x <= pitch.HalfLength - 0.8f; x += 1.45f)
                    {
                        byte bucket = x < -4f ? (byte)(rng.Next(5) == 0 ? 2 : 0)
                            : x > 4f ? (byte)(rng.Next(5) == 0 ? 2 : 1)
                            : (byte)(rng.Next(3));
                        AddFan(new Vector3(x, y, zSpec + ((float)rng.NextDouble() - 0.5f) * 0.35f), 180f, bucket);
                    }
                }

                // West & East End stands
                float xEndCenter = pitch.HalfLength + 10.5f;
                foreach (float sx in new[] { -1f, 1f })
                {
                    Quaternion endRot = Quaternion.Euler(0f, sx < 0f ? 90f : -90f, 0f);
                    float yaw = sx < 0f ? 90f : -90f;
                    foreach (float sz in new[] { -8f, 8f })
                    {
                        AttachFbxMesh(root.transform, $"StandCanopy_End_{sx}_{sz:F0}", standMesh,
                            new Vector3(sx * xEndCenter, 0f, sz), endRot, standMats);
                    }

                    for (int tier = 0; tier < 3; tier++)
                    {
                        float y = tierHeights[tier];
                        float xSpec = sx * (xEndCenter + tierDepths[tier]);
                        for (float z = -pitch.HalfWidth + 0.8f; z <= pitch.HalfWidth - 0.8f; z += 1.55f)
                        {
                            byte bucket = sx < 0f ? (byte)(rng.Next(6) == 0 ? 2 : 0) : (byte)(rng.Next(6) == 0 ? 2 : 1);
                            AddFan(new Vector3(xSpec + ((float)rng.NextDouble() - 0.5f) * 0.3f, y, z), yaw, bucket);
                        }
                    }
                }
            }
            else
            {
                for (int tier = 0; tier < 3; tier++)
                {
                    float y = 0.8f + tier * 1.45f;
                    float zNorth = pitch.HalfWidth + 6.0f + tier * 2.1f;
                    CreateDecorCube(root.transform, $"Stand_North_T{tier}", new Vector3(0f, y * 0.5f, zNorth), new Vector3(pitch.HalfLength * 2f + 12f, y, 2.0f), standMat);
                    for (float x = -pitch.HalfLength; x <= pitch.HalfLength; x += 2.2f)
                    {
                        AddFan(new Vector3(x, y, zNorth), 180f, (byte)((Mathf.RoundToInt(x) + tier) % 3));
                    }
                }
            }

            // 4 cot den pha san van dong 4 goc
            float fx = pitch.HalfLength + 7.2f;
            float fz = pitch.HalfWidth + 6.2f;
            foreach (float sx in new[] { -1f, 1f })
            {
                foreach (float sz in new[] { -1f, 1f })
                {
                    Vector3 towerPos = new Vector3(sx * fx, 0f, sz * fz);
                    if (towerMesh != null)
                    {
                        Vector3 toCenter = new Vector3(-towerPos.x, 0f, -towerPos.z).normalized;
                        // FloodlightTower_3D submesh order: [Mat_StandConcrete, Mat_PoleSteel, Mat_LampGlow]
                        AttachFbxMesh(root.transform, $"FloodlightTower_{sx}_{sz}", towerMesh,
                            towerPos, Quaternion.LookRotation(toCenter, Vector3.up), new[] { standMat, poleMat, lampMat });
                    }
                    else
                    {
                        CreateDecorCube(root.transform, $"FloodPole_{sx}_{sz}", new Vector3(sx * fx, 8.5f, sz * fz), new Vector3(0.6f, 17f, 0.6f), poleMat);
                        CreateDecorCube(root.transform, $"FloodHead_{sx}_{sz}", new Vector3(sx * fx, 17.3f, sz * fz), new Vector3(2.8f, 1.2f, 1.4f), lampMat);
                    }
                }
            }

            if (useMeshFans)
            {
                crowd.ConfigureSectionCrowd(sectionPivots, sectionAzimuths, totalFans);
            }
            else
            {
                crowd.RegisterSpectators(spectators);
            }
            return crowd;
        }

        private static GameObject CreateDecorCube(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        private static ParticleSystem BuildGoalConfetti(Transform parent, Material mat)
        {
            var go = new GameObject("GoalConfetti");
            go.transform.SetParent(parent);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 0.6f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 1.6f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(5f, 11f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.18f, 0.34f);
            main.startColor = new ParticleSystem.MinMaxGradient(Palette.AccentGold, Palette.ActiveRing);
            main.gravityModifier = 0.8f;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 45) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 35f;
            shape.radius = 0.4f;
            go.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
            go.GetComponent<ParticleSystemRenderer>().sharedMaterial = mat;
            return ps;
        }

        private static ParticleSystem BuildKickImpactBurst(Transform parent, Texture2D sparkTex)
        {
            var go = new GameObject("KickImpactBurst");
            go.transform.SetParent(parent, false);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.duration = 0.5f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.18f, 0.38f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(4.0f, 11.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.10f, 0.24f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.42f, 0.12f, 1f), Palette.AccentGold);
            main.gravityModifier = 0.65f;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0.05f));

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 32f;
            shape.radius = 0.18f;

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            Shader sparkShader = Shader.Find("Sprites/Default");
            if (sparkShader != null)
            {
                string sparkMatPath = RootPath + "/Materials/Mat_KickSpark.mat";
                var sparkMat = AssetDatabase.LoadAssetAtPath<Material>(sparkMatPath);
                if (sparkMat == null)
                {
                    sparkMat = new Material(sparkShader);
                    AssetDatabase.CreateAsset(sparkMat, sparkMatPath);
                }
                sparkMat.shader = sparkShader;
                if (sparkTex != null) sparkMat.SetTexture("_MainTex", sparkTex);
                EditorUtility.SetDirty(sparkMat);
                renderer.sharedMaterial = sparkMat;
            }
            return ps;
        }

        private static Transform BuildGroundEffectRing(Transform parent, string name, Material mat, float scale)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(0f, 0.04f, 0f);
            go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            go.transform.localScale = new Vector3(scale, scale, 1f);
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.SetActive(false);
            return go.transform;
        }

        private static void BuildPitch(
            PitchConfigSO pitch, Material turfLight, Material turfDark, Material surround, Material lineMat, PhysicsMaterial pmPitch)
        {
            var root = new GameObject("Pitch_Environment");
            var floorCol = new GameObject("PitchCollider");
            floorCol.transform.SetParent(root.transform);
            floorCol.layer = LayerMask.NameToLayer("Pitch");
            var box = floorCol.AddComponent<BoxCollider>();
            box.center = new Vector3(0f, -0.5f, 0f);
            box.size = new Vector3(pitch.HalfLength * 2f + 16f, 1f, pitch.HalfWidth * 2f + 16f);
            box.material = pmPitch;

            CreateDecorCube(root.transform, "SurroundGrass", new Vector3(0f, -0.06f, 0f), new Vector3(pitch.HalfLength * 2f + 26f, 0.1f, pitch.HalfWidth * 2f + 26f), surround);

            int stripes = 12;
            float stripeWidth = (pitch.HalfLength * 2f) / stripes;
            for (int i = 0; i < stripes; i++)
            {
                float x = -pitch.HalfLength + stripeWidth * (i + 0.5f);
                CreateDecorCube(root.transform, $"TurfStripe_{i}", new Vector3(x, -0.01f, 0f), new Vector3(stripeWidth, 0.02f, pitch.HalfWidth * 2f), i % 2 == 0 ? turfLight : turfDark);
            }

            float w = 0.16f;
            CreateDecorCube(root.transform, "Line_Center", new Vector3(0f, 0.015f, 0f), new Vector3(w, 0.01f, pitch.HalfWidth * 2f), lineMat);
            CreateDecorCube(root.transform, "Line_Top", new Vector3(0f, 0.015f, pitch.HalfWidth), new Vector3(pitch.HalfLength * 2f, 0.01f, w), lineMat);
            CreateDecorCube(root.transform, "Line_Bottom", new Vector3(0f, 0.015f, -pitch.HalfWidth), new Vector3(pitch.HalfLength * 2f, 0.01f, w), lineMat);
            CreateDecorCube(root.transform, "Line_Left", new Vector3(-pitch.HalfLength, 0.015f, 0f), new Vector3(w, 0.01f, pitch.HalfWidth * 2f), lineMat);
            CreateDecorCube(root.transform, "Line_Right", new Vector3(pitch.HalfLength, 0.015f, 0f), new Vector3(w, 0.01f, pitch.HalfWidth * 2f), lineMat);

            BuildCenterCircle(root.transform, pitch.CenterCircleRadius, w, lineMat);
            BuildBoxLines(root.transform, pitch, -1f, w, lineMat);
            BuildBoxLines(root.transform, pitch, 1f, w, lineMat);
            CreateSpot(root.transform, "Spot_Center", Vector3.zero, 0.45f, lineMat);
            CreateSpot(root.transform, "Spot_PenaltyHome", new Vector3(-pitch.HalfLength + 5.2f, 0f, 0f), 0.36f, lineMat);
            CreateSpot(root.transform, "Spot_PenaltyAway", new Vector3(pitch.HalfLength - 5.2f, 0f, 0f), 0.36f, lineMat);
        }

        private static void BuildCenterCircle(Transform parent, float radius, float lineWidth, Material mat)
        {
            var circleRoot = new GameObject("CenterCircle");
            circleRoot.transform.SetParent(parent);
            const int segments = 32;
            float segLen = (2f * Mathf.PI * radius / segments) * 1.06f;
            for (int i = 0; i < segments; i++)
            {
                float angle = (i / (float)segments) * Mathf.PI * 2f;
                var seg = CreateDecorCube(circleRoot.transform, $"CircleSeg_{i}", new Vector3(Mathf.Cos(angle) * radius, 0.015f, Mathf.Sin(angle) * radius), new Vector3(lineWidth, 0.01f, segLen), mat);
                seg.transform.rotation = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f);
            }
        }

        private static void BuildBoxLines(Transform parent, PitchConfigSO pitch, float sideSign, float w, Material mat)
        {
            float frontX = sideSign * (pitch.HalfLength - pitch.PenaltyBoxLength);
            float midX = sideSign * (pitch.HalfLength - pitch.PenaltyBoxLength * 0.5f);
            float halfZ = pitch.PenaltyBoxWidth * 0.5f;
            CreateDecorCube(parent, $"BoxFront_{sideSign}", new Vector3(frontX, 0.015f, 0f), new Vector3(w, 0.01f, pitch.PenaltyBoxWidth), mat);
            CreateDecorCube(parent, $"BoxTop_{sideSign}", new Vector3(midX, 0.015f, halfZ), new Vector3(pitch.PenaltyBoxLength, 0.01f, w), mat);
            CreateDecorCube(parent, $"BoxBot_{sideSign}", new Vector3(midX, 0.015f, -halfZ), new Vector3(pitch.PenaltyBoxLength, 0.01f, w), mat);
        }

        private static void CreateSpot(Transform parent, string name, Vector3 xzPos, float diameter, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.position = new Vector3(xzPos.x, 0.015f, xzPos.z);
            go.transform.localScale = new Vector3(diameter, 0.008f, diameter);
            go.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(go.GetComponent<Collider>());
        }

        private static void BuildArcadeWalls(PitchConfigSO pitch, PhysicsMaterial pmWall)
        {
            var root = new GameObject("ArcadeWalls");
            int layer = LayerMask.NameToLayer("Boundary");
            float wallH = 6f;
            float sideLen = pitch.HalfWidth - pitch.GoalWidth * 0.5f;
            CreateWall(root.transform, "Wall_TopZ", new Vector3(0f, wallH * 0.5f, pitch.HalfWidth + 0.35f), new Vector3(pitch.HalfLength * 2f + 2f, wallH, 0.7f), layer, pmWall);
            CreateWall(root.transform, "Wall_BotZ", new Vector3(0f, wallH * 0.5f, -pitch.HalfWidth - 0.35f), new Vector3(pitch.HalfLength * 2f + 2f, wallH, 0.7f), layer, pmWall);

            foreach (float xSign in new[] { -1f, 1f })
            {
                float wx = xSign * (pitch.HalfLength + 0.35f);
                CreateWall(root.transform, $"Wall_End_{xSign}_Top", new Vector3(wx, wallH * 0.5f, pitch.GoalWidth * 0.5f + sideLen * 0.5f), new Vector3(0.7f, wallH, sideLen), layer, pmWall);
                CreateWall(root.transform, $"Wall_End_{xSign}_Bot", new Vector3(wx, wallH * 0.5f, -pitch.GoalWidth * 0.5f - sideLen * 0.5f), new Vector3(0.7f, wallH, sideLen), layer, pmWall);
                CreateWall(root.transform, $"Wall_End_{xSign}_AboveGoal", new Vector3(wx, pitch.GoalHeight + (wallH - pitch.GoalHeight) * 0.5f, 0f), new Vector3(0.7f, wallH - pitch.GoalHeight, pitch.GoalWidth), layer, pmWall);
            }
        }

        private static void CreateWall(Transform parent, string name, Vector3 pos, Vector3 size, int layer, PhysicsMaterial pm)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.position = pos;
            go.layer = layer;
            var col = go.AddComponent<BoxCollider>();
            col.size = size;
            col.material = pm;
        }

        private static void BuildGoal(
            PitchConfigSO pitch, TeamSide defendingTeam, Material postMat, Material netMat, PhysicsMaterial pmNet, MatchManager mm,
            Dictionary<string, Mesh> goalMeshes)
        {
            float outSign = defendingTeam == TeamSide.Home ? -1f : 1f;
            float goalX = outSign * pitch.HalfLength;
            var root = new GameObject(defendingTeam == TeamSide.Home ? "Goal_Home_Blue" : "Goal_Away_Red");
            root.tag = defendingTeam == TeamSide.Home ? "GoalHome" : "GoalAway";
            int netLayer = LayerMask.NameToLayer("GoalNet");

            float hw = pitch.GoalWidth * 0.5f;
            float t = pitch.PostThickness;
            float d = pitch.GoalDepth;
            float nt = pitch.NetWallThickness;

            Mesh postsMesh = GetMesh(goalMeshes, "GoalFrame_Posts");
            Mesh netMesh = GetMesh(goalMeshes, "GoalFrame_Net");
            bool useFbxVisual = postsMesh != null && netMesh != null;

            CreateSolidPart(root.transform, "Post_L", new Vector3(goalX, pitch.GoalHeight * 0.5f, -hw), new Vector3(t, pitch.GoalHeight, t), postMat, netLayer, pmNet, !useFbxVisual);
            CreateSolidPart(root.transform, "Post_R", new Vector3(goalX, pitch.GoalHeight * 0.5f, hw), new Vector3(t, pitch.GoalHeight, t), postMat, netLayer, pmNet, !useFbxVisual);
            CreateSolidPart(root.transform, "Crossbar", new Vector3(goalX, pitch.GoalHeight, 0f), new Vector3(t, t, pitch.GoalWidth + t), postMat, netLayer, pmNet, !useFbxVisual);

            CreateSolidPart(root.transform, "Net_Back", new Vector3(goalX + outSign * (d + nt * 0.5f), pitch.GoalHeight * 0.5f, 0f), new Vector3(nt, pitch.GoalHeight, pitch.GoalWidth + nt), netMat, netLayer, pmNet, !useFbxVisual);
            CreateSolidPart(root.transform, "Net_Top", new Vector3(goalX + outSign * d * 0.5f, pitch.GoalHeight + nt * 0.5f, 0f), new Vector3(d, nt, pitch.GoalWidth), netMat, netLayer, pmNet, !useFbxVisual);
            CreateSolidPart(root.transform, "Net_SideL", new Vector3(goalX + outSign * d * 0.5f, pitch.GoalHeight * 0.5f, -hw - nt * 0.5f), new Vector3(d, pitch.GoalHeight, nt), netMat, netLayer, pmNet, !useFbxVisual);
            CreateSolidPart(root.transform, "Net_SideR", new Vector3(goalX + outSign * d * 0.5f, pitch.GoalHeight * 0.5f, hw + nt * 0.5f), new Vector3(d, pitch.GoalHeight, nt), netMat, netLayer, pmNet, !useFbxVisual);

            if (useFbxVisual)
            {
                Quaternion goalRot = Quaternion.Euler(0f, defendingTeam == TeamSide.Home ? 90f : -90f, 0f);
                Vector3 visualPos = new Vector3(goalX, 0f, 0f);
                AttachFbxMesh(root.transform, "GoalVisual_Posts", postsMesh, visualPos, goalRot, new[] { postMat });
                AttachFbxMesh(root.transform, "GoalVisual_Net", netMesh, visualPos, goalRot, new[] { netMat });
            }

            var trigGo = new GameObject("GoalTrigger");
            trigGo.transform.SetParent(root.transform);
            trigGo.transform.position = new Vector3(goalX + outSign * (0.22f + d * 0.45f), pitch.GoalHeight * 0.5f, 0f);
            trigGo.layer = LayerMask.NameToLayer("GoalTrigger");
            var trigBox = trigGo.AddComponent<BoxCollider>();
            trigBox.size = new Vector3(d * 0.85f, pitch.GoalHeight * 0.92f, pitch.GoalWidth - 0.3f);
            trigBox.isTrigger = true;
            trigGo.AddComponent<GoalTrigger>().Configure(defendingTeam, mm);
        }

        private static void CreateSolidPart(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat, int layer, PhysicsMaterial pm, bool renderVisual = true)
        {
            GameObject go;
            if (renderVisual)
            {
                go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.GetComponent<Renderer>().sharedMaterial = mat;
            }
            else
            {
                go = new GameObject(name);
                go.AddComponent<BoxCollider>();
            }
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.layer = layer;
            go.GetComponent<BoxCollider>().material = pm;
        }

        private static BallPhysics BuildBall(
            BallPhysicsConfigSO cfg, PitchConfigSO pitch, Material ballMat, Material ballWhiteMat, Material ballBlackMat,
            Material shadowMat, PhysicsMaterial pmBall, Dictionary<string, Mesh> ballMeshes)
        {
            Mesh ballMesh = GetMesh(ballMeshes, "SoccerBall_32Panel");
            GameObject ballGo;
            if (ballMesh != null)
            {
                ballGo = new GameObject("Ball");
                ballGo.transform.position = new Vector3(0f, cfg.Radius + 0.05f, 0f);
                ballGo.transform.localScale = Vector3.one;
                ballGo.AddComponent<MeshFilter>().sharedMesh = ballMesh;
                // SoccerBall_32Panel submesh order: [Mat_BallBlack, Mat_BallWhite]
                ballGo.AddComponent<MeshRenderer>().sharedMaterials = new[] { ballBlackMat, ballWhiteMat };
                var sc = ballGo.AddComponent<SphereCollider>();
                sc.radius = cfg.Radius;
                sc.material = pmBall;
            }
            else
            {
                ballGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                ballGo.name = "Ball";
                ballGo.transform.position = new Vector3(0f, cfg.Radius + 0.05f, 0f);
                ballGo.transform.localScale = Vector3.one * (cfg.Radius * 2f);
                ballGo.GetComponent<Renderer>().sharedMaterial = ballMat;
                ballGo.GetComponent<SphereCollider>().material = pmBall;
            }
            ballGo.tag = "Ball";
            ballGo.layer = LayerMask.NameToLayer("Ball");

            var trail = ballGo.AddComponent<TrailRenderer>();
            trail.time = 0.30f;
            trail.startWidth = 0.22f;
            trail.endWidth = 0.02f;
            trail.emitting = false;
            Shader trailShader = Shader.Find("Sprites/Default");
            if (trailShader != null)
            {
                string trailMatPath = RootPath + "/Materials/Mat_BallTrail.mat";
                var trailMat = AssetDatabase.LoadAssetAtPath<Material>(trailMatPath);
                if (trailMat == null)
                {
                    trailMat = new Material(trailShader);
                    AssetDatabase.CreateAsset(trailMat, trailMatPath);
                }
                EditorUtility.SetDirty(trailMat);
                trail.material = trailMat;
            }
            else
            {
                trail.material = ballMesh != null ? ballWhiteMat : ballMat;
            }

            var shadowGo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            shadowGo.name = "Ball_ShadowBlob";
            shadowGo.transform.position = new Vector3(0f, 0.02f, 0f);
            shadowGo.transform.localScale = new Vector3(0.75f, 0.01f, 0.75f);
            shadowGo.GetComponent<Renderer>().sharedMaterial = shadowMat;
            Object.DestroyImmediate(shadowGo.GetComponent<Collider>());

            var bp = ballGo.AddComponent<BallPhysics>();
            bp.Configure(cfg, pitch, shadowGo.transform, trail);
            return bp;
        }

        private static List<PlayerAgent> SpawnSquad(
            TeamSide side, TeamManager team, TeamManager opp, BallPhysics ball, PitchConfigSO pitch,
            BallPhysicsConfigSO ballCfg, PlayerStatsSO stats, Material skinMat, Material hairMat,
            Material bootMat, Material visorMat, Material eyesMat, Material ringMat, Material runMat,
            Dictionary<string, Mesh> playerMeshes, PhysicsMaterial pmPlayer)
        {
            var root = new GameObject(side == TeamSide.Home ? "Squad_Home" : "Squad_Away");
            var shirtMat = CreateOrLoadUrpMat(side == TeamSide.Home ? "Mat_HomeJersey" : "Mat_AwayJersey", side == TeamSide.Home ? Palette.HomePrimary : Palette.AwayPrimary, 0.25f);
            var gkMat = CreateOrLoadUrpMat(side == TeamSide.Home ? "Mat_HomeGk" : "Mat_AwayGk", side == TeamSide.Home ? Palette.HomeGk : Palette.AwayGk, 0.25f);
            var shortsMat = CreateOrLoadUrpMat(side == TeamSide.Home ? "Mat_HomeShorts" : "Mat_AwayShorts", side == TeamSide.Home ? Palette.HomeSecondary : Palette.AwaySecondary, 0.2f);
            var stripeMat = CreateOrLoadUrpMat("Mat_Line", Palette.ChalkWhite, 0.1f);

            Mesh torsoMesh = GetMesh(playerMeshes, "Mesh_Torso");
            Mesh headMesh = GetMesh(playerMeshes, "Mesh_Head");
            Mesh armLMesh = GetMesh(playerMeshes, "Mesh_ArmL");
            Mesh armRMesh = GetMesh(playerMeshes, "Mesh_ArmR");
            Mesh foreLMesh = GetMesh(playerMeshes, "Mesh_ForearmL");
            Mesh foreRMesh = GetMesh(playerMeshes, "Mesh_ForearmR");
            Mesh legLMesh = GetMesh(playerMeshes, "Mesh_LegL");
            Mesh legRMesh = GetMesh(playerMeshes, "Mesh_LegR");
            Mesh shinLMesh = GetMesh(playerMeshes, "Mesh_ShinL");
            Mesh shinRMesh = GetMesh(playerMeshes, "Mesh_ShinR");
            bool useFbxPlayer = torsoMesh != null && headMesh != null && armLMesh != null && armRMesh != null && legLMesh != null && legRMesh != null;
            bool use14Joints = useFbxPlayer && foreLMesh != null && foreRMesh != null && shinLMesh != null && shinRMesh != null;

            var roles = new[] { PlayerRole.Goalkeeper, PlayerRole.Defender, PlayerRole.MidfielderLeft, PlayerRole.MidfielderRight, PlayerRole.Forward };
            var list = new List<PlayerAgent>(5);

            foreach (var role in roles)
            {
                bool isGk = role == PlayerRole.Goalkeeper;
                Material bodyMat = isGk ? gkMat : shirtMat;
                Material handMat = isGk ? stripeMat : skinMat;

                var go = new GameObject($"{side}_{role}");
                go.transform.SetParent(root.transform);
                go.tag = side == TeamSide.Home ? "PlayerHome" : "PlayerAway";
                go.layer = LayerMask.NameToLayer("Player");

                var cap = go.AddComponent<CapsuleCollider>();
                cap.center = new Vector3(0f, 0.9f, 0f);
                cap.height = 1.8f;
                cap.radius = 0.42f;
                cap.material = pmPlayer;

                go.AddComponent<PlayerMotor>();
                go.AddComponent<BallActions>();
                var anim = go.AddComponent<ArticulatedPlayerAnimator>();
                var agent = go.AddComponent<PlayerAgent>();

                IPlayerBrain aiBrain = isGk
                    ? go.AddComponent<GoalkeeperAI>()
                    : go.AddComponent<OutfieldAIBrain>();

                var visualRoot = new GameObject("VisualRoot").transform;
                visualRoot.SetParent(go.transform, false);

                float torsoY = use14Joints ? 1.00f : 1.05f;
                var torsoPivot = new GameObject("TorsoPivot").transform;
                torsoPivot.SetParent(visualRoot, false);
                torsoPivot.localPosition = new Vector3(0f, torsoY, 0f);

                var headPivot = new GameObject("HeadPivot").transform;
                headPivot.SetParent(torsoPivot, false);
                headPivot.localPosition = new Vector3(0f, use14Joints ? 0.44f : 0.56f, 0f);

                Transform leftArm;
                Transform rightArm;
                Transform leftElbow = null;
                Transform rightElbow = null;
                Transform leftLeg;
                Transform rightLeg;
                Transform leftKnee = null;
                Transform rightKnee = null;

                if (use14Joints)
                {
                    // StylizedPlayer_3D submesh order verified from binary FBX first-seen polygons:
                    // Mesh_Torso: [Mat_Shorts, Mat_Jersey, Mat_Stripe], Mesh_Head: [Mat_Skin, Mat_Eyes, Mat_Hair]
                    AttachFbxMesh(torsoPivot, "TorsoMesh", torsoMesh, Vector3.zero, Quaternion.identity, new[] { shortsMat, bodyMat, stripeMat });
                    AttachFbxMesh(headPivot, "HeadMesh", headMesh, Vector3.zero, Quaternion.identity, new[] { skinMat, eyesMat, hairMat });

                    leftArm = new GameObject("LeftArmPivot").transform;
                    leftArm.SetParent(torsoPivot, false);
                    leftArm.localPosition = new Vector3(-0.255f, 0.32f, 0f);
                    AttachFbxMesh(leftArm, "ArmLMesh", armLMesh, Vector3.zero, Quaternion.identity, new[] { bodyMat, skinMat });

                    leftElbow = new GameObject("LeftElbowPivot").transform;
                    leftElbow.SetParent(leftArm, false);
                    leftElbow.localPosition = new Vector3(0f, -0.27f, 0f);
                    AttachFbxMesh(leftElbow, "ForearmLMesh", foreLMesh, Vector3.zero, Quaternion.identity, new[] { handMat });

                    rightArm = new GameObject("RightArmPivot").transform;
                    rightArm.SetParent(torsoPivot, false);
                    rightArm.localPosition = new Vector3(0.255f, 0.32f, 0f);
                    AttachFbxMesh(rightArm, "ArmRMesh", armRMesh, Vector3.zero, Quaternion.identity, new[] { bodyMat, skinMat });

                    rightElbow = new GameObject("RightElbowPivot").transform;
                    rightElbow.SetParent(rightArm, false);
                    rightElbow.localPosition = new Vector3(0f, -0.27f, 0f);
                    AttachFbxMesh(rightElbow, "ForearmRMesh", foreRMesh, Vector3.zero, Quaternion.identity, new[] { handMat });

                    leftLeg = new GameObject("LeftLegPivot").transform;
                    leftLeg.SetParent(visualRoot, false);
                    leftLeg.localPosition = new Vector3(-0.125f, 0.84f, 0f);
                    AttachFbxMesh(leftLeg, "LegLMesh", legLMesh, Vector3.zero, Quaternion.identity, new[] { shortsMat, skinMat });

                    leftKnee = new GameObject("LeftKneePivot").transform;
                    leftKnee.SetParent(leftLeg, false);
                    leftKnee.localPosition = new Vector3(0f, -0.40f, 0f);
                    // Mesh_ShinL/R: [Mat_Stripe, Mat_Jersey, Mat_Boot]
                    AttachFbxMesh(leftKnee, "ShinLMesh", shinLMesh, Vector3.zero, Quaternion.identity, new[] { stripeMat, bodyMat, bootMat });

                    rightLeg = new GameObject("RightLegPivot").transform;
                    rightLeg.SetParent(visualRoot, false);
                    rightLeg.localPosition = new Vector3(0.125f, 0.84f, 0f);
                    AttachFbxMesh(rightLeg, "LegRMesh", legRMesh, Vector3.zero, Quaternion.identity, new[] { shortsMat, skinMat });

                    rightKnee = new GameObject("RightKneePivot").transform;
                    rightKnee.SetParent(rightLeg, false);
                    rightKnee.localPosition = new Vector3(0f, -0.40f, 0f);
                    AttachFbxMesh(rightKnee, "ShinRMesh", shinRMesh, Vector3.zero, Quaternion.identity, new[] { stripeMat, bodyMat, bootMat });
                }
                else if (useFbxPlayer)
                {
                    AttachFbxMesh(torsoPivot, "TorsoMesh", torsoMesh, Vector3.zero, Quaternion.identity, new[] { bodyMat, stripeMat, shortsMat });
                    AttachFbxMesh(headPivot, "HeadMesh", headMesh, Vector3.zero, Quaternion.identity, new[] { skinMat, hairMat, visorMat });

                    leftArm = new GameObject("LeftArmPivot").transform;
                    leftArm.SetParent(torsoPivot, false);
                    leftArm.localPosition = new Vector3(-0.28f, 0.21f, 0f);
                    AttachFbxMesh(leftArm, "ArmLMesh", armLMesh, Vector3.zero, Quaternion.identity, new[] { bodyMat, handMat });

                    rightArm = new GameObject("RightArmPivot").transform;
                    rightArm.SetParent(torsoPivot, false);
                    rightArm.localPosition = new Vector3(0.28f, 0.21f, 0f);
                    AttachFbxMesh(rightArm, "ArmRMesh", armRMesh, Vector3.zero, Quaternion.identity, new[] { bodyMat, handMat });

                    leftLeg = new GameObject("LeftLegPivot").transform;
                    leftLeg.SetParent(visualRoot, false);
                    leftLeg.localPosition = new Vector3(-0.14f, 0.56f, 0f);
                    AttachFbxMesh(leftLeg, "LegLMesh", legLMesh, Vector3.zero, Quaternion.identity, new[] { skinMat, shortsMat, bootMat });

                    rightLeg = new GameObject("RightLegPivot").transform;
                    rightLeg.SetParent(visualRoot, false);
                    rightLeg.localPosition = new Vector3(0.14f, 0.56f, 0f);
                    AttachFbxMesh(rightLeg, "LegRMesh", legRMesh, Vector3.zero, Quaternion.identity, new[] { skinMat, shortsMat, bootMat });
                }
                else
                {
                    CreateVisualPart(torsoPivot, "Torso", PrimitiveType.Cube, Vector3.zero, new Vector3(0.56f, 0.62f, 0.34f), bodyMat);
                    CreateVisualPart(torsoPivot, "JerseyStripe", PrimitiveType.Cube, new Vector3(0f, 0.04f, -0.175f), new Vector3(0.18f, 0.44f, 0.02f), stripeMat);
                    CreateVisualPart(torsoPivot, "Shorts", PrimitiveType.Cube, new Vector3(0f, -0.42f, 0f), new Vector3(0.50f, 0.24f, 0.32f), shortsMat);

                    CreateVisualPart(headPivot, "Head", PrimitiveType.Sphere, Vector3.zero, Vector3.one * 0.40f, skinMat);
                    CreateVisualPart(headPivot, "HairCap", PrimitiveType.Sphere, new Vector3(0f, 0.08f, -0.04f), new Vector3(0.41f, 0.28f, 0.39f), hairMat);
                    CreateVisualPart(headPivot, "VisorFacing", PrimitiveType.Cube, new Vector3(0f, 0.02f, 0.19f), new Vector3(0.26f, 0.09f, 0.10f), visorMat);

                    leftArm = BuildLimbPivot(torsoPivot, "LeftArmPivot", new Vector3(-0.37f, 0.22f, 0f), new Vector3(0.16f, 0.44f, 0.16f), bodyMat, new Vector3(0f, -0.26f, 0f), handMat, 0.16f);
                    rightArm = BuildLimbPivot(torsoPivot, "RightArmPivot", new Vector3(0.37f, 0.22f, 0f), new Vector3(0.16f, 0.44f, 0.16f), bodyMat, new Vector3(0f, -0.26f, 0f), handMat, 0.16f);

                    leftLeg = BuildLimbPivot(visualRoot, "LeftLegPivot", new Vector3(-0.15f, 0.52f, 0f), new Vector3(0.18f, 0.46f, 0.18f), skinMat, new Vector3(0f, -0.44f, 0.05f), bootMat, 0.20f);
                    rightLeg = BuildLimbPivot(visualRoot, "RightLegPivot", new Vector3(0.15f, 0.52f, 0f), new Vector3(0.18f, 0.46f, 0.18f), skinMat, new Vector3(0f, -0.44f, 0.05f), bootMat, 0.20f);
                }

                anim.Configure(agent, torsoPivot, headPivot, leftArm, rightArm, leftElbow, rightElbow, leftLeg, rightLeg, leftKnee, rightKnee, torsoY);

                var ring = CreateVisualPart(go.transform, "ActiveRing", PrimitiveType.Quad, new Vector3(0f, 0.028f, 0f), new Vector3(1.55f, 1.55f, 1f), ringMat);
                ring.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                ring.SetActive(false);
                var runBadge = CreateVisualPart(go.transform, "RunBadge", PrimitiveType.Sphere, new Vector3(0f, 2.3f, 0f), Vector3.one * 0.22f, runMat);
                runBadge.SetActive(false);

                agent.Initialize(side, role, team, opp, ball, pitch, ballCfg, stats, ring, runBadge, visualRoot, aiBrain);
                Vector3 kickoffPos = pitch.GetKickoffPosition(side, role);
                Quaternion kickoffRot = Quaternion.LookRotation(new Vector3(pitch.GetAttackDirectionX(side), 0f, 0f), Vector3.up);
                agent.ResetToKickoff();
                go.transform.SetPositionAndRotation(kickoffPos, kickoffRot);
                EditorUtility.SetDirty(go.transform);
                list.Add(agent);
            }
            return list;
        }

        private static Transform BuildLimbPivot(
            Transform parent, string name, Vector3 pivotLocalPos, Vector3 limbScale, Material limbMat,
            Vector3 tipOffset, Material tipMat, float tipSize)
        {
            var pivot = new GameObject(name).transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = pivotLocalPos;
            CreateVisualPart(pivot, "Segment", PrimitiveType.Cube, new Vector3(0f, -limbScale.y * 0.5f, 0f), limbScale, limbMat);
            CreateVisualPart(pivot, "Tip", PrimitiveType.Cube, tipOffset, new Vector3(tipSize, tipSize * 0.6f, tipSize * 1.15f), tipMat);
            return pivot;
        }

        private static GameObject CreateVisualPart(Transform parent, string name, PrimitiveType type, Vector3 localPos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        private static CinemachineCamera BuildBroadcastCamera(Transform ballTransform, TeamManager homeTeam, PitchConfigSO pitch, bool useSkybox, out BroadcastCameraTarget cameraTarget)
        {
            var mainCamGo = new GameObject("Main Camera");
            mainCamGo.tag = "MainCamera";
            var cam = mainCamGo.AddComponent<Camera>();
            cam.fieldOfView = 34f;
            cam.clearFlags = useSkybox ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor;
            cam.backgroundColor = Palette.SkyHorizon;
            var urpCamData = mainCamGo.AddComponent<UniversalAdditionalCameraData>();
            urpCamData.renderPostProcessing = true;
            mainCamGo.AddComponent<AudioListener>();
            mainCamGo.AddComponent<CinemachineBrain>();

            var proxy = new GameObject("CameraTargetProxy").AddComponent<BroadcastCameraTarget>();
            proxy.ConfigureWithTeam(ballTransform, homeTeam, pitch);
            cameraTarget = proxy;

            var vcamGo = new GameObject("CM_BroadcastCamera");
            var vcam = vcamGo.AddComponent<CinemachineCamera>();
            vcam.Priority = 10;
            vcam.Lens.FieldOfView = 34f;
            vcam.Target.TrackingTarget = proxy.transform;
            vcam.Target.LookAtTarget = proxy.transform;

            var follow = vcamGo.AddComponent<CinemachineFollow>();
            follow.FollowOffset = new Vector3(0f, 18f, -22f);
            follow.TrackerSettings.BindingMode = BindingMode.WorldSpace;
            follow.TrackerSettings.PositionDamping = new Vector3(0.6f, 0.4f, 0.8f);

            var composer = vcamGo.AddComponent<CinemachineRotationComposer>();
            composer.Damping = new Vector2(0.5f, 0.5f);
            vcamGo.AddComponent<CinemachineImpulseListener>();

            mainCamGo.transform.position = proxy.transform.position + follow.FollowOffset;
            mainCamGo.transform.LookAt(proxy.transform.position);
            return vcam;
        }

        private static TrophyCeremonyController BuildTrophyCeremony(
            Transform systemsRoot,
            Dictionary<string, Mesh> trophyMeshes,
            Dictionary<string, Mesh> podiumMeshes,
            Material matGold,
            Material matMarble,
            Material matStage,
            Material matBannerBlue,
            Material matConfetti)
        {
            var ceremonyGo = new GameObject("TrophyCeremonyController");
            ceremonyGo.transform.SetParent(systemsRoot, false);
            var controller = ceremonyGo.AddComponent<TrophyCeremonyController>();

            var podiumGo = new GameObject("ChampionPodium");
            podiumGo.transform.SetParent(ceremonyGo.transform, false);
            Mesh podiumMesh = GetMesh(podiumMeshes, "Mesh_Podium");
            if (podiumMesh != null)
            {
                AttachFbxMesh(podiumGo.transform, "PodiumVisual", podiumMesh, Vector3.zero, Quaternion.Euler(0f, 180f, 0f), new[] { matStage, matGold, matBannerBlue });
            }
            else
            {
                CreateDecorCube(podiumGo.transform, "PodiumFallback", new Vector3(0f, 0.26f, 0f), new Vector3(5.6f, 0.52f, 2.4f), matStage);
            }

            // 4 corner stage firework bursts attached under podium so they fire around champions
            var fireworks = new ParticleSystem[4];
            Vector3[] pyroPos =
            {
                new Vector3(-3.4f, 0.2f, -1.6f),
                new Vector3( 3.4f, 0.2f, -1.6f),
                new Vector3(-3.4f, 0.2f,  1.2f),
                new Vector3( 3.4f, 0.2f,  1.2f)
            };
            for (int i = 0; i < 4; i++)
            {
                var fwGo = new GameObject($"CeremonyFirework_{i}");
                fwGo.transform.SetParent(podiumGo.transform, false);
                fwGo.transform.localPosition = pyroPos[i];
                fwGo.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
                var ps = fwGo.AddComponent<ParticleSystem>();
                var main = ps.main;
                main.playOnAwake = false;
                main.loop = false;
                main.duration = 1.6f;
                main.startLifetime = new ParticleSystem.MinMaxCurve(1.1f, 2.2f);
                main.startSpeed = new ParticleSystem.MinMaxCurve(7f, 14f);
                main.startSize = new ParticleSystem.MinMaxCurve(0.16f, 0.36f);
                main.startColor = new ParticleSystem.MinMaxGradient(Palette.AccentGold, i % 2 == 0 ? Palette.ActiveRing : Palette.AwayPrimary);
                main.gravityModifier = 0.65f;
                var emission = ps.emission;
                emission.rateOverTime = 0f;
                emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 60), new ParticleSystem.Burst(0.55f, 45) });
                var shape = ps.shape;
                shape.shapeType = ParticleSystemShapeType.Cone;
                shape.angle = 26f;
                shape.radius = 0.25f;
                fwGo.GetComponent<ParticleSystemRenderer>().sharedMaterial = matConfetti;
                fireworks[i] = ps;
            }

            var trophyGo = new GameObject("ChampionshipTrophy");
            trophyGo.transform.SetParent(ceremonyGo.transform, false);
            Mesh trophyMesh = GetMesh(trophyMeshes, "Mesh_Trophy");
            if (trophyMesh != null)
            {
                // ChampionshipTrophy_3D submesh order: [Mat_MarbleDark, Mat_TrophyGold]
                AttachFbxMesh(trophyGo.transform, "TrophyVisual", trophyMesh, Vector3.zero, Quaternion.identity, new[] { matMarble, matGold });
            }
            else
            {
                CreateVisualPart(trophyGo.transform, "TrophyFallback", PrimitiveType.Cylinder, new Vector3(0f, 0.3f, 0f), new Vector3(0.3f, 0.6f, 0.3f), matGold);
            }

            var cerCamGo = new GameObject("CM_CeremonyCamera");
            var cerCam = cerCamGo.AddComponent<CinemachineCamera>();
            cerCam.Priority = 0;
            cerCam.Lens.FieldOfView = 38f;
            cerCamGo.transform.position = new Vector3(0f, 2.5f, -8.5f);
            cerCamGo.transform.LookAt(new Vector3(0f, 1.55f, 0f));

            controller.Configure(podiumGo, trophyGo.transform, cerCam, fireworks);
            EditorUtility.SetDirty(controller);
            EditorUtility.SetDirty(cerCam);
            return controller;
        }

        private static MatchHUD BuildHud(MatchManager mm, BallPhysics ball, TeamManager home, TeamManager away, PitchConfigSO pitch, Sprite fillSprite, TMP_FontAsset font)
        {
            var canvasGo = new GameObject("MatchHUD_Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasGo.AddComponent<GraphicRaycaster>();
            var hud = canvasGo.AddComponent<MatchHUD>();

            if (font == null) font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");

            var gameplayHudRoot = new GameObject("GameplayHudRoot", typeof(RectTransform));
            gameplayHudRoot.transform.SetParent(canvasGo.transform, false);
            var ghrRt = gameplayHudRoot.GetComponent<RectTransform>();
            ghrRt.anchorMin = Vector2.zero;
            ghrRt.anchorMax = Vector2.one;
            ghrRt.offsetMin = Vector2.zero;
            ghrRt.offsetMax = Vector2.zero;

            var topBar = CreatePanel(gameplayHudRoot.transform, "TopScoreboard", new Vector2(0.5f, 1f), new Vector2(0f, -52f), new Vector2(560f, 84f), Palette.HudPanel);
            var scoreTxt = CreateText(topBar.transform, "ScoreText", VietnameseStrings.FormatScore(0, 0), 28, Palette.HudText, new Vector2(0f, 14f), new Vector2(520f, 40f), font);
            var clockTxt = CreateText(topBar.transform, "ClockText", "03:00", 22, Palette.AccentGold, new Vector2(0f, -20f), new Vector2(200f, 30f), font);

            var stBg = CreatePanel(gameplayHudRoot.transform, "StaminaBarBg", new Vector2(0f, 0f), new Vector2(180f, 48f), new Vector2(280f, 24f), Palette.HudPanel);
            var stFill = CreateFillBar(stBg.transform, "StaminaFill", fillSprite, Palette.ActiveRing);
            var stLabel = CreateText(gameplayHudRoot.transform, "StaminaLabel", VietnameseStrings.StaminaLabel, 16, Palette.HudText, new Vector2(100f, 74f), new Vector2(160f, 22f), font);
            stLabel.rectTransform.anchorMin = Vector2.zero;
            stLabel.rectTransform.anchorMax = Vector2.zero;

            var p2StaminaRoot = CreatePanel(gameplayHudRoot.transform, "StaminaBarP2Root", new Vector2(1f, 1f), new Vector2(-180f, -48f), new Vector2(280f, 24f), Palette.HudPanel);
            var p2StaminaFill = CreateFillBar(p2StaminaRoot.transform, "StaminaFillP2", fillSprite, new Color(1f, 0.34f, 0.28f, 1f));
            var stLabelP2 = CreateText(p2StaminaRoot.transform, "StaminaLabelP2", VietnameseStrings.StaminaLabelP2, 16, Palette.HudText, new Vector2(0f, 24f), new Vector2(180f, 22f), font);
            p2StaminaRoot.SetActive(false);

            var hintBg = CreatePanel(gameplayHudRoot.transform, "ControlsHint", new Vector2(1f, 0f), new Vector2(-360f, 48f), new Vector2(680f, 62f), Palette.HudPanel);
            var hintText = CreateText(hintBg.transform, "HintText", VietnameseStrings.GetContextualHint(true, false, false), 15, Palette.HudText, Vector2.zero, new Vector2(652f, 54f), font);

            // Minimap Radar (bottom center)
            var radarBg = CreatePanel(gameplayHudRoot.transform, "RadarPanel", new Vector2(0.5f, 0f), new Vector2(0f, 88f), new Vector2(240f, 150f), Palette.HudPanel);
            var radarPitch = CreatePanel(radarBg.transform, "RadarPitch", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(226f, 136f), Palette.TurfDark).GetComponent<RectTransform>();
            CreatePanel(radarPitch, "RadarMidLine", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(2f, 136f), Palette.ChalkWhite);
            var activeDot = CreatePanel(radarPitch, "ActiveHighlight", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(15f, 15f), Palette.ActiveRing).GetComponent<RectTransform>();
            var activeDotP2 = CreatePanel(radarPitch, "ActiveHighlightP2", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(15f, 15f), new Color(1f, 0.34f, 0.28f, 1f)).GetComponent<RectTransform>();
            activeDotP2.gameObject.SetActive(false);
            var homeDots = new RectTransform[5];
            var awayDots = new RectTransform[5];
            for (int i = 0; i < 5; i++)
            {
                homeDots[i] = CreatePanel(radarPitch, $"HomeDot_{i}", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(9f, 9f), Palette.HomePrimary).GetComponent<RectTransform>();
                awayDots[i] = CreatePanel(radarPitch, $"AwayDot_{i}", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(9f, 9f), Palette.AwayPrimary).GetComponent<RectTransform>();
            }
            var ballDot = CreatePanel(radarPitch, "BallDot", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(8f, 8f), Palette.AccentGold).GetComponent<RectTransform>();
            var radarHud = radarBg.AddComponent<MatchRadarHUD>();
            radarHud.Configure(radarPitch, ball, home, away, pitch, ballDot, homeDots, awayDots, activeDot);
            radarHud.ConfigurePhase13(activeDotP2);
            EditorUtility.SetDirty(radarHud);

            var pwBg = CreatePanel(gameplayHudRoot.transform, "PowerBarBg", new Vector2(0.5f, 0f), new Vector2(0f, 182f), new Vector2(360f, 26f), Palette.HudPanel);
            var pwFill = CreateFillBar(pwBg.transform, "PowerFill", fillSprite, Palette.PowerLow);
            var powerSkillLabel = CreateText(pwBg.transform, "PowerSkillLabel", "", 15, Palette.HudText, new Vector2(0f, 26f), new Vector2(340f, 24f), font);
            powerSkillLabel.gameObject.SetActive(false);
            pwBg.SetActive(false);

            var overheadBg = CreatePanel(gameplayHudRoot.transform, "OverheadPowerBar", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(84f, 12f), Palette.HudPanel);
            var overheadFill = CreateFillBar(overheadBg.transform, "OverheadPowerFill", fillSprite, Palette.PowerLow);
            overheadBg.SetActive(false);

            var overheadBgP2 = CreatePanel(gameplayHudRoot.transform, "OverheadPowerBarP2", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(84f, 12f), Palette.HudPanel);
            var overheadFillP2 = CreateFillBar(overheadBgP2.transform, "OverheadPowerFillP2", fillSprite, new Color(1f, 0.34f, 0.28f, 1f));
            overheadBgP2.SetActive(false);

            var finesse = CreateText(gameplayHudRoot.transform, "FinesseBadge", VietnameseStrings.SkillFinesse, 20, Palette.AccentGold, new Vector2(0f, -310f), new Vector2(340f, 34f), font);
            finesse.gameObject.SetActive(false);

            var countdown = CreateText(canvasGo.transform, "CountdownText", "3", 84, Palette.AccentGold, Vector2.zero, new Vector2(680f, 130f), font);
            countdown.gameObject.SetActive(false);

            var replayBadge = CreatePanel(canvasGo.transform, "ReplayBadge", new Vector2(0.5f, 1f), new Vector2(0f, -124f), new Vector2(400f, 42f), Palette.AwayPrimary);
            CreateText(replayBadge.transform, "Label", VietnameseStrings.ReplayBadge, 18, Palette.HudText, Vector2.zero, new Vector2(380f, 34f), font);
            replayBadge.SetActive(false);

            var goalRoot = CreatePanel(canvasGo.transform, "GoalBanner", new Vector2(0.5f, 0.5f), new Vector2(0f, 120f), new Vector2(920f, 128f), Palette.HudPanel).GetComponent<RectTransform>();
            var goalTxt = CreateText(goalRoot, "GoalText", VietnameseStrings.GoalHome, 46, Palette.AccentGold, Vector2.zero, new Vector2(880f, 102f), font);
            goalRoot.gameObject.SetActive(false);

            var ceremonyBanner = CreatePanel(canvasGo.transform, "CeremonyBanner", new Vector2(0.5f, 0f), new Vector2(0f, 92f), new Vector2(1080f, 118f), Palette.HudPanel);
            var ceremonyTxt = CreateText(ceremonyBanner.transform, "CeremonyBannerText", VietnameseStrings.ChampionHome, 34, Palette.AccentGold, Vector2.zero, new Vector2(1040f, 104f), font);
            ceremonyBanner.SetActive(false);

            var ftPanel = CreatePanel(canvasGo.transform, "FullTimePanel", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(720f, 390f), Palette.HudPanel);
            var ftScore = CreateText(ftPanel.transform, "FullTimeScore", "KẾT THÚC", 36, Palette.HudText, new Vector2(0f, 84f), new Vector2(680f, 120f), font);
            var ftStats = CreateText(ftPanel.transform, "FullTimeStats", "Cú sút: 0 - 0", 22, Palette.ActiveRing, new Vector2(0f, -6f), new Vector2(560f, 40f), font);
            var rematchBtn = CreateButton(ftPanel.transform, "RematchButton", VietnameseStrings.Rematch, new Vector2(-150f, -104f), new Vector2(260f, 60f), Palette.HomePrimary, 22, font);
            var ftMainMenuBtn = CreateButton(ftPanel.transform, "FullTimeMainMenuButton", VietnameseStrings.MainMenu, new Vector2(150f, -104f), new Vector2(260f, 60f), Palette.AwayPrimary, 20, font);
            ftPanel.SetActive(false);

            // Title Menu Overlay (Vietnamese)
            var titlePanel = CreatePanel(canvasGo.transform, "TitleMenuPanel", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(820f, 640f), Palette.HudPanel);
            CreateText(titlePanel.transform, "GameTitle", VietnameseStrings.GameTitle, 46, Palette.AccentGold, new Vector2(0f, 252f), new Vector2(760f, 68f), font);
            var careerTxt = CreateText(titlePanel.transform, "CareerStatsText", VietnameseStrings.FormatCareer(null), 20, Palette.ActiveRing, new Vector2(0f, 196f), new Vector2(740f, 36f), font);
            var playBtn = CreateButton(titlePanel.transform, "PlayVsAiButton", VietnameseStrings.PlayVsAi, new Vector2(0f, 128f), new Vector2(440f, 54f), Palette.HomePrimary, 23, font);
            var playLocal2PBtn = CreateButton(titlePanel.transform, "PlayLocal2PButton", VietnameseStrings.PlayLocal2P, new Vector2(0f, 62f), new Vector2(440f, 54f), new Color(0.08f, 0.62f, 0.48f, 1f), 21, font);
            var onlineBtn = CreateButton(titlePanel.transform, "Online1v1Button", VietnameseStrings.OpenOnline, new Vector2(0f, -4f), new Vector2(440f, 54f), Palette.AwayPrimary, 21, font);
            var titleGuideBtn = CreateButton(titlePanel.transform, "TitleGuideButton", VietnameseStrings.GuideButton, new Vector2(0f, -68f), new Vector2(440f, 48f), Palette.AccentGold, 20, font);
            titleGuideBtn.GetComponentInChildren<TextMeshProUGUI>().color = Palette.DarkHair;
            var titleControlsBtn = CreateButton(titlePanel.transform, "TitleControlsButton", VietnameseStrings.ControlsArrows, new Vector2(0f, -128f), new Vector2(440f, 46f), Palette.HudBorder, 18, font);
            var titleMuteBtn = CreateButton(titlePanel.transform, "TitleMuteButton", VietnameseStrings.SoundOn, new Vector2(-115f, -190f), new Vector2(210f, 46f), Palette.HudBorder, 18, font);
            var quitBtn = CreateButton(titlePanel.transform, "QuitButton", VietnameseStrings.Quit, new Vector2(115f, -190f), new Vector2(210f, 46f), Palette.HudBorder, 18, font);
            CreateText(titlePanel.transform, "TitleQuickHint", VietnameseStrings.TitleQuickHint, 15, Palette.ActiveRing, new Vector2(0f, -256f), new Vector2(760f, 34f), font);

            // Online Sub-panel (Vietnamese)
            var onlinePanel = CreatePanel(titlePanel.transform, "OnlinePanel", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(720f, 440f), Palette.HudPanel);
            CreateText(onlinePanel.transform, "OnlineTitle", VietnameseStrings.OnlineTitle, 26, Palette.AccentGold, new Vector2(0f, 152f), new Vector2(680f, 44f), font);
            var hostBtn = CreateButton(onlinePanel.transform, "HostButton", VietnameseStrings.HostButton, new Vector2(0f, 76f), new Vector2(420f, 56f), Palette.HomePrimary, 20, font);
            var ipInput = CreateInputField(onlinePanel.transform, "JoinIpInput", "127.0.0.1", new Vector2(0f, 0f), new Vector2(420f, 50f), font);
            var joinBtn = CreateButton(onlinePanel.transform, "JoinButton", VietnameseStrings.JoinButton, new Vector2(0f, -68f), new Vector2(420f, 56f), Palette.AwayPrimary, 21, font);
            var onlineStatus = CreateText(onlinePanel.transform, "OnlineStatusText", VietnameseStrings.OnlineReady, 18, Palette.ActiveRing, new Vector2(0f, -124f), new Vector2(640f, 32f), font);
            var backBtn = CreateButton(onlinePanel.transform, "OnlineBackButton", VietnameseStrings.BackButton, new Vector2(0f, -172f), new Vector2(220f, 44f), Palette.HudBorder, 18, font);
            onlinePanel.SetActive(false);

            // Pause Overlay (Vietnamese + Guide + Volume Sliders)
            var pausePanel = CreatePanel(canvasGo.transform, "PausePanel", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520f, 600f), Palette.HudPanel);
            CreateText(pausePanel.transform, "PauseTitle", VietnameseStrings.PauseTitle, 36, Palette.AccentGold, new Vector2(0f, 250f), new Vector2(420f, 48f), font);
            var resumeBtn = CreateButton(pausePanel.transform, "ResumeButton", VietnameseStrings.Resume, new Vector2(0f, 184f), new Vector2(360f, 46f), Palette.HomePrimary, 20, font);
            var pauseRematchBtn = CreateButton(pausePanel.transform, "PauseRematchButton", VietnameseStrings.Rematch, new Vector2(0f, 128f), new Vector2(360f, 46f), Palette.HudBorder, 20, font);
            var pauseGuideBtn = CreateButton(pausePanel.transform, "PauseGuideButton", VietnameseStrings.GuideButton, new Vector2(0f, 72f), new Vector2(360f, 44f), Palette.AccentGold, 18, font);
            pauseGuideBtn.GetComponentInChildren<TextMeshProUGUI>().color = Palette.DarkHair;
            var pauseControlsBtn = CreateButton(pausePanel.transform, "PauseControlsButton", VietnameseStrings.ControlsArrows, new Vector2(0f, 18f), new Vector2(360f, 44f), Palette.HudBorder, 17, font);
            var pauseMuteBtn = CreateButton(pausePanel.transform, "PauseMuteButton", VietnameseStrings.SoundOn, new Vector2(0f, -34f), new Vector2(360f, 42f), Palette.HudBorder, 17, font);
            CreateText(pausePanel.transform, "SfxVolLabel", VietnameseStrings.SfxVolumeLabel, 15, Palette.HudText, new Vector2(0f, -76f), new Vector2(340f, 22f), font);
            Slider sfxSlider = CreatePaletteSlider(pausePanel.transform, "PauseSfxSlider", new Vector2(0f, -102f), new Vector2(340f, 22f), fillSprite, Palette.ActiveRing);
            CreateText(pausePanel.transform, "CrowdVolLabel", VietnameseStrings.CrowdVolumeLabel, 15, Palette.HudText, new Vector2(0f, -134f), new Vector2(340f, 22f), font);
            Slider crowdSlider = CreatePaletteSlider(pausePanel.transform, "PauseCrowdSlider", new Vector2(0f, -160f), new Vector2(340f, 22f), fillSprite, Palette.AccentGold);
            var mainMenuBtn = CreateButton(pausePanel.transform, "MainMenuButton", VietnameseStrings.MainMenu, new Vector2(0f, -228f), new Vector2(360f, 48f), Palette.AwayPrimary, 18, font);
            pausePanel.SetActive(false);

            // 3-Column Vietnamese Controls Guide Modal
            var guidePanel = CreatePanel(canvasGo.transform, "ControlsGuidePanel", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1260f, 560f), Palette.HudPanel);
            CreateText(guidePanel.transform, "GuideTitle", VietnameseStrings.GuideButton, 34, Palette.AccentGold, new Vector2(0f, 228f), new Vector2(720f, 48f), font);
            VietnameseStrings.GetGuideColumns(false, out string g1, out string g2, out string g3);
            var col1 = CreateText(guidePanel.transform, "GuideCol1", g1, 18, Palette.HudText, new Vector2(-400f, 22f), new Vector2(380f, 340f), font);
            var col2 = CreateText(guidePanel.transform, "GuideCol2", g2, 18, Palette.HudText, new Vector2(0f, 22f), new Vector2(380f, 340f), font);
            var col3 = CreateText(guidePanel.transform, "GuideCol3", g3, 18, Palette.HudText, new Vector2(400f, 22f), new Vector2(380f, 340f), font);
            col1.alignment = TextAlignmentOptions.TopLeft;
            col2.alignment = TextAlignmentOptions.TopLeft;
            col3.alignment = TextAlignmentOptions.TopLeft;
            var guideCloseBtn = CreateButton(guidePanel.transform, "GuideCloseButton", VietnameseStrings.BackButton, new Vector2(0f, -214f), new Vector2(260f, 52f), Palette.HomePrimary, 20, font);
            guidePanel.SetActive(false);

            // Screen Fade Overlay (unscaled transition)
            var fadeGo = CreatePanel(canvasGo.transform, "ScreenFadeOverlay", new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, Palette.HudPanel);
            var fadeRt = fadeGo.GetComponent<RectTransform>();
            fadeRt.anchorMin = Vector2.zero;
            fadeRt.anchorMax = Vector2.one;
            fadeRt.offsetMin = Vector2.zero;
            fadeRt.offsetMax = Vector2.zero;
            var fadeGroup = fadeGo.AddComponent<CanvasGroup>();
            fadeGroup.alpha = 0f;
            fadeGroup.blocksRaycasts = false;
            fadeGroup.interactable = false;

            hud.Wire(mm, scoreTxt, clockTxt, stFill, pwFill, pwBg, finesse, countdown, goalRoot, goalTxt, replayBadge, ftPanel, ftScore, ftStats, rematchBtn);
            hud.WireShell(
                titlePanel, careerTxt, playBtn, onlineBtn,
                titleMuteBtn, titleMuteBtn.GetComponentInChildren<TextMeshProUGUI>(), quitBtn,
                onlinePanel, ipInput, hostBtn, joinBtn, backBtn, onlineStatus,
                pausePanel, resumeBtn, pauseRematchBtn, mainMenuBtn,
                pauseMuteBtn, pauseMuteBtn.GetComponentInChildren<TextMeshProUGUI>());
            hud.WirePolishExtras(
                overheadBg.GetComponent<RectTransform>(),
                overheadFill,
                hintText,
                titleControlsBtn,
                titleControlsBtn.GetComponentInChildren<TextMeshProUGUI>(),
                pauseControlsBtn,
                pauseControlsBtn.GetComponentInChildren<TextMeshProUGUI>());
            hud.WireAuditShell(gameplayHudRoot, ftMainMenuBtn, sfxSlider, crowdSlider, fadeGroup);
            hud.WirePhase10Extras(titleGuideBtn, pauseGuideBtn, guidePanel, guideCloseBtn, col1, col2, col3, powerSkillLabel, ceremonyBanner, ceremonyTxt);
            var shotCalloutTxt = CreateText(gameplayHudRoot.transform, "ShotCalloutText", "", 36, Palette.AccentGold, new Vector2(0f, 230f), new Vector2(760f, 64f), font);
            shotCalloutTxt.gameObject.SetActive(false);
            hud.WirePhase12Extras(shotCalloutTxt);
            hud.WirePhase13Extras(
                playLocal2PBtn,
                p2StaminaRoot,
                p2StaminaFill,
                stLabel,
                overheadBgP2.GetComponent<RectTransform>(),
                overheadFillP2);
            return hud;
        }

        private static Slider CreatePaletteSlider(Transform parent, string name, Vector2 pos, Vector2 size, Sprite sprite, Color fillColor)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Slider));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var bgImg = go.GetComponent<Image>();
            bgImg.color = Palette.DarkHair;
            bgImg.raycastTarget = true;

            var fillArea = new GameObject("FillArea", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            var faRt = fillArea.GetComponent<RectTransform>();
            faRt.anchorMin = Vector2.zero;
            faRt.anchorMax = Vector2.one;
            faRt.offsetMin = new Vector2(4f, 4f);
            faRt.offsetMax = new Vector2(-4f, -4f);

            var fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(fillArea.transform, false);
            var fillImg = fillGo.GetComponent<Image>();
            fillImg.sprite = sprite;
            fillImg.color = fillColor;
            fillImg.raycastTarget = false;
            var fRt = fillGo.GetComponent<RectTransform>();
            fRt.anchorMin = Vector2.zero;
            fRt.anchorMax = new Vector2(1f, 1f);
            fRt.offsetMin = Vector2.zero;
            fRt.offsetMax = Vector2.zero;

            var handleArea = new GameObject("HandleSlideArea", typeof(RectTransform));
            handleArea.transform.SetParent(go.transform, false);
            var haRt = handleArea.GetComponent<RectTransform>();
            haRt.anchorMin = Vector2.zero;
            haRt.anchorMax = Vector2.one;
            haRt.offsetMin = new Vector2(8f, 0f);
            haRt.offsetMax = new Vector2(-8f, 0f);

            var handleGo = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            handleGo.transform.SetParent(handleArea.transform, false);
            var handleImg = handleGo.GetComponent<Image>();
            handleImg.color = Palette.HudText;
            handleImg.raycastTarget = true;
            var hRt = handleGo.GetComponent<RectTransform>();
            hRt.sizeDelta = new Vector2(16f, size.y + 6f);

            var slider = go.GetComponent<Slider>();
            slider.fillRect = fRt;
            slider.handleRect = hRt;
            slider.targetGraphic = handleImg;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 1f;
            return slider;
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 anchor, Vector2 anchoredPos, Vector2 size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            var img = go.GetComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            return go;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 pos, Vector2 size, Color bgColor, int fontSize, TMP_FontAsset font)
        {
            var go = CreatePanel(parent, name, new Vector2(0.5f, 0.5f), pos, size, bgColor);
            go.GetComponent<Image>().raycastTarget = true;
            var btn = go.AddComponent<Button>();
            CreateText(go.transform, "Label", label, fontSize, Palette.HudText, Vector2.zero, size - new Vector2(12f, 6f), font);
            return btn;
        }

        private static TMP_InputField CreateInputField(Transform parent, string name, string defaultText, Vector2 pos, Vector2 size, TMP_FontAsset font)
        {
            var go = CreatePanel(parent, name, new Vector2(0.5f, 0.5f), pos, size, Palette.DarkHair);
            go.GetComponent<Image>().raycastTarget = true;
            var textArea = new GameObject("TextArea", typeof(RectTransform));
            textArea.transform.SetParent(go.transform, false);
            var taRt = textArea.GetComponent<RectTransform>();
            taRt.anchorMin = Vector2.zero;
            taRt.anchorMax = Vector2.one;
            taRt.offsetMin = new Vector2(14f, 6f);
            taRt.offsetMax = new Vector2(-14f, -6f);

            var textComp = CreateText(textArea.transform, "Text", defaultText, 22, Palette.HudText, Vector2.zero, Vector2.zero, font);
            textComp.rectTransform.anchorMin = Vector2.zero;
            textComp.rectTransform.anchorMax = Vector2.one;
            textComp.rectTransform.offsetMin = Vector2.zero;
            textComp.rectTransform.offsetMax = Vector2.zero;

            var input = go.AddComponent<TMP_InputField>();
            input.textViewport = taRt;
            input.textComponent = textComp;
            input.text = defaultText;
            return input;
        }

        private static Image CreateFillBar(Transform parent, string name, Sprite sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(3f, 3f);
            rt.offsetMax = new Vector2(-3f, -3f);
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            img.fillAmount = 1f;
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        private static TextMeshProUGUI CreateText(Transform parent, string name, string text, int fontSize, Color color, Vector2 pos, Vector2 size, TMP_FontAsset font)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var tmp = go.GetComponent<TextMeshProUGUI>();
            if (font != null) tmp.font = font;
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontStyle = FontStyles.Bold;
            tmp.raycastTarget = false;
            return tmp;
        }

        private static void EnsureEventSystem()
        {
            var es = Object.FindFirstObjectByType<EventSystem>();
            if (es == null)
            {
                var go = new GameObject("EventSystem");
                go.AddComponent<EventSystem>();
                go.AddComponent<InputSystemUIInputModule>();
            }
        }

        private static void RegisterSceneInBuildSettings(string scenePath)
        {
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, enabled: true) };
        }
    }
}
