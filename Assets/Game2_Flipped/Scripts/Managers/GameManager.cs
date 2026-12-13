using UnityEngine;
using UnityEngine.SceneManagement;

namespace Flip.Managers
{
    /// <summary>
    /// Persists coin count, per-level coin gating, and global 3-life system across scenes.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public const int MaxLives = 3;

        public int TotalCoins { get; private set; }
        public int Lives { get; private set; } = MaxLives;
        public int LevelCoinsCollected { get; private set; }
        public int LevelCoinsTotal { get; private set; }
        public bool AllLevelCoinsCollected => LevelCoinsTotal == 0 || LevelCoinsCollected >= LevelCoinsTotal;

        public event System.Action<int> OnCoinsChanged;
        public event System.Action<int, int> OnLevelCoinsChanged;
        public event System.Action OnAllCoinsCollected;
        public event System.Action<int> OnLivesChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            Lives = DeveloperSettings.Instance != null ? DeveloperSettings.Instance.StartingLives : MaxLives;
            SceneManager.sceneLoaded += OnSceneLoaded;
            RefreshLevelCoinCount();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                SceneManager.sceneLoaded -= OnSceneLoaded;
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            RefreshLevelCoinCount();
        }

        public void RefreshLevelCoinCount()
        {
            LevelCoinsCollected = 0;
            LevelCoinsTotal = FindObjectsOfType<Flip.Gameplay.Coin>().Length;
            OnLevelCoinsChanged?.Invoke(LevelCoinsCollected, LevelCoinsTotal);
        }

        public void AddCoin(int amount = 1)
        {
            TotalCoins += amount;
            LevelCoinsCollected++;
            OnCoinsChanged?.Invoke(TotalCoins);
            OnLevelCoinsChanged?.Invoke(LevelCoinsCollected, LevelCoinsTotal);

            if (LevelCoinsTotal > 0 && LevelCoinsCollected >= LevelCoinsTotal)
            {
                OnAllCoinsCollected?.Invoke();
            }
        }

        public void ResetCoins()
        {
            TotalCoins = 0;
            LevelCoinsCollected = 0;
            OnCoinsChanged?.Invoke(TotalCoins);
            OnLevelCoinsChanged?.Invoke(LevelCoinsCollected, LevelCoinsTotal);
        }

        public void ResetGameProgress()
        {
            Lives = DeveloperSettings.Instance != null ? DeveloperSettings.Instance.StartingLives : MaxLives;
            TotalCoins = 0;
            LevelCoinsCollected = 0;
            OnLivesChanged?.Invoke(Lives);
            OnCoinsChanged?.Invoke(TotalCoins);
            OnLevelCoinsChanged?.Invoke(LevelCoinsCollected, LevelCoinsTotal);
        }

        public static void ReturnToMainHub()
        {
            Time.timeScale = 1f;
            if (Instance != null)
            {
                Destroy(Instance.gameObject);
                Instance = null;
            }
            if (AudioManager.Instance != null)
            {
                Destroy(AudioManager.Instance.gameObject);
            }
            if (DeveloperSettings.Instance != null)
            {
                Destroy(DeveloperSettings.Instance.gameObject);
            }
            SceneManager.LoadScene("MainHub");
        }

        public void LoseLifeAndHandleRestart(int reduction = 1)
        {
            Lives = Mathf.Max(0, Lives - Mathf.Max(1, reduction));
            OnLivesChanged?.Invoke(Lives);

            if (Lives <= 0)
            {
                bool resetCoins = DeveloperSettings.Instance == null || DeveloperSettings.Instance.ResetCoinsOnGameOver;
                Lives = DeveloperSettings.Instance != null ? DeveloperSettings.Instance.StartingLives : MaxLives;
                if (resetCoins) TotalCoins = 0;
                OnLivesChanged?.Invoke(Lives);
                OnCoinsChanged?.Invoke(TotalCoins);
                SceneManager.LoadScene("Level1");
            }
            else
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }
}
