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
            SetupTagsAndLayers();
            ConfigureCollisionMatrix();

            var pitch = CreateOrLoadAsset<PitchConfigSO>(RootPath + "/ScriptableObjects/PitchConfig.asset");
            var ballCfg = CreateOrLoadAsset<BallPhysicsConfigSO>(RootPath + "/ScriptableObjects/BallPhysicsConfig.asset");
            var stats = CreateOrLoadAsset<PlayerStatsSO>(RootPath + "/ScriptableObjects/PlayerStats.asset");
            var rules = CreateOrLoadAsset<MatchRulesSO>(RootPath + "/ScriptableObjects/MatchRules.asset");

            Texture2D ballTex = CreateOrLoadBallTexture(RootPath + "/Materials/Ball_Pattern.png");
            Texture2D netTex = CreateOrLoadNetTexture(RootPath + "/Materials/GoalNet_Grid.png");

            var matTurfLight = CreateOrLoadUrpMat("Mat_TurfLight", Palette.TurfLight, 0.08f);
            var matTurfDark = CreateOrLoadUrpMat("Mat_TurfDark", Palette.TurfDark, 0.08f);
            var matSurround = CreateOrLoadUrpMat("Mat_Surround", Palette.SurroundGrass, 0.05f);
            var matLine = CreateOrLoadUrpMat("Mat_Line", Palette.ChalkWhite, 0.1f);
            var matPost = CreateOrLoadUrpMat("Mat_GoalPost", Palette.GoalPost, 0.4f);
            var matNet = CreateOrLoadUrpTransparentMat("Mat_GoalNet", Palette.ChalkWhite, netTex, new Vector2(4f, 2f));
            var matBall = CreateOrLoadUrpMat("Mat_Ball", Palette.BallWhite, 0.38f, emission: false, mainTex: ballTex);
            var matShadow = CreateOrLoadUrpTransparentMat("Mat_ShadowBlob", Palette.ShadowBlob, null, Vector2.one);
            var matRing = CreateOrLoadUrpMat("Mat_ActiveRing", Palette.ActiveRing, 0.25f, emission: true);
            var matRunBadge = CreateOrLoadUrpMat("Mat_RunBadge", Palette.RunIndicator, 0.2f, emission: true);
            var matSkin = CreateOrLoadUrpMat("Mat_Skin", Palette.SkinTone, 0.15f);
            var matHair = CreateOrLoadUrpMat("Mat_Hair", Palette.DarkHair, 0.1f);
            var matBoot = CreateOrLoadUrpMat("Mat_Boot", Palette.DarkHair, 0.35f);
            var matVisor = CreateOrLoadUrpMat("Mat_Visor", Palette.VisorGlow, 0.5f, emission: true);
            var matConfetti = CreateOrLoadUrpMat("Mat_Confetti", Palette.AccentGold, 0.3f, emission: true);
            var matStand = CreateOrLoadUrpMat("Mat_StadiumStand", Palette.HudBorder, 0.15f);
            var matAdBoard = CreateOrLoadUrpMat("Mat_AdBoard", Palette.HomeSecondary, 0.3f, emission: true);
            var matPole = CreateOrLoadUrpMat("Mat_FloodlightPole", Palette.DarkHair, 0.3f);
            var matLamp = CreateOrLoadUrpMat("Mat_FloodlightLamp", Palette.SunWarm, 0.2f, emission: true);

            var pmBall = CreateOrLoadPhysicsMat("BallPhysicsMat", 0.25f, 0.20f, 0.62f, PhysicsMaterialCombine.Maximum);
            var pmPitch = CreateOrLoadPhysicsMat("PitchPhysicsMat", 0.45f, 0.40f, 0.15f, PhysicsMaterialCombine.Average);
            var pmNet = CreateOrLoadPhysicsMat("NetPhysicsMat", 0.60f, 0.60f, 0.12f, PhysicsMaterialCombine.Minimum);

            VolumeProfile postProfile = CreateOrLoadPostProfile(RootPath + "/Materials/MatchPostProfile.asset");
            Sprite fillSprite = CreateOrLoadWhiteFillSprite(RootPath + "/Materials/UI_WhiteFill.png");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "Match5v5";

            BuildLightingAndVolume(postProfile);
            BuildPitch(pitch, matTurfLight, matTurfDark, matSurround, matLine, pmPitch);
            CrowdCelebrator crowd = BuildStadiumArena(pitch, matStand, matAdBoard, matPole, matLamp, matHair);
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

            BuildGoal(pitch, TeamSide.Home, matPost, matNet, pmNet, matchManager);
            BuildGoal(pitch, TeamSide.Away, matPost, matNet, pmNet, matchManager);

            BallPhysics ball = BuildBall(ballCfg, pitch, matBall, matShadow, pmBall);

            var inputBrain = new GameObject("PlayerInputBrain").AddComponent<PlayerInputBrain>();
            inputBrain.transform.SetParent(systemsRoot.transform);

            var homeTeam = new GameObject("Team_Home").AddComponent<TeamManager>();
            homeTeam.transform.SetParent(systemsRoot.transform);
            var awayTeam = new GameObject("Team_Away").AddComponent<TeamManager>();
            awayTeam.transform.SetParent(systemsRoot.transform);

            homeTeam.Initialize(TeamSide.Home, true, awayTeam, ball, pitch, stats, inputBrain);
            awayTeam.Initialize(TeamSide.Away, false, homeTeam, ball, pitch, stats, null);

            homeTeam.RegisterPlayers(SpawnSquad(TeamSide.Home, homeTeam, awayTeam, ball, pitch, ballCfg, stats, matSkin, matHair, matBoot, matVisor, matRing, matRunBadge));
            awayTeam.RegisterPlayers(SpawnSquad(TeamSide.Away, awayTeam, homeTeam, ball, pitch, ballCfg, stats, matSkin, matHair, matBoot, matVisor, matRing, matRunBadge));

            SaveReusablePrefabs(ball.gameObject, homeTeam, awayTeam);

            replayRecorder.Configure(ball, homeTeam, awayTeam);
            BuildBroadcastCamera(ball.transform, homeTeam, pitch);

            MatchHUD hud = BuildHud(matchManager, ball, homeTeam, awayTeam, pitch, fillSprite);
            EnsureEventSystem();

            matchManager.Configure(
                pitch, rules, ball, homeTeam, awayTeam, hud,
                impulseSource, confetti, audioSource, crowd, replayRecorder, startAtTitleMenu: true, crowdSource: crowdAudioSource);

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

            Debug.Log($"[StrikeEleven][Phase7] Built full stadium 5v5 + NGO 2.14.0 + polish scene at {ScenePath} successfully.");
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
                RootPath + "/Audio"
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
            colorAdj.saturation.value = 10f;
            EditorUtility.SetDirty(profile);
            return profile;
        }

        private static void BuildLightingAndVolume(VolumeProfile postProfile)
        {
            var sunGo = new GameObject("SunLight");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = Palette.SunWarm;
            sun.intensity = 1.25f;
            sun.shadows = LightShadows.Soft;
            sunGo.transform.rotation = Quaternion.Euler(46f, -32f, 0f);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Color.Lerp(Palette.FogCool, Palette.TurfLight, 0.25f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = Palette.FogCool;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 68f;
            RenderSettings.fogEndDistance = 150f;

            var volumeGo = new GameObject("GlobalVolume");
            var volume = volumeGo.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = postProfile;
        }

        private static CrowdCelebrator BuildStadiumArena(
            PitchConfigSO pitch, Material standMat, Material adMat, Material poleMat, Material lampMat, Material hairMat)
        {
            var root = new GameObject("Stadium_Arena");
            var crowd = root.AddComponent<CrowdCelebrator>();
            var spectators = new List<Transform>();

            var matHomeSpec = CreateOrLoadUrpMat("Mat_HomeJersey", Palette.HomePrimary, 0.25f);
            var matAwaySpec = CreateOrLoadUrpMat("Mat_AwayJersey", Palette.AwayPrimary, 0.25f);
            var matGoldSpec = CreateOrLoadUrpMat("Mat_HomeGk", Palette.HomeGk, 0.25f);

            // Bien quang cao LED xung quanh san
            float adDistZ = pitch.HalfWidth + 3.0f;
            float adDistX = pitch.HalfLength + 4.8f;
            CreateDecorCube(root.transform, "AdBoard_North", new Vector3(0f, 0.5f, adDistZ), new Vector3(pitch.HalfLength * 2f + 4f, 1.0f, 0.35f), adMat);
            CreateDecorCube(root.transform, "AdBoard_South", new Vector3(0f, 0.5f, -adDistZ), new Vector3(pitch.HalfLength * 2f + 4f, 1.0f, 0.35f), adMat);
            CreateDecorCube(root.transform, "AdBoard_West", new Vector3(-adDistX, 0.5f, 0f), new Vector3(0.35f, 1.0f, pitch.HalfWidth * 2f + 6f), adMat);
            CreateDecorCube(root.transform, "AdBoard_East", new Vector3(adDistX, 0.5f, 0f), new Vector3(0.35f, 1.0f, pitch.HalfWidth * 2f + 6f), adMat);

            // Khan dai bac thang 3 tang phia Bac (sau camera se thap hon de khong che tam nhin)
            for (int tier = 0; tier < 3; tier++)
            {
                float y = 0.8f + tier * 1.45f;
                float zNorth = pitch.HalfWidth + 6.0f + tier * 2.1f;
                CreateDecorCube(root.transform, $"Stand_North_T{tier}", new Vector3(0f, y * 0.5f, zNorth), new Vector3(pitch.HalfLength * 2f + 12f, y, 2.0f), standMat);

                for (float x = -pitch.HalfLength; x <= pitch.HalfLength; x += 2.6f)
                {
                    Material sm = ((Mathf.RoundToInt(x) + tier) % 3 == 0) ? matHomeSpec : (((Mathf.RoundToInt(x) + tier) % 3 == 1) ? matAwaySpec : matGoldSpec);
                    var sp = CreateDecorCube(root.transform, $"Spec_N_{tier}_{x:F0}", new Vector3(x, y + 0.55f, zNorth), new Vector3(0.75f, 1.05f, 0.65f), sm);
                    spectators.Add(sp.transform);
                }

                // Khan dai West & East sau 2 khung thanh
                float xOff = pitch.HalfLength + 8.0f + tier * 2.1f;
                foreach (float sx in new[] { -1f, 1f })
                {
                    CreateDecorCube(root.transform, $"Stand_End_{sx}_T{tier}", new Vector3(sx * xOff, y * 0.5f, 0f), new Vector3(2.0f, y, pitch.HalfWidth * 2f + 10f), standMat);
                    for (float z = -pitch.HalfWidth + 1f; z <= pitch.HalfWidth - 1f; z += 3.0f)
                    {
                        Material sm = sx < 0 ? matHomeSpec : matAwaySpec;
                        var sp = CreateDecorCube(root.transform, $"Spec_E_{sx}_{tier}_{z:F0}", new Vector3(sx * xOff, y + 0.55f, z), new Vector3(0.65f, 1.05f, 0.75f), sm);
                        spectators.Add(sp.transform);
                    }
                }
            }

            // 4 cot den pha san van dong 4 goc
            float fx = pitch.HalfLength + 6.5f;
            float fz = pitch.HalfWidth + 5.5f;
            foreach (float sx in new[] { -1f, 1f })
            {
                foreach (float sz in new[] { -1f, 1f })
                {
                    CreateDecorCube(root.transform, $"FloodPole_{sx}_{sz}", new Vector3(sx * fx, 8.5f, sz * fz), new Vector3(0.6f, 17f, 0.6f), poleMat);
                    CreateDecorCube(root.transform, $"FloodHead_{sx}_{sz}", new Vector3(sx * fx, 17.3f, sz * fz), new Vector3(2.8f, 1.2f, 1.4f), lampMat);
                }
            }

            crowd.RegisterSpectators(spectators);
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

        private static void BuildGoal(PitchConfigSO pitch, TeamSide defendingTeam, Material postMat, Material netMat, PhysicsMaterial pmNet, MatchManager mm)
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

            CreateSolidPart(root.transform, "Post_L", new Vector3(goalX, pitch.GoalHeight * 0.5f, -hw), new Vector3(t, pitch.GoalHeight, t), postMat, netLayer, pmNet);
            CreateSolidPart(root.transform, "Post_R", new Vector3(goalX, pitch.GoalHeight * 0.5f, hw), new Vector3(t, pitch.GoalHeight, t), postMat, netLayer, pmNet);
            CreateSolidPart(root.transform, "Crossbar", new Vector3(goalX, pitch.GoalHeight, 0f), new Vector3(t, t, pitch.GoalWidth + t), postMat, netLayer, pmNet);

            CreateSolidPart(root.transform, "Net_Back", new Vector3(goalX + outSign * (d + nt * 0.5f), pitch.GoalHeight * 0.5f, 0f), new Vector3(nt, pitch.GoalHeight, pitch.GoalWidth + nt), netMat, netLayer, pmNet);
            CreateSolidPart(root.transform, "Net_Top", new Vector3(goalX + outSign * d * 0.5f, pitch.GoalHeight + nt * 0.5f, 0f), new Vector3(d, nt, pitch.GoalWidth), netMat, netLayer, pmNet);
            CreateSolidPart(root.transform, "Net_SideL", new Vector3(goalX + outSign * d * 0.5f, pitch.GoalHeight * 0.5f, -hw - nt * 0.5f), new Vector3(d, pitch.GoalHeight, nt), netMat, netLayer, pmNet);
            CreateSolidPart(root.transform, "Net_SideR", new Vector3(goalX + outSign * d * 0.5f, pitch.GoalHeight * 0.5f, hw + nt * 0.5f), new Vector3(d, pitch.GoalHeight, nt), netMat, netLayer, pmNet);

            var trigGo = new GameObject("GoalTrigger");
            trigGo.transform.SetParent(root.transform);
            trigGo.transform.position = new Vector3(goalX + outSign * (0.22f + d * 0.45f), pitch.GoalHeight * 0.5f, 0f);
            trigGo.layer = LayerMask.NameToLayer("GoalTrigger");
            var trigBox = trigGo.AddComponent<BoxCollider>();
            trigBox.size = new Vector3(d * 0.85f, pitch.GoalHeight * 0.92f, pitch.GoalWidth - 0.3f);
            trigBox.isTrigger = true;
            trigGo.AddComponent<GoalTrigger>().Configure(defendingTeam, mm);
        }

        private static void CreateSolidPart(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat, int layer, PhysicsMaterial pm)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.layer = layer;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            go.GetComponent<BoxCollider>().material = pm;
        }

        private static BallPhysics BuildBall(BallPhysicsConfigSO cfg, PitchConfigSO pitch, Material ballMat, Material shadowMat, PhysicsMaterial pmBall)
        {
            var ballGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ballGo.name = "Ball";
            ballGo.tag = "Ball";
            ballGo.layer = LayerMask.NameToLayer("Ball");
            ballGo.transform.position = new Vector3(0f, cfg.Radius + 0.05f, 0f);
            ballGo.transform.localScale = Vector3.one * (cfg.Radius * 2f);
            ballGo.GetComponent<Renderer>().sharedMaterial = ballMat;
            ballGo.GetComponent<SphereCollider>().material = pmBall;

            var trail = ballGo.AddComponent<TrailRenderer>();
            trail.time = 0.28f;
            trail.startWidth = 0.22f;
            trail.endWidth = 0.02f;
            trail.emitting = false;
            trail.material = ballMat;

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
            Material bootMat, Material visorMat, Material ringMat, Material runMat)
        {
            var root = new GameObject(side == TeamSide.Home ? "Squad_Home" : "Squad_Away");
            var shirtMat = CreateOrLoadUrpMat(side == TeamSide.Home ? "Mat_HomeJersey" : "Mat_AwayJersey", side == TeamSide.Home ? Palette.HomePrimary : Palette.AwayPrimary, 0.25f);
            var gkMat = CreateOrLoadUrpMat(side == TeamSide.Home ? "Mat_HomeGk" : "Mat_AwayGk", side == TeamSide.Home ? Palette.HomeGk : Palette.AwayGk, 0.25f);
            var shortsMat = CreateOrLoadUrpMat(side == TeamSide.Home ? "Mat_HomeShorts" : "Mat_AwayShorts", side == TeamSide.Home ? Palette.HomeSecondary : Palette.AwaySecondary, 0.2f);
            var stripeMat = CreateOrLoadUrpMat("Mat_Line", Palette.ChalkWhite, 0.1f);

            var roles = new[] { PlayerRole.Goalkeeper, PlayerRole.Defender, PlayerRole.MidfielderLeft, PlayerRole.MidfielderRight, PlayerRole.Forward };
            var list = new List<PlayerAgent>(5);

            foreach (var role in roles)
            {
                bool isGk = role == PlayerRole.Goalkeeper;
                Material bodyMat = isGk ? gkMat : shirtMat;

                var go = new GameObject($"{side}_{role}");
                go.transform.SetParent(root.transform);
                go.tag = side == TeamSide.Home ? "PlayerHome" : "PlayerAway";
                go.layer = LayerMask.NameToLayer("Player");

                var cap = go.AddComponent<CapsuleCollider>();
                cap.center = new Vector3(0f, 0.9f, 0f);
                cap.height = 1.8f;
                cap.radius = 0.42f;

                go.AddComponent<PlayerMotor>();
                go.AddComponent<BallActions>();
                var anim = go.AddComponent<ArticulatedPlayerAnimator>();
                var agent = go.AddComponent<PlayerAgent>();

                IPlayerBrain aiBrain = isGk
                    ? go.AddComponent<GoalkeeperAI>()
                    : go.AddComponent<OutfieldAIBrain>();

                var visualRoot = new GameObject("VisualRoot").transform;
                visualRoot.SetParent(go.transform, false);

                var torsoPivot = new GameObject("TorsoPivot").transform;
                torsoPivot.SetParent(visualRoot, false);
                torsoPivot.localPosition = new Vector3(0f, 1.05f, 0f);

                CreateVisualPart(torsoPivot, "Torso", PrimitiveType.Cube, Vector3.zero, new Vector3(0.56f, 0.62f, 0.34f), bodyMat);
                CreateVisualPart(torsoPivot, "JerseyStripe", PrimitiveType.Cube, new Vector3(0f, 0.04f, -0.175f), new Vector3(0.18f, 0.44f, 0.02f), stripeMat);
                CreateVisualPart(torsoPivot, "Shorts", PrimitiveType.Cube, new Vector3(0f, -0.42f, 0f), new Vector3(0.50f, 0.24f, 0.32f), shortsMat);

                var headPivot = new GameObject("HeadPivot").transform;
                headPivot.SetParent(torsoPivot, false);
                headPivot.localPosition = new Vector3(0f, 0.56f, 0f);
                CreateVisualPart(headPivot, "Head", PrimitiveType.Sphere, Vector3.zero, Vector3.one * 0.40f, skinMat);
                CreateVisualPart(headPivot, "HairCap", PrimitiveType.Sphere, new Vector3(0f, 0.08f, -0.04f), new Vector3(0.41f, 0.28f, 0.39f), hairMat);
                CreateVisualPart(headPivot, "VisorFacing", PrimitiveType.Cube, new Vector3(0f, 0.02f, 0.19f), new Vector3(0.26f, 0.09f, 0.10f), visorMat);

                Transform leftArm = BuildLimbPivot(torsoPivot, "LeftArmPivot", new Vector3(-0.37f, 0.22f, 0f), new Vector3(0.16f, 0.44f, 0.16f), bodyMat, new Vector3(0f, -0.26f, 0f), isGk ? stripeMat : skinMat, 0.16f);
                Transform rightArm = BuildLimbPivot(torsoPivot, "RightArmPivot", new Vector3(0.37f, 0.22f, 0f), new Vector3(0.16f, 0.44f, 0.16f), bodyMat, new Vector3(0f, -0.26f, 0f), isGk ? stripeMat : skinMat, 0.16f);

                Transform leftLeg = BuildLimbPivot(visualRoot, "LeftLegPivot", new Vector3(-0.15f, 0.52f, 0f), new Vector3(0.18f, 0.46f, 0.18f), skinMat, new Vector3(0f, -0.44f, 0.05f), bootMat, 0.20f);
                Transform rightLeg = BuildLimbPivot(visualRoot, "RightLegPivot", new Vector3(0.15f, 0.52f, 0f), new Vector3(0.18f, 0.46f, 0.18f), skinMat, new Vector3(0f, -0.44f, 0.05f), bootMat, 0.20f);

                anim.Configure(agent, torsoPivot, headPivot, leftArm, rightArm, leftLeg, rightLeg);

                var ring = CreateVisualPart(go.transform, "ActiveRing", PrimitiveType.Cylinder, new Vector3(0f, 0.03f, 0f), new Vector3(1.55f, 0.02f, 1.55f), ringMat);
                ring.SetActive(false);
                var runBadge = CreateVisualPart(go.transform, "RunBadge", PrimitiveType.Sphere, new Vector3(0f, 2.3f, 0f), Vector3.one * 0.22f, runMat);
                runBadge.SetActive(false);

                agent.Initialize(side, role, team, opp, ball, pitch, ballCfg, stats, ring, runBadge, visualRoot, aiBrain);
                agent.ResetToKickoff();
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

        private static void BuildBroadcastCamera(Transform ballTransform, TeamManager homeTeam, PitchConfigSO pitch)
        {
            var mainCamGo = new GameObject("Main Camera");
            mainCamGo.tag = "MainCamera";
            var cam = mainCamGo.AddComponent<Camera>();
            cam.fieldOfView = 34f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Palette.SkyHorizon;
            var urpCamData = mainCamGo.AddComponent<UniversalAdditionalCameraData>();
            urpCamData.renderPostProcessing = true;
            mainCamGo.AddComponent<AudioListener>();
            mainCamGo.AddComponent<CinemachineBrain>();

            var proxy = new GameObject("CameraTargetProxy").AddComponent<BroadcastCameraTarget>();
            proxy.ConfigureWithTeam(ballTransform, homeTeam, pitch);

            var vcamGo = new GameObject("CM_BroadcastCamera");
            var vcam = vcamGo.AddComponent<CinemachineCamera>();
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
        }

        private static MatchHUD BuildHud(MatchManager mm, BallPhysics ball, TeamManager home, TeamManager away, PitchConfigSO pitch, Sprite fillSprite)
        {
            var canvasGo = new GameObject("MatchHUD_Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasGo.AddComponent<GraphicRaycaster>();
            var hud = canvasGo.AddComponent<MatchHUD>();

            TMP_FontAsset font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");

            var topBar = CreatePanel(canvasGo.transform, "TopScoreboard", new Vector2(0.5f, 1f), new Vector2(0f, -52f), new Vector2(480f, 80f), Palette.HudPanel);
            var scoreTxt = CreateText(topBar.transform, "ScoreText", "BLUE  0 - 0  RED", 30, Palette.HudText, new Vector2(0f, 12f), new Vector2(440f, 40f), font);
            var clockTxt = CreateText(topBar.transform, "ClockText", "03:00", 22, Palette.AccentGold, new Vector2(0f, -20f), new Vector2(200f, 30f), font);

            var stBg = CreatePanel(canvasGo.transform, "StaminaBarBg", new Vector2(0f, 0f), new Vector2(180f, 48f), new Vector2(280f, 24f), Palette.HudPanel);
            var stFill = CreateFillBar(stBg.transform, "StaminaFill", fillSprite, Palette.ActiveRing);
            var stLabel = CreateText(canvasGo.transform, "StaminaLabel", "STAMINA", 16, Palette.HudText, new Vector2(100f, 74f), new Vector2(120f, 22f), font);
            stLabel.rectTransform.anchorMin = Vector2.zero;
            stLabel.rectTransform.anchorMax = Vector2.zero;

            var hintBg = CreatePanel(canvasGo.transform, "ControlsHint", new Vector2(1f, 0f), new Vector2(-280f, 48f), new Vector2(520f, 54f), Palette.HudPanel);
            var hintText = CreateText(hintBg.transform, "HintText", "Arrows Move | E Sprint | C Jockey | Q Switch/Run | Q+W Loft | A Lob | S Pass | W Through | D Shoot | Z+D Finesse | ESC Pause", 12, Palette.HudText, Vector2.zero, new Vector2(500f, 46f), font);

            // Minimap Radar (bottom center)
            var radarBg = CreatePanel(canvasGo.transform, "RadarPanel", new Vector2(0.5f, 0f), new Vector2(0f, 88f), new Vector2(240f, 150f), Palette.HudPanel);
            var radarPitch = CreatePanel(radarBg.transform, "RadarPitch", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(226f, 136f), Palette.TurfDark).GetComponent<RectTransform>();
            CreatePanel(radarPitch, "RadarMidLine", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(2f, 136f), Palette.ChalkWhite);
            var activeDot = CreatePanel(radarPitch, "ActiveHighlight", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(15f, 15f), Palette.ActiveRing).GetComponent<RectTransform>();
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
            EditorUtility.SetDirty(radarHud);

            var pwBg = CreatePanel(canvasGo.transform, "PowerBarBg", new Vector2(0.5f, 0f), new Vector2(0f, 182f), new Vector2(340f, 26f), Palette.HudPanel);
            var pwFill = CreateFillBar(pwBg.transform, "PowerFill", fillSprite, Palette.PowerLow);
            pwBg.SetActive(false);

            var overheadBg = CreatePanel(canvasGo.transform, "OverheadPowerBar", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(78f, 11f), Palette.HudPanel);
            var overheadFill = CreateFillBar(overheadBg.transform, "OverheadPowerFill", fillSprite, Palette.PowerLow);
            overheadBg.SetActive(false);

            var finesse = CreateText(canvasGo.transform, "FinesseBadge", "FINESSE [Z]", 20, Palette.AccentGold, new Vector2(0f, -330f), new Vector2(240f, 32f), font);
            finesse.gameObject.SetActive(false);

            var countdown = CreateText(canvasGo.transform, "CountdownText", "3", 88, Palette.AccentGold, Vector2.zero, new Vector2(520f, 130f), font);
            countdown.gameObject.SetActive(false);

            var replayBadge = CreatePanel(canvasGo.transform, "ReplayBadge", new Vector2(0.5f, 1f), new Vector2(0f, -120f), new Vector2(340f, 40f), Palette.AwayPrimary);
            CreateText(replayBadge.transform, "Label", "REPLAY  [SPACE TO SKIP]", 18, Palette.HudText, Vector2.zero, new Vector2(320f, 34f), font);
            replayBadge.SetActive(false);

            var goalRoot = CreatePanel(canvasGo.transform, "GoalBanner", new Vector2(0.5f, 0.5f), new Vector2(0f, 120f), new Vector2(780f, 124f), Palette.HudPanel).GetComponent<RectTransform>();
            var goalTxt = CreateText(goalRoot, "GoalText", "GOAL!", 56, Palette.AccentGold, Vector2.zero, new Vector2(740f, 100f), font);
            goalRoot.gameObject.SetActive(false);

            var ftPanel = CreatePanel(canvasGo.transform, "FullTimePanel", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(620f, 360f), Palette.HudPanel);
            var ftScore = CreateText(ftPanel.transform, "FullTimeScore", "FULL TIME", 42, Palette.HudText, new Vector2(0f, 75f), new Vector2(560f, 110f), font);
            var ftStats = CreateText(ftPanel.transform, "FullTimeStats", "Shots: 0 - 0", 24, Palette.ActiveRing, new Vector2(0f, -8f), new Vector2(460f, 40f), font);
            var rematchBtn = CreateButton(ftPanel.transform, "RematchButton", "REMATCH", new Vector2(0f, -95f), new Vector2(260f, 64f), Palette.HomePrimary, 28, font);
            ftPanel.SetActive(false);

            // Title Menu Overlay
            var titlePanel = CreatePanel(canvasGo.transform, "TitleMenuPanel", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760f, 540f), Palette.HudPanel);
            CreateText(titlePanel.transform, "GameTitle", "STRIKE ELEVEN ONLINE", 48, Palette.AccentGold, new Vector2(0f, 190f), new Vector2(700f, 70f), font);
            var careerTxt = CreateText(titlePanel.transform, "CareerStatsText", "Career: 0W - 0D - 0L | Goals: 0:0", 22, Palette.ActiveRing, new Vector2(0f, 130f), new Vector2(640f, 36f), font);
            var playBtn = CreateButton(titlePanel.transform, "PlayVsAiButton", "PLAY VS AI (5v5)", new Vector2(0f, 55f), new Vector2(360f, 60f), Palette.HomePrimary, 26, font);
            var onlineBtn = CreateButton(titlePanel.transform, "Online1v1Button", "ONLINE 1v1 (HOST / JOIN)", new Vector2(0f, -18f), new Vector2(360f, 60f), Palette.AwayPrimary, 22, font);
            var titleControlsBtn = CreateButton(titlePanel.transform, "TitleControlsButton", "CONTROLS: ARROWS", new Vector2(0f, -88f), new Vector2(360f, 48f), Palette.HudBorder, 19, font);
            var titleMuteBtn = CreateButton(titlePanel.transform, "TitleMuteButton", "SOUND: ON", new Vector2(-95f, -152f), new Vector2(170f, 48f), Palette.HudBorder, 19, font);
            var quitBtn = CreateButton(titlePanel.transform, "QuitButton", "QUIT", new Vector2(95f, -152f), new Vector2(170f, 48f), Palette.HudBorder, 19, font);

            // Online Sub-panel
            var onlinePanel = CreatePanel(titlePanel.transform, "OnlinePanel", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(660f, 420f), Palette.HudPanel);
            CreateText(onlinePanel.transform, "OnlineTitle", "ONLINE 1v1 (LISTEN SERVER)", 30, Palette.AccentGold, new Vector2(0f, 145f), new Vector2(600f, 44f), font);
            var hostBtn = CreateButton(onlinePanel.transform, "HostButton", "HOST MATCH (PORT 7777)", new Vector2(0f, 72f), new Vector2(380f, 56f), Palette.HomePrimary, 22, font);
            var ipInput = CreateInputField(onlinePanel.transform, "JoinIpInput", "127.0.0.1", new Vector2(0f, -4f), new Vector2(380f, 50f), font);
            var joinBtn = CreateButton(onlinePanel.transform, "JoinButton", "JOIN MATCH", new Vector2(0f, -72f), new Vector2(380f, 56f), Palette.AwayPrimary, 22, font);
            var onlineStatus = CreateText(onlinePanel.transform, "OnlineStatusText", "Ready (Port 7777)", 18, Palette.ActiveRing, new Vector2(0f, -125f), new Vector2(560f, 30f), font);
            var backBtn = CreateButton(onlinePanel.transform, "OnlineBackButton", "BACK", new Vector2(0f, -168f), new Vector2(200f, 44f), Palette.HudBorder, 18, font);
            onlinePanel.SetActive(false);

            // Pause Overlay
            var pausePanel = CreatePanel(canvasGo.transform, "PausePanel", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(460f, 440f), Palette.HudPanel);
            CreateText(pausePanel.transform, "PauseTitle", "PAUSED", 38, Palette.AccentGold, new Vector2(0f, 165f), new Vector2(380f, 54f), font);
            var resumeBtn = CreateButton(pausePanel.transform, "ResumeButton", "RESUME", new Vector2(0f, 90f), new Vector2(280f, 52f), Palette.HomePrimary, 22, font);
            var pauseRematchBtn = CreateButton(pausePanel.transform, "PauseRematchButton", "REMATCH", new Vector2(0f, 24f), new Vector2(280f, 52f), Palette.HudBorder, 22, font);
            var pauseControlsBtn = CreateButton(pausePanel.transform, "PauseControlsButton", "CONTROLS: ARROWS", new Vector2(0f, -38f), new Vector2(280f, 48f), Palette.HudBorder, 19, font);
            var pauseMuteBtn = CreateButton(pausePanel.transform, "PauseMuteButton", "SOUND: ON", new Vector2(0f, -98f), new Vector2(280f, 48f), Palette.HudBorder, 19, font);
            var mainMenuBtn = CreateButton(pausePanel.transform, "MainMenuButton", "MAIN MENU", new Vector2(0f, -158f), new Vector2(280f, 48f), Palette.AwayPrimary, 19, font);
            pausePanel.SetActive(false);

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
            return hud;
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
            go.GetComponent<Image>().color = color;
            return go;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 pos, Vector2 size, Color bgColor, int fontSize, TMP_FontAsset font)
        {
            var go = CreatePanel(parent, name, new Vector2(0.5f, 0.5f), pos, size, bgColor);
            var btn = go.AddComponent<Button>();
            CreateText(go.transform, "Label", label, fontSize, Palette.HudText, Vector2.zero, size - new Vector2(12f, 6f), font);
            return btn;
        }

        private static TMP_InputField CreateInputField(Transform parent, string name, string defaultText, Vector2 pos, Vector2 size, TMP_FontAsset font)
        {
            var go = CreatePanel(parent, name, new Vector2(0.5f, 0.5f), pos, size, Palette.DarkHair);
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
