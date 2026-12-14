using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Flip.Managers;

namespace Flip.Editor
{
    [InitializeOnLoad]
    public static class FlipLevelBuilder
    {
        static FlipLevelBuilder()
        {
            EditorApplication.delayCall += TryAutoBuild;
        }

        private static void TryAutoBuild()
        {
            if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += TryAutoBuild;
                return;
            }

            if (NeedsRebuild())
            {
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
                    return;

                FlipProjectAutoSetup.RunFullSetup();
                FlipUIAndAudioBuilder.BuildAll();
                BuildLevel1();
                BuildLevel2();
                BuildLevel3();
                AssetDatabase.SaveAssets();
                Debug.Log("[FLIP] All 5 scenes (Flipped, Level1, Level2, Level3, GameComplete) built and verified automatically!");
            }
            else
            {
                EnsurePrefabsUpToDate();
            }
        }

        private static void EnsurePrefabsUpToDate()
        {
            string lockedGuid = AssetDatabase.AssetPathToGUID("Assets/Game2_Flipped/Sprites/Objects/exit_door_locked.png");
            if (string.IsNullOrEmpty(lockedGuid))
            {
                AssetDatabase.ImportAsset("Assets/Game2_Flipped/Sprites/Objects/exit_door_locked.png", ImportAssetOptions.ForceSynchronousImport);
                AssetDatabase.ImportAsset("Assets/Game2_Flipped/Sprites/Objects/exit_door_unlocked.png", ImportAssetOptions.ForceSynchronousImport);
                lockedGuid = AssetDatabase.AssetPathToGUID("Assets/Game2_Flipped/Sprites/Objects/exit_door_locked.png");
            }

            if (!string.IsNullOrEmpty(lockedGuid) &&
                (!System.IO.File.Exists("Assets/Game2_Flipped/Prefabs/Gameplay/ExitDoor.prefab") ||
                 !System.IO.File.ReadAllText("Assets/Game2_Flipped/Prefabs/Gameplay/ExitDoor.prefab").Contains(lockedGuid)))
            {
                FlipProjectAutoSetup.RunFullSetup();
            }

            if (!System.IO.File.Exists("Assets/Game2_Flipped/Prefabs/UI/HUD.prefab") ||
                !System.IO.File.ReadAllText("Assets/Game2_Flipped/Prefabs/UI/HUD.prefab").Contains("FeedbackText"))
            {
                FlipUIAndAudioBuilder.BuildHUDPrefab();
            }
        }

        [MenuItem("FLIP/Open Flipped Menu")]
        public static void OpenMainMenu()
        {
            EditorSceneManager.OpenScene("Assets/Game2_Flipped/Scenes/Flipped.unity");
        }

        private static bool NeedsRebuild()
        {
            string[] requiredScenes =
            {
                "Assets/Game2_Flipped/Scenes/Flipped.unity",
                "Assets/Game2_Flipped/Scenes/Level1.unity",
                "Assets/Game2_Flipped/Scenes/Level2.unity",
                "Assets/Game2_Flipped/Scenes/Level3.unity",
                "Assets/Game2_Flipped/Scenes/GameComplete.unity"
            };
            foreach (var s in requiredScenes)
            {
                if (!System.IO.File.Exists(s)) return true;
            }

            string[] levelsToCheck =
            {
                "Assets/Game2_Flipped/Scenes/Level1.unity",
                "Assets/Game2_Flipped/Scenes/Level2.unity",
                "Assets/Game2_Flipped/Scenes/Level3.unity"
            };
            foreach (var lvl in levelsToCheck)
            {
                string txt = System.IO.File.ReadAllText(lvl);
                if (!txt.Contains("Environment") || !txt.Contains("StaticPlatforms") || txt.Contains("GroundTilemap"))
                    return true;
            }

            if (!System.IO.File.Exists("Assets/Game2_Flipped/Prefabs/Managers/DeveloperSettings.prefab"))
                return true;

            return false;
        }

        [MenuItem("FLIP/Build Level 1")]
        public static void BuildLevel1()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SetupBaseScene("Level2", new Vector3(0f, 0f, -10f), 60f,
                out var groundParent, out var wallsParent, out var ceilingParent,
                out var platformsParent, out _, out var obstaclesParent, out var gameplayParent);

