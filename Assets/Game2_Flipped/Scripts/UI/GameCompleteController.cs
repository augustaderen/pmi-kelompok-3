using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Flip.Managers;

namespace Flip.UI
{
    public class GameCompleteController : MonoBehaviour
    {
        [SerializeField] private Image victoryCharacterImage;
        [SerializeField] private Sprite[] characterSprites;
        [SerializeField] private RectTransform[] confettiPieces;

        private Vector2 _charBasePos;

        private void Start()
        {
            Time.timeScale = 1f;
            if (victoryCharacterImage != null)
            {
                _charBasePos = victoryCharacterImage.rectTransform.anchoredPosition;
                if (characterSprites != null && characterSprites.Length > 0)
                {
                    int idx = Mathf.Clamp(PlayerPrefs.GetInt(CharacterSelectionUI.SelectedCharacterKey, 0), 0, characterSprites.Length - 1);
                    if (characterSprites[idx] != null)
                    {
                        victoryCharacterImage.sprite = characterSprites[idx];
                        victoryCharacterImage.preserveAspect = true;
                    }
                }
            }
        }

        private void Update()
        {
            if (victoryCharacterImage != null)
            {
                float jump = Mathf.Abs(Mathf.Sin(Time.unscaledTime * 4f)) * 18f;
                victoryCharacterImage.rectTransform.anchoredPosition = _charBasePos + new Vector2(0f, jump);
            }

            if (confettiPieces != null)
            {
                for (int i = 0; i < confettiPieces.Length; i++)
                {
                    if (confettiPieces[i] == null) continue;
                    Vector2 pos = confettiPieces[i].anchoredPosition;
                    pos.y -= (80f + (i % 4) * 25f) * Time.unscaledDeltaTime;
                    if (pos.y < -560f) pos.y = 560f;
                    confettiPieces[i].anchoredPosition = pos;
                }
            }
        }

        public void PlayAgain()
        {
            AudioManager.Instance?.PlayClick();
            Time.timeScale = 1f;
            if (GameManager.Instance != null)
                GameManager.Instance.ResetGameProgress();
            SceneManager.LoadScene("Level1");
        }

        public void BackToMainMenu()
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
