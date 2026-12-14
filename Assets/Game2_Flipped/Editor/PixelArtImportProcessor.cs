using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Flip.Editor
{
    /// <summary>
    /// Automatically configures pixel-art import settings for all sprites and tilesets
    /// under Assets/Sprites/ and Assets/Tilesets/.
    /// </summary>
    public class PixelArtImportProcessor : AssetPostprocessor
    {
        private const float PixelsPerUnit = 16f;

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Game2_Flipped/Sprites/") && !assetPath.StartsWith("Assets/Game2_Flipped/Tilesets/"))
                return;

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.maxTextureSize = 2048;

            if (assetPath.EndsWith("factory_tileset.png"))
            {
                importer.spriteImportMode = SpriteImportMode.Multiple;
                importer.spritesheet = CreateTilesetSlices();
            }
            else
            {
                importer.spriteImportMode = SpriteImportMode.Single;
            }
        }

        private static SpriteMetaData[] CreateTilesetSlices()
        {
            string[] names =
            {
                "factory_floor", "factory_wall", "factory_caution", "factory_crate",
                "factory_pipe", "factory_platform", "factory_unused_1", "factory_unused_2"
            };

            var slices = new List<SpriteMetaData>();
            int tileSize = 16;
            int cols = 4;
            int rows = 2;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    int index = r * cols + c;
                    // Unity texture coordinates start at bottom-left
                    int y = (rows - 1 - r) * tileSize;
                    slices.Add(new SpriteMetaData
                    {
                        name = names[index],
                        rect = new Rect(c * tileSize, y, tileSize, tileSize),
                        alignment = (int)SpriteAlignment.Center,
                        pivot = new Vector2(0.5f, 0.5f)
                    });
                }
            }

            return slices.ToArray();
        }
    }
}