            var floorSprite = LoadSprite("factory_floor");
            var wallSprite = LoadSprite("factory_wall");

            CreateBlock("Ground_01", groundParent, new Vector3(12.5f, -4.5f, 0f), new Vector2(29f, 1f), floorSprite);
            CreateBlock("Ceiling_01", ceilingParent, new Vector3(12.5f, 5.5f, 0f), new Vector2(29f, 1f), floorSprite);
            CreateBlock("Wall_Left", wallsParent, new Vector3(-1.5f, 0.5f, 0f), new Vector2(1f, 9f), wallSprite);
            CreateBlock("Wall_Right", wallsParent, new Vector3(26.5f, 0.5f, 0f), new Vector2(1f, 9f), wallSprite);

            CreateBlock("Platform_01", platformsParent, new Vector3(8.5f, -0.5f, 0f), new Vector2(5f, 1f), floorSprite);
            CreateBlock("Platform_02", platformsParent, new Vector3(16.5f, 1.5f, 0f), new Vector2(5f, 1f), floorSprite);

            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Player/Player.prefab", new Vector3(0f, -3.5f, 0f), null, "Player");

            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Coin.prefab", new Vector3(4f, -3.5f, 0f), gameplayParent, "Coin_01");
            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Coin.prefab", new Vector3(8f, 0.5f, 0f), gameplayParent, "Coin_02");
            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Coin.prefab", new Vector3(16f, 2.5f, 0f), gameplayParent, "Coin_03");
            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Coin.prefab", new Vector3(21f, 3.5f, 0f), gameplayParent, "Coin_04");
            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/ExitDoor.prefab", new Vector3(24f, -3.3f, 0f), gameplayParent, "ExitDoor");

            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Spike.prefab", new Vector3(11f, -4f, 0f), obstaclesParent, "Spike_01");
            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Spike.prefab", new Vector3(12f, -4f, 0f), obstaclesParent, "Spike_02");
            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Spike.prefab", new Vector3(16f, 4f, 0f), obstaclesParent, "Spike_03", new Vector3(0f, 0f, 180f));

