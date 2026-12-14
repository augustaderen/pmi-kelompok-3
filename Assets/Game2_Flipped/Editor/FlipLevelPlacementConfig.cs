using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Flip.Editor
{
    [Serializable]
    public class MovingPlatformPlacement
    {
        public string name;
        public Vector3 position;
        public Vector2 moveOffset;
        public float speed;
        public float pauseDuration;
    }

    /// <summary>
    /// Stores editable Moving Platform placements for Level2 and Level3 so manual Scene View edits are preserved.
    /// </summary>
    public class FlipLevelPlacementConfig : ScriptableObject
    {
        public List<MovingPlatformPlacement> level2Platforms = new List<MovingPlatformPlacement>();
        public List<MovingPlatformPlacement> level3Platforms = new List<MovingPlatformPlacement>();

        private const string AssetPath = "Assets/Game2_Flipped/Editor/FlipLevelPlacementConfig.asset";

        public static FlipLevelPlacementConfig LoadOrCreate()
        {
            var cfg = AssetDatabase.LoadAssetAtPath<FlipLevelPlacementConfig>(AssetPath);
            if (cfg != null)
                return cfg;

            cfg = CreateInstance<FlipLevelPlacementConfig>();
            cfg.level2Platforms = new List<MovingPlatformPlacement>
            {
                new MovingPlatformPlacement { name = "MovingPlatform_Horizontal_1", position = new Vector3(10f, -4f, 0f), moveOffset = new Vector2(3f, 0f), speed = 2.5f, pauseDuration = 0f },
                new MovingPlatformPlacement { name = "MovingPlatform_Horizontal_2", position = new Vector3(20f, 2f, 0f), moveOffset = new Vector2(4f, 0f), speed = 3f, pauseDuration = 0f },
                new MovingPlatformPlacement { name = "MovingPlatform_Vertical_1", position = new Vector3(15f, -2.5f, 0f), moveOffset = new Vector2(0f, 4f), speed = 2.5f, pauseDuration = 0f },
                new MovingPlatformPlacement { name = "MovingPlatform_Pause_1", position = new Vector3(25f, 1f, 0f), moveOffset = new Vector2(0f, -3.5f), speed = 2.5f, pauseDuration = 1.5f }
            };
            cfg.level3Platforms = new List<MovingPlatformPlacement>
            {
                new MovingPlatformPlacement { name = "MovingPlatform_Horizontal_1", position = new Vector3(9.5f, -2f, 0f), moveOffset = new Vector2(4f, 0f), speed = 3f, pauseDuration = 0f },
                new MovingPlatformPlacement { name = "MovingPlatform_Vertical_1", position = new Vector3(16.5f, -2f, 0f), moveOffset = new Vector2(0f, 4f), speed = 3f, pauseDuration = 0f },
                new MovingPlatformPlacement { name = "MovingPlatform_Pause_1", position = new Vector3(23.5f, 0f, 0f), moveOffset = new Vector2(4f, 0f), speed = 3f, pauseDuration = 1.2f }
            };

            AssetDatabase.CreateAsset(cfg, AssetPath);
            AssetDatabase.SaveAssets();
            return cfg;
        }
    }
}
