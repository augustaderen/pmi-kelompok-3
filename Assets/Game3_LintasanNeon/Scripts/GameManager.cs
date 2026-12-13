using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace LintasanNeon
{
    public class GameManager : MonoBehaviour
    {
        [Header("Pengaturan Spawner Rintangan")]
        public GameObject obstaclePrefab;           // Prefab rintangan yang akan dimunculkan
        public float spawnInterval = 1.35f;         // Jeda waktu antar gelombang rintangan (detik)
        public float spawnZ = 35f;                  // Jarak sumbu Z tempat rintangan muncul

        [Header("Pengaturan UI")]
        public GameObject mainMenuPanel;            // Panel UI Main Menu
        public GameObject hudPanel;                 // Panel UI Skor saat bermain
        public GameObject gameOverPanel;            // Panel UI Game Over
        public TextMeshProUGUI scoreText;           // Teks skor di layar
        public TextMeshProUGUI menuBestScoreText;   // Teks skor terbaik di Main Menu
        public TextMeshProUGUI gameOverScoreText;   // Teks skor akhir & terbaik di Game Over

        private float[] lanePositions = { -2.5f, 0f, 2.5f }; // Posisi X untuk 3 jalur
        private float spawnTimer = 0f;
        private float score = 0f;
        private int highScore = 0;
        private bool isGameStarted = false;
        private bool isGameOver = false;

        // Dipanggil saat scene dibuka: tampilkan Main Menu, muat skor terbaik, dan tahan waktu
        void Start()
        {
            Time.timeScale = 0f;
            isGameStarted = false;
            isGameOver = false;

            highScore = PlayerPrefs.GetInt("HighScore", 0);

            mainMenuPanel.SetActive(true);
            hudPanel.SetActive(false);
            gameOverPanel.SetActive(false);
            UpdateBestScoreUI();
        }

        // Dipanggil setiap frame untuk menambah skor dan memunculkan gelombang rintangan
        void Update()
        {
            if (!isGameStarted || isGameOver) return;

            UpdateScore();
            HandleSpawning();
        }

        // Memulai permainan saat tombol Play di Main Menu ditekan
        public void StartGame()
        {
            isGameStarted = true;
            Time.timeScale = 1f;
            mainMenuPanel.SetActive(false);
            hudPanel.SetActive(true);
        }

        // Menambah skor seiring waktu bertahan hidup dan menampilkannya ke UI
        void UpdateScore()
        {
            score += Time.deltaTime * 10f;
            scoreText.text = "Score: " + Mathf.FloorToInt(score).ToString();
        }

        // Menghitung jeda waktu dan memunculkan gelombang rintangan baru
        void HandleSpawning()
        {
            spawnTimer += Time.deltaTime;

            if (spawnTimer >= spawnInterval)
            {
                SpawnObstacleWave();
                spawnTimer = 0f;
            }
        }

        // Memunculkan 1, 2, atau 3 rintangan sekaligus secara acak di 3 jalur
        void SpawnObstacleWave()
        {
            int obstacleCount = Random.Range(1, 4); // Hasil acak: 1, 2, atau 3 rintangan

            if (obstacleCount == 1)
            {
                int lane = Random.Range(0, 3);
                SpawnAtLane(lane);
            }
            else if (obstacleCount == 2)
            {
                int emptyLane = Random.Range(0, 3);
                for (int i = 0; i < 3; i++)
                {
                    if (i != emptyLane)
                    {
                        SpawnAtLane(i);
                    }
                }
            }
            else
            {
                // Semua 3 jalur terhalang: pemain wajib melompat
                for (int i = 0; i < 3; i++)
                {
                    SpawnAtLane(i);
                }
            }
        }

        // Memunculkan 1 prefab rintangan pada nomor jalur tertentu
        void SpawnAtLane(int laneIndex)
        {
            Vector3 spawnPosition = new Vector3(lanePositions[laneIndex], 0.5f, spawnZ);
            Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
        }

        // Memperbarui teks skor terbaik di Main Menu
        void UpdateBestScoreUI()
        {
            if (menuBestScoreText != null)
            {
                menuBestScoreText.text = "Best Score: " + highScore.ToString();
            }
        }

        // Menghentikan permainan, menyimpan skor terbaik jika pecah rekor, dan menampilkan layar Game Over
        public void TriggerGameOver()
        {
            isGameOver = true;
            Time.timeScale = 0f;

            int finalScore = Mathf.FloorToInt(score);
            if (finalScore > highScore)
            {
                highScore = finalScore;
                PlayerPrefs.SetInt("HighScore", highScore);
                PlayerPrefs.Save();
            }

            if (gameOverScoreText != null)
            {
                gameOverScoreText.text = "Score: " + finalScore + "   |   Best: " + highScore;
            }

            gameOverPanel.SetActive(true);
        }

        // Memuat ulang scene aktif saat tombol Restart ditekan
        public void RestartGame()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        // Kembali ke Homepage kelompok (MainHub) saat tombol Quit ditekan
        public void QuitGame()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainHub");
        }
    }
}