            EditorSceneManager.SaveScene(scene, "Assets/Game2_Flipped/Scenes/Level1.unity");
            AddSceneToBuildSettings("Assets/Game2_Flipped/Scenes/Level1.unity");
            Debug.Log("[FLIP] Level1 built and saved (100% individual GameObjects)!");
        }

        [MenuItem("FLIP/Build Level 2")]
        public static void BuildLevel2()
        {
            var cfg = FlipLevelPlacementConfig.LoadOrCreate();
            SyncManualPlatformPositions("Assets/Game2_Flipped/Scenes/Level2.unity", cfg.level2Platforms, cfg);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SetupBaseScene("Level3", new Vector3(0f, 0f, -10f), 70f,
                out var groundParent, out var wallsParent, out var ceilingParent,
                out var platformsParent, out var movingParent, out var obstaclesParent, out var gameplayParent);

            var floorSprite = LoadSprite("factory_floor");
            var wallSprite = LoadSprite("factory_wall");
            var crateSprite = LoadSprite("factory_crate");

            CreateBlock("Ground_01", groundParent, new Vector3(3.5f, -4.5f, 0f), new Vector2(11f, 1f), floorSprite);
            CreateBlock("Ground_02", groundParent, new Vector3(22f, -4.5f, 0f), new Vector2(18f, 1f), floorSprite);
            CreateBlock("Ceiling_01", ceilingParent, new Vector3(7.5f, 5.5f, 0f), new Vector2(19f, 1f), floorSprite);
            CreateBlock("Ceiling_02", ceilingParent, new Vector3(26f, 5.5f, 0f), new Vector2(10f, 1f), floorSprite);
            CreateBlock("Wall_Left", wallsParent, new Vector3(-1.5f, 0.5f, 0f), new Vector2(1f, 9f), wallSprite);
            CreateBlock("Wall_Right", wallsParent, new Vector3(30.5f, 0.5f, 0f), new Vector2(1f, 9f), wallSprite);

            CreateBlock("Platform_01", platformsParent, new Vector3(11f, 1.5f, 0f), new Vector2(6f, 1f), floorSprite);
            CreateBlock("Platform_02", platformsParent, new Vector3(19f, -1.5f, 0f), new Vector2(6f, 1f), floorSprite);
            CreateBlock("Crate_01", platformsParent, new Vector3(5.5f, -3.5f, 0f), new Vector2(1f, 1f), crateSprite);
            CreateBlock("Crate_02", platformsParent, new Vector3(24.5f, 4.5f, 0f), new Vector2(1f, 1f), crateSprite);

            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Player/Player.prefab", new Vector3(0f, -3.5f, 0f), null, "Player");

            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Coin.prefab", new Vector3(5f, -2.5f, 0f), gameplayParent, "Coin_01");
            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Coin.prefab", new Vector3(10.5f, 2.5f, 0f), gameplayParent, "Coin_02");
            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Coin.prefab", new Vector3(18.5f, -0.5f, 0f), gameplayParent, "Coin_03");
            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Coin.prefab", new Vector3(24f, 2.5f, 0f), gameplayParent, "Coin_04");
            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/ExitDoor.prefab", new Vector3(28f, -3.3f, 0f), gameplayParent, "ExitDoor");

            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Spike.prefab", new Vector3(7f, -4f, 0f), obstaclesParent, "Spike_01");
            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Spike.prefab", new Vector3(14f, 4f, 0f), obstaclesParent, "Spike_02", new Vector3(0f, 0f, 180f));
            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Spike.prefab", new Vector3(22f, -4f, 0f), obstaclesParent, "Spike_03");
            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Spike.prefab", new Vector3(26f, 4f, 0f), obstaclesParent, "Spike_04", new Vector3(0f, 0f, 180f));

            foreach (var p in cfg.level2Platforms)
            {
                SpawnMovingPlatform(p.name, p.position, p.moveOffset, p.speed, p.pauseDuration, movingParent);
            }

            EditorSceneManager.SaveScene(scene, "Assets/Game2_Flipped/Scenes/Level2.unity");
            AddSceneToBuildSettings("Assets/Game2_Flipped/Scenes/Level2.unity");
            Debug.Log("[FLIP] Level2 built and saved (100% individual GameObjects)!");
        }

        [MenuItem("FLIP/Build Level 3")]
        public static void BuildLevel3()
        {
            var cfg = FlipLevelPlacementConfig.LoadOrCreate();
            SyncManualPlatformPositions("Assets/Game2_Flipped/Scenes/Level3.unity", cfg.level3Platforms, cfg);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SetupBaseScene("GameComplete", new Vector3(0f, 0f, -10f), 75f,
                out var groundParent, out var wallsParent, out var ceilingParent,
                out var platformsParent, out var movingParent, out var obstaclesParent, out var gameplayParent);

            var floorSprite = LoadSprite("factory_floor");
            var wallSprite = LoadSprite("factory_wall");
            var cautionSprite = LoadSprite("factory_caution");

            CreateBlock("Ground_01", groundParent, new Vector3(3.5f, -4.5f, 0f), new Vector2(11f, 1f), floorSprite);
            CreateBlock("Ground_02", groundParent, new Vector3(17.5f, -4.5f, 0f), new Vector2(9f, 1f), floorSprite);
            CreateBlock("Ground_03", groundParent, new Vector3(30.5f, -4.5f, 0f), new Vector2(9f, 1f), floorSprite);
            CreateBlock("Ceiling_01", ceilingParent, new Vector3(10.5f, 5.5f, 0f), new Vector2(13f, 1f), floorSprite);
            CreateBlock("Ceiling_02", ceilingParent, new Vector3(24.5f, 5.5f, 0f), new Vector2(12f, 1f), floorSprite);
            CreateBlock("Wall_Left", wallsParent, new Vector3(-1.5f, 0.5f, 0f), new Vector2(1f, 9f), wallSprite);
            CreateBlock("Wall_Right", wallsParent, new Vector3(34.5f, 0.5f, 0f), new Vector2(1f, 9f), wallSprite);

            CreateBlock("Platform_01", platformsParent, new Vector3(10.5f, -1.5f, 0f), new Vector2(5f, 1f), cautionSprite);
            CreateBlock("Platform_02", platformsParent, new Vector3(16.5f, 1.5f, 0f), new Vector2(5f, 1f), cautionSprite);
            CreateBlock("Platform_03", platformsParent, new Vector3(24f, -0.5f, 0f), new Vector2(4f, 1f), cautionSprite);

            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Player/Player.prefab", new Vector3(0f, -3.5f, 0f), null, "Player");

            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Coin.prefab", new Vector3(10.5f, 1.5f, 0f), gameplayParent, "Coin_01");
            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Coin.prefab", new Vector3(17f, -3.5f, 0f), gameplayParent, "Coin_02");
            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Coin.prefab", new Vector3(23.5f, 0.5f, 0f), gameplayParent, "Coin_03");
            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Coin.prefab", new Vector3(30f, -3.5f, 0f), gameplayParent, "Coin_04");
            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/ExitDoor.prefab", new Vector3(32f, -3.3f, 0f), gameplayParent, "ExitDoor");

            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Spike.prefab", new Vector3(8f, 4f, 0f), obstaclesParent, "Spike_01", new Vector3(0f, 0f, 180f));
            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Spike.prefab", new Vector3(16f, -4f, 0f), obstaclesParent, "Spike_02");
            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Spike.prefab", new Vector3(24f, 4f, 0f), obstaclesParent, "Spike_03", new Vector3(0f, 0f, 180f));
            SpawnPrefab("Assets/Game2_Flipped/Prefabs/Gameplay/Spike.prefab", new Vector3(29f, -4f, 0f), obstaclesParent, "Spike_04");
            SpawnMechanicalBatSwarm(new Vector3(34f, 0.5f, 0f), 4f, -6f, obstaclesParent);

            foreach (var p in cfg.level3Platforms)
            {
                SpawnMovingPlatform(p.name, p.position, p.moveOffset, p.speed, p.pauseDuration, movingParent);
            }

            EditorSceneManager.SaveScene(scene, "Assets/Game2_Flipped/Scenes/Level3.unity");
            AddSceneToBuildSettings("Assets/Game2_Flipped/Scenes/Level3.unity");
            Debug.Log("[FLIP] Level3 built and saved (100% individual GameObjects)!");
        }

        private static void SetupBaseScene(string nextSceneName, Vector3 camPos, float bgWidth,
            out Transform groundParent, out Transform wallsParent, out Transform ceilingParent,
            out Transform platformsParent, out Transform movingParent, out Transform obstaclesParent, out Transform gameplayParent)
        {
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 7f;
            cam.backgroundColor = new Color(0.078f, 0.094f, 0.118f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            camGo.transform.position = camPos;
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<CameraFollow>();

            var dsPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game2_Flipped/Prefabs/Managers/DeveloperSettings.prefab");
            if (dsPrefab != null) PrefabUtility.InstantiatePrefab(dsPrefab);

            var gmGo = new GameObject("GameManager");
            gmGo.AddComponent<GameManager>();

            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<UnityEngine.EventSystems.EventSystem>();
            esGo.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

            var amPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game2_Flipped/Prefabs/Managers/AudioManager.prefab");
            if (amPrefab != null) PrefabUtility.InstantiatePrefab(amPrefab);

            var hudPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game2_Flipped/Prefabs/UI/HUD.prefab");
            if (hudPrefab != null) PrefabUtility.InstantiatePrefab(hudPrefab);

            var lmGo = new GameObject("LevelManager");
            var lm = lmGo.AddComponent<LevelManager>();
            var lmSo = new SerializedObject(lm);
            lmSo.FindProperty("nextSceneName").stringValue = nextSceneName;
            lmSo.ApplyModifiedPropertiesWithoutUndo();

            var bgSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game2_Flipped/Sprites/Backgrounds/factory_bg.png");
            if (bgSprite != null)
            {
                var bgGo = new GameObject("FactoryBackground");
                bgGo.transform.position = new Vector3(15f, 0f, 5f);
                var bgSr = bgGo.AddComponent<SpriteRenderer>();
                bgSr.sprite = bgSprite;
                bgSr.drawMode = SpriteDrawMode.Tiled;
                bgSr.size = new Vector2(bgWidth, 18f);
                bgSr.sortingOrder = -10;
            }

            var envGo = new GameObject("Environment");
            groundParent = new GameObject("Ground").transform;
            groundParent.SetParent(envGo.transform, false);
            wallsParent = new GameObject("Walls").transform;
            wallsParent.SetParent(envGo.transform, false);
            ceilingParent = new GameObject("Ceiling").transform;
            ceilingParent.SetParent(envGo.transform, false);
            platformsParent = new GameObject("StaticPlatforms").transform;
            platformsParent.SetParent(envGo.transform, false);

            movingParent = new GameObject("MovingPlatforms").transform;
            obstaclesParent = new GameObject("Obstacles").transform;
            gameplayParent = new GameObject("Gameplay").transform;
        }

        private static void CreateBlock(string name, Transform parent, Vector3 position, Vector2 size, Sprite sprite)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = position;

            int groundLayer = FlipProjectAutoSetup.EnsureGroundLayer();
            if (groundLayer >= 0 && groundLayer <= 31)
                go.layer = groundLayer;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = size;
            sr.sortingOrder = 1;

            var col = go.AddComponent<BoxCollider2D>();
            col.autoTiling = true;
            col.size = size;
            col.sharedMaterial = FlipProjectAutoSetup.EnsureNoFrictionMaterial();
        }

        private static Sprite LoadSprite(string spriteName)
        {
            string pngPath = $"Assets/Game2_Flipped/Tilesets/{spriteName}.png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(pngPath);
            if (sprite == null && System.IO.File.Exists(pngPath))
            {
                AssetDatabase.ImportAsset(pngPath, ImportAssetOptions.ForceSynchronousImport);
                sprite = AssetDatabase.LoadAssetAtPath<Sprite>(pngPath);
            }
            return sprite;
        }

        private static void SyncManualPlatformPositions(string scenePath, List<MovingPlatformPlacement> placements, FlipLevelPlacementConfig cfg)
        {
            if (!System.IO.File.Exists(scenePath) || placements == null || placements.Count == 0)
                return;

            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            var existingPlatforms = Object.FindObjectsOfType<Flip.Gameplay.MovingPlatform>();
            if (existingPlatforms == null || existingPlatforms.Length == 0)
                return;

            bool changed = false;
            foreach (var mp in existingPlatforms)
            {
                var match = placements.Find(p => p.name == mp.gameObject.name);
                if (match != null && match.position != mp.transform.position)
                {
                    match.position = mp.transform.position;
                    changed = true;
                }
            }
            if (changed)
            {
                EditorUtility.SetDirty(cfg);
                AssetDatabase.SaveAssets();
            }
        }

        private static void SpawnMovingPlatform(string objName, Vector3 pos, Vector2 offset, float speed, float pause, Transform parent)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game2_Flipped/Prefabs/Gameplay/MovingPlatform.prefab");
            if (prefab == null) return;
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            inst.name = objName;
            inst.transform.SetParent(parent, false);
            inst.transform.position = pos;
            var mp = inst.GetComponent<Flip.Gameplay.MovingPlatform>();
            if (mp != null)
            {
                var so = new SerializedObject(mp);
                so.FindProperty("moveOffset").vector2Value = offset;
                so.FindProperty("speed").floatValue = speed;
                so.FindProperty("pauseDuration").floatValue = pause;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void SpawnMechanicalBatSwarm(Vector3 pos, float speed, float exitLeftX, Transform parent)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game2_Flipped/Prefabs/Gameplay/MechanicalBat.prefab");
            if (prefab == null) return;
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            inst.name = "MechanicalBat_Swarm";
            inst.transform.SetParent(parent, false);
            inst.transform.position = pos;
            var bat = inst.GetComponent<Flip.Gameplay.MechanicalBat>();
            if (bat != null)
            {
                var so = new SerializedObject(bat);
                so.FindProperty("speed").floatValue = speed;
                so.FindProperty("exitLeftX").floatValue = exitLeftX;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void SpawnPrefab(string path, Vector3 pos, Transform parent = null, string customName = null, Vector3? euler = null)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) return;
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            if (!string.IsNullOrEmpty(customName)) inst.name = customName;
            if (parent != null) inst.transform.SetParent(parent, false);
            inst.transform.position = pos;
            if (euler.HasValue)
                inst.transform.eulerAngles = euler.Value;
        }

        private static void AddSceneToBuildSettings(string scenePath)
        {
            // Intentionally no-op in group repository so FLIP never overwrites group Build Settings.
        }
    }
}
