using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Flip.Managers;

namespace Flip.UI
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private GameObject mainButtonsPanel;
        [SerializeField] private GameObject exitConfirmPanel;
        [SerializeField] private Image mascotPreview;
        [SerializeField] private Sprite[] characterSprites;

        private Vector2 _mascotBasePos;

        private void Start()
        {
            Time.timeScale = 1f;
            if (mascotPreview != null)
            {
                _mascotBasePos = mascotPreview.rectTransform.anchoredPosition;
                RefreshMascot();
            }
        }

        public void RefreshMascot()
        {
            if (mascotPreview == null || characterSprites == null || characterSprites.Length == 0)
                return;

            int idx = Mathf.Clamp(PlayerPrefs.GetInt(CharacterSelectionUI.SelectedCharacterKey, 0), 0, characterSprites.Length - 1);
            if (characterSprites[idx] != null)
            {
                mascotPreview.sprite = characterSprites[idx];
                mascotPreview.preserveAspect = true;
            }
        }

        private void Update()
        {
            if (mascotPreview != null)
            {
                float y = Mathf.Sin(Time.unscaledTime * 3f) * 8f;
                mascotPreview.rectTransform.anchoredPosition = _mascotBasePos + new Vector2(0f, y);
            }
        }

        public void PlayGame()
        {
            AudioManager.Instance?.PlayClick();
            Time.timeScale = 1f;
            if (GameManager.Instance != null)
                GameManager.Instance.ResetGameProgress();
            SceneManager.LoadScene("Level1");
        }

        public void BackToMainHub()
        {
            AudioManager.Instance?.PlayClick();
            GameManager.ReturnToMainHub();
        }

        public void ShowExitConfirm()
        {
            AudioManager.Instance?.PlayClick();
            if (exitConfirmPanel != null) exitConfirmPanel.SetActive(true);
            if (mainButtonsPanel != null) mainButtonsPanel.SetActive(false);
        }

        public void CancelExit()
        {
            AudioManager.Instance?.PlayClick();
            if (exitConfirmPanel != null) exitConfirmPanel.SetActive(false);
            if (mainButtonsPanel != null) mainButtonsPanel.SetActive(true);
        }

        public void QuitGame()
        {
            AudioManager.Instance?.PlayClick();
            Time.timeScale = 1f;
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}
