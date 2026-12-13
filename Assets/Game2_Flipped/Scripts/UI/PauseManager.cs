using UnityEngine;
using UnityEngine.SceneManagement;
using Flip.Managers;

namespace Flip.UI
{
    /// <summary>
    /// Controls the in-game Pause Menu (ESC / P) with RESUME, SETTINGS, and MAIN MENU confirmation.
    /// </summary>
    public class PauseManager : MonoBehaviour
    {
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject mainMenuConfirmPanel;
        [SerializeField] private AudioSettingsUI audioSettings;

        public bool IsPaused { get; private set; }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
            {
                if (audioSettings != null && audioSettings.IsOpen)
                    return;

                if (mainMenuConfirmPanel != null && mainMenuConfirmPanel.activeSelf)
                {
                    CancelMainMenu();
                    return;
                }

                if (IsPaused) ResumeGame();
                else PauseGame();
            }
        }

        public void PauseGame()
        {
            IsPaused = true;
            Time.timeScale = 0f;
            AudioManager.Instance?.PlayClick();
            if (pausePanel != null) pausePanel.SetActive(true);
        }

        public void ResumeGame()
        {
            IsPaused = false;
            Time.timeScale = 1f;
            AudioManager.Instance?.PlayClick();
            if (pausePanel != null) pausePanel.SetActive(false);
            if (mainMenuConfirmPanel != null) mainMenuConfirmPanel.SetActive(false);
        }

        public void OpenSettings()
        {
            if (audioSettings != null)
            {
                audioSettings.OpenSettings();
            }
        }

        public void ShowMainMenuConfirm()
        {
            AudioManager.Instance?.PlayClick();
            if (mainMenuConfirmPanel != null) mainMenuConfirmPanel.SetActive(true);
            if (pausePanel != null) pausePanel.SetActive(false);
        }

        public void CancelMainMenu()
        {
            AudioManager.Instance?.PlayClick();
            if (mainMenuConfirmPanel != null) mainMenuConfirmPanel.SetActive(false);
            if (pausePanel != null) pausePanel.SetActive(true);
        }

        public void ConfirmMainMenu()
        {
            AudioManager.Instance?.PlayClick();
            Time.timeScale = 1f;
            SceneManager.LoadScene("Flipped");
        }

        public void BackToMainHub()
        {
            AudioManager.Instance?.PlayClick();
            GameManager.ReturnToMainHub();
        }
    }
}
