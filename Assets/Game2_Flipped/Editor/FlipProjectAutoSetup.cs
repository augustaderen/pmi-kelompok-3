using UnityEditor;
using UnityEngine;
using Flip.Player;
using Flip.Gameplay;

namespace Flip.Editor
{
    [InitializeOnLoad]
    public static class FlipProjectAutoSetup
    {
        static FlipProjectAutoSetup()
        {
            EditorApplication.delayCall += () =>
            {
                if (!System.IO.File.Exists("Assets/Game2_Flipped/Prefabs/Player/Player.prefab"))
                {
                    RunFullSetup();
                }
            };
        }

        [MenuItem("FLIP/Run Full Auto Setup")]
        public static void RunFullSetup()
        {
            EnsureGroundLayer();
            CreatePlayerPrefab();
            CreateCoinPrefab();
            CreateSpikePrefab();
            CreateExitDoorPrefab();
            CreateMovingPlatformPrefab();
            CreateMechanicalBatPrefab();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[FLIP] Full Auto Setup completed successfully!");
        }

        public static int EnsureGroundLayer()
        {
            int existing = LayerMask.NameToLayer("Ground");
            if (existing >= 0 && existing <= 31)
                return existing;

            var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var layers = tagManager.FindProperty("layers");
            for (int i = 8; i < layers.arraySize; i++)
            {
                var prop = layers.GetArrayElementAtIndex(i);
                if (string.IsNullOrEmpty(prop.stringValue))
                {
                    prop.stringValue = "Ground";
                    tagManager.ApplyModifiedProperties();
                    return i;
                }
            }
            return 0;
        }

        private static void CreatePlayerPrefab()
        {
            var go = new GameObject("Player");
            go.tag = "Player";

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game2_Flipped/Sprites/Characters/player_robot.png");
            sr.sortingOrder = 10;

            var rb = go.AddComponent<Rigidbody2D>();
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.gravityScale = 3f;

            var col = go.AddComponent<CapsuleCollider2D>();
            col.direction = CapsuleDirection2D.Vertical;
            col.size = new Vector2(0.8f, 0.95f);
            col.sharedMaterial = EnsureNoFrictionMaterial();

            int groundLayer = EnsureGroundLayer();
            var checker = go.AddComponent<GroundChecker>();
            var so = new SerializedObject(checker);
            so.FindProperty("groundLayer").intValue = 1 << groundLayer;
            so.ApplyModifiedPropertiesWithoutUndo();

            var pc = go.AddComponent<PlayerController>();
            var pcSo = new SerializedObject(pc);
            pcSo.FindProperty("jumpForce").floatValue = 16.5f;
            var charsProp = pcSo.FindProperty("characterSprites");
            charsProp.arraySize = 3;
            charsProp.GetArrayElementAtIndex(0).objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game2_Flipped/Sprites/Characters/player_robot.png");
            charsProp.GetArrayElementAtIndex(1).objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game2_Flipped/Sprites/Characters/player_engineer.png");
            charsProp.GetArrayElementAtIndex(2).objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game2_Flipped/Sprites/Characters/player_cyber.png");
            pcSo.ApplyModifiedPropertiesWithoutUndo();
            go.AddComponent<GravityFlip>();

            PrefabUtility.SaveAsPrefabAsset(go, "Assets/Game2_Flipped/Prefabs/Player/Player.prefab");
            Object.DestroyImmediate(go);
        }

        public static PhysicsMaterial2D EnsureNoFrictionMaterial()
        {
            System.IO.Directory.CreateDirectory("Assets/Game2_Flipped/Materials");
            string path = "Assets/Game2_Flipped/Materials/PlayerNoFriction.physicsMaterial2D";
            var mat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
            if (mat == null)
            {
                mat = new PhysicsMaterial2D("PlayerNoFriction")
                {
                    friction = 0f,
                    bounciness = 0f
                };
                AssetDatabase.CreateAsset(mat, path);
                AssetDatabase.SaveAssets();
            }
            return mat;
        }

        private static void CreateCoinPrefab()
        {
            var go = new GameObject("Coin");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game2_Flipped/Sprites/Objects/coin.png");
            sr.sortingOrder = 5;

            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.4f;

            go.AddComponent<Coin>();

            PrefabUtility.SaveAsPrefabAsset(go, "Assets/Game2_Flipped/Prefabs/Gameplay/Coin.prefab");
            Object.DestroyImmediate(go);
        }

        private static void CreateSpikePrefab()
        {
            var go = new GameObject("Spike");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game2_Flipped/Sprites/Objects/spike.png");
            sr.sortingOrder = 5;

            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(0.9f, 0.6f);
            col.offset = new Vector2(0f, -0.2f);

            go.AddComponent<Spike>();

            PrefabUtility.SaveAsPrefabAsset(go, "Assets/Game2_Flipped/Prefabs/Gameplay/Spike.prefab");
            Object.DestroyImmediate(go);
        }

        private static void CreateExitDoorPrefab()
        {
            var go = new GameObject("ExitDoor");
            var locked = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game2_Flipped/Sprites/Objects/exit_door_locked.png");
            var unlocked = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game2_Flipped/Sprites/Objects/exit_door_unlocked.png");

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = locked != null ? locked : AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game2_Flipped/Sprites/Objects/exit_door.png");
            sr.sortingOrder = 4;

            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(0.85f, 1.4f);

            var door = go.AddComponent<ExitDoor>();
            var so = new SerializedObject(door);
            so.FindProperty("lockedSprite").objectReferenceValue = locked;
            so.FindProperty("unlockedSprite").objectReferenceValue = unlocked;
            so.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(go, "Assets/Game2_Flipped/Prefabs/Gameplay/ExitDoor.prefab");
            Object.DestroyImmediate(go);
        }

        private static void CreateMovingPlatformPrefab()
        {
            var go = new GameObject("MovingPlatform");
            int groundLayer = EnsureGroundLayer();
            if (groundLayer >= 0 && groundLayer <= 31)
                go.layer = groundLayer;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game2_Flipped/Sprites/Objects/moving_platform.png");
            sr.sortingOrder = 2;

            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(3f, 0.75f);
            col.sharedMaterial = EnsureNoFrictionMaterial();

            go.AddComponent<MovingPlatform>();

            PrefabUtility.SaveAsPrefabAsset(go, "Assets/Game2_Flipped/Prefabs/Gameplay/MovingPlatform.prefab");
            Object.DestroyImmediate(go);
        }

        private static void CreateMechanicalBatPrefab()
        {
            var go = new GameObject("MechanicalBat");
            var batSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game2_Flipped/Sprites/Characters/mechanical_bat.png");

            Vector2[] offsets =
            {
                Vector2.zero,
                new Vector2(-0.8f, 0.5f),
                new Vector2(0.8f, 0.4f),
                new Vector2(-0.6f, -0.5f),
                new Vector2(0.7f, -0.4f)
            };

            for (int i = 0; i < offsets.Length; i++)
            {
                var child = new GameObject($"Bat_{i + 1}");
                child.transform.SetParent(go.transform, false);
                child.transform.localPosition = offsets[i];
                var sr = child.AddComponent<SpriteRenderer>();
                sr.sprite = batSprite;
                sr.sortingOrder = 6;
                sr.flipX = true;
            }

            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(2.6f, 1.8f);

            go.AddComponent<MechanicalBat>();

            PrefabUtility.SaveAsPrefabAsset(go, "Assets/Game2_Flipped/Prefabs/Gameplay/MechanicalBat.prefab");
            Object.DestroyImmediate(go);
        }
    }
}
