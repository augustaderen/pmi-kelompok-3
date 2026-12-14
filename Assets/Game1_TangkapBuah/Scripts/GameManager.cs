using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TangkapBuah
{
public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver
    }

    public static GameManager Instance { get; private set; }

    private const string HighScoreKey = "TangkapBuah_HighScore";

    [Header("Gameplay")]
    [SerializeField] private int startingLives = 3;
    [SerializeField] private FruitSpawner fruitSpawner;
    [SerializeField] private Transform basketTransform;

    [Header("UI Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("UI Texts")]
    [SerializeField] private TextMeshProUGUI menuHighScoreText;
    [SerializeField] private TextMeshProUGUI hudScoreText;
    [SerializeField] private TextMeshProUGUI hudLivesText;
    [SerializeField] private TextMeshProUGUI gameOverScoreText;
    [SerializeField] private TextMeshProUGUI gameOverHighScoreText;

    [Header("Heart Icons (Optional)")]
    [SerializeField] private Image[] heartIcons;

    public GameState CurrentState { get; private set; } = GameState.MainMenu;

    private int score;
    private int highScore;
    private int lives;
    private Vector3 basketStartPos;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        if (basketTransform != null)
        {
            basketStartPos = basketTransform.position;
        }
    }

    private void Start()
    {
        ShowMainMenu();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (CurrentState == GameState.Playing)
            {
                PauseGame();
            }
            else if (CurrentState == GameState.Paused)
            {
                ResumeGame();
            }
        }
    }

    public void StartGame()
    {
        PlayClickSound();
        score = 0;
        lives = startingLives;
        Time.timeScale = 1f;

        if (basketTransform != null)
        {
            basketTransform.position = basketStartPos;
        }

        if (fruitSpawner != null)
        {
            fruitSpawner.ClearAllFruits();
            fruitSpawner.ResetDifficulty();
        }

        CurrentState = GameState.Playing;
        SetPanels(false, true, false, false);
        UpdateHUD();
    }

    public void PauseGame()
    {
        if (CurrentState != GameState.Playing) return;
        PlayClickSound();
        CurrentState = GameState.Paused;
        Time.timeScale = 0f;
        SetPanels(false, true, true, false);
    }

    public void ResumeGame()
    {
        if (CurrentState != GameState.Paused) return;
        PlayClickSound();
        CurrentState = GameState.Playing;
        Time.timeScale = 1f;
        SetPanels(false, true, false, false);
    }

    public void RestartGame()
    {
        StartGame();
    }

    public void BackToHome()
    {
        PlayClickSound();
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainHub");
    }

    public void ShowMainMenu()
    {
        Time.timeScale = 1f;
        CurrentState = GameState.MainMenu;
        if (fruitSpawner != null)
        {
            fruitSpawner.ClearAllFruits();
        }
        SetPanels(true, false, false, false);
        if (menuHighScoreText != null)
        {
            menuHighScoreText.text = "High Score: " + highScore;
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt(HighScoreKey, highScore);
            PlayerPrefs.Save();
        }

        int difficultyLevel = score / 50;
        if (fruitSpawner != null)
        {
            fruitSpawner.UpdateDifficulty(difficultyLevel);
        }

        UpdateHUD();
    }

    public void LoseLife()
    {
        lives = Mathf.Max(0, lives - 1);
        UpdateHUD();

        if (lives <= 0)
        {
            TriggerGameOver();
        }
    }

    private void TriggerGameOver()
    {
        CurrentState = GameState.GameOver;
        Time.timeScale = 1f;
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGameOver();
        }

        SetPanels(false, false, false, true);
        if (gameOverScoreText != null)
        {
            gameOverScoreText.text = "Skor Akhir: " + score;
        }
        if (gameOverHighScoreText != null)
        {
            gameOverHighScoreText.text = "High Score: " + highScore;
        }
    }

    private void UpdateHUD()
    {
        if (hudScoreText != null)
        {
            hudScoreText.text = "Skor: " + score;
        }
        if (hudLivesText != null)
        {
            hudLivesText.text = "Nyawa: " + lives;
        }
        if (heartIcons != null)
        {
            for (int i = 0; i < heartIcons.Length; i++)
            {
                if (heartIcons[i] != null)
                {
                    heartIcons[i].enabled = i < lives;
                }
            }
        }
    }

    private void SetPanels(bool mainMenu, bool hud, bool pause, bool gameOver)
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(mainMenu);
        if (hudPanel != null) hudPanel.SetActive(hud);
        if (pausePanel != null) pausePanel.SetActive(pause);
        if (gameOverPanel != null) gameOverPanel.SetActive(gameOver);
    }

    private void PlayClickSound()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayClick();
        }
    }
}


}

