using UnityEngine;
using Flip.Player;
using Flip.UI;

namespace Flip.Managers
{
    /// <summary>
    /// Centralized Inspector configuration for FLIP: The Upside Down Factory.
    /// Persists across scenes via DontDestroyOnLoad.
    /// </summary>
    public class DeveloperSettings : MonoBehaviour
    {
        public static DeveloperSettings Instance { get; private set; }

        [Header("Player")]
        [SerializeField] private float moveSpeed = 6f;
        [SerializeField] private float jumpForce = 16.5f;
        [SerializeField] private float gravityScale = 3f;
        [SerializeField] private float fallMinY = -10f;
        [SerializeField] private float fallMaxY = 10f;

        [Header("Gravity Flip")]
        [SerializeField] private bool automaticFlipEnabled = true;
        [SerializeField] private float flipInterval = 5f;
        [SerializeField] private float cameraRotateDuration = 0.5f;
        [Range(0f, 1f)]
        [SerializeField] private float flipSoundVolumeScale = 1f;

        [Header("Moving Platform")]
        [SerializeField] private bool enableMovingPlatform = true;
        [SerializeField] private float platformSpeedMultiplier = 1f;
        [SerializeField] private float defaultPlatformDistance = 4f;

        [Header("Enemy (Mechanical Bat)")]
        [SerializeField] private bool enableMechanicalBat = true;
        [SerializeField] private float mechanicalBatSpeed = 4f;
        [SerializeField] private int enemyLifeReduction = 1;

        [Header("Audio")]
        [Range(0f, 1f)]
        [SerializeField] private float defaultBGMVolume = 0.5f;
        [Range(0f, 1f)]
        [SerializeField] private float defaultSFXVolume = 0.8f;
        [SerializeField] private bool bgmEnabled = true;
        [SerializeField] private bool sfxEnabled = true;

        [Header("Gameplay")]
        [SerializeField] private int startingLives = 3;
        [SerializeField] private int coinValue = 1;
        [SerializeField] private float respawnDelay = 0f;
        [SerializeField] private bool resetCoinsOnGameOver = true;

        [Header("Developer Debug Tools")]
        [SerializeField] private bool developerDebugMode = false;

        public float MoveSpeed => moveSpeed;
        public float JumpForce => jumpForce;
        public float GravityScale => gravityScale;
        public float FallMinY => fallMinY;
        public float FallMaxY => fallMaxY;

        public bool AutomaticFlipEnabled => automaticFlipEnabled;
        public float FlipInterval => flipInterval;
        public float CameraRotateDuration => cameraRotateDuration;
        public float FlipSoundVolumeScale => flipSoundVolumeScale;

        public bool EnableMovingPlatform => enableMovingPlatform;
        public float PlatformSpeedMultiplier => platformSpeedMultiplier;
        public float DefaultPlatformDistance => defaultPlatformDistance;

        public bool EnableMechanicalBat => enableMechanicalBat;
        public float MechanicalBatSpeed => mechanicalBatSpeed;
        public int EnemyLifeReduction => Mathf.Max(1, enemyLifeReduction);

        public float DefaultBGMVolume => defaultBGMVolume;
        public float DefaultSFXVolume => defaultSFXVolume;
        public bool BGMEnabled => bgmEnabled;
        public bool SFXEnabled => sfxEnabled;

        public int StartingLives => Mathf.Max(1, startingLives);
        public int CoinValue => Mathf.Max(1, coinValue);
        public float RespawnDelay => Mathf.Max(0f, respawnDelay);
        public bool ResetCoinsOnGameOver => resetCoinsOnGameOver;
        public bool DeveloperDebugMode => developerDebugMode;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnGUI()
        {
            if (!developerDebugMode)
                return;

            var player = FindObjectOfType<PlayerController>();
            var flip = FindObjectOfType<GravityFlip>();

            string gravText = player != null ? (player.GravityDirection == 1 ? "Normal (Down)" : "Flipped (Up)") : "N/A";
            string flipTimerText = flip != null ? $"{flip.RemainingTime:F1}s" : "N/A";
            int lives = GameManager.Instance != null ? GameManager.Instance.Lives : startingLives;
            int charIdx = PlayerPrefs.GetInt(CharacterSelectionUI.SelectedCharacterKey, 0);
            string[] names = { "VOLT-BOT", "RUSTY", "SPARKY" };
            string charName = charIdx >= 0 && charIdx < names.Length ? names[charIdx] : charIdx.ToString();

            GUI.Box(new Rect(Screen.width - 270, 15, 255, 110), "DEVELOPER DEBUG");
            GUI.Label(new Rect(Screen.width - 260, 40, 235, 20), $"Gravity: {gravText}");
            GUI.Label(new Rect(Screen.width - 260, 60, 235, 20), $"Next Flip: {flipTimerText}");
            GUI.Label(new Rect(Screen.width - 260, 80, 235, 20), $"Lives: {lives}");
            GUI.Label(new Rect(Screen.width - 260, 100, 235, 20), $"Character: {charName}");
        }
    }
}
