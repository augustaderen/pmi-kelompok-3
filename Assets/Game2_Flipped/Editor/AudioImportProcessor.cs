using UnityEditor;
using UnityEngine;

namespace Flip.Editor
{
    /// <summary>
    /// Automatically configures audio import settings for Music (looping BGM) and SFX.
    /// </summary>
    public class AudioImportProcessor : AssetPostprocessor
    {
        private void OnPreprocessAudio()
        {
            var importer = (AudioImporter)assetImporter;
            var settings = importer.defaultSampleSettings;

            if (assetPath.StartsWith("Assets/Game2_Flipped/Audio/Music/"))
            {
                settings.loadType = AudioClipLoadType.Streaming;
                settings.compressionFormat = AudioCompressionFormat.Vorbis;
                settings.quality = 0.7f;
                importer.defaultSampleSettings = settings;
            }
            else if (assetPath.StartsWith("Assets/Game2_Flipped/Audio/SFX/"))
            {
                settings.loadType = AudioClipLoadType.DecompressOnLoad;
                settings.compressionFormat = AudioCompressionFormat.ADPCM;
                importer.defaultSampleSettings = settings;
            }
        }
    }
}
