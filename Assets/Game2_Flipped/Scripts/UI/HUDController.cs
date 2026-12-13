using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Flip.Managers;

namespace Flip.UI
{
    public class HUDController : MonoBehaviour
    {
        public static HUDController Instance { get; private set; }

        [SerializeField] private Text coinText;
        [SerializeField] private Text feedbackText;
        [SerializeField] private Image[] heartImages;
        [SerializeField] private Sprite fullHeartSprite;
        [SerializeField] private Sprite emptyHeartSprite;

        private Coroutine _feedbackCoroutine;

        private void Awake()
        {
            Instance = this;
            if (feedbackText != null)
                feedbackText.text = "";
        }

        private void Start()
        {
            if (GameManager.Instance != null)
            {
                UpdateLevelCoinText(GameManager.Instance.LevelCoinsCollected, GameManager.Instance.LevelCoinsTotal);
                UpdateLivesUI(GameManager.Instance.Lives);
                GameManager.Instance.OnLevelCoinsChanged += UpdateLevelCoinText;
                GameManager.Instance.OnLivesChanged += UpdateLivesUI;
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnLevelCoinsChanged -= UpdateLevelCoinText;
                GameManager.Instance.OnLivesChanged -= UpdateLivesUI;
            }
        }

        private void UpdateLevelCoinText(int collected, int total)
        {
            if (coinText != null)
                coinText.text = $"COINS: {collected}/{total}";
        }

        public void ShowFeedback(string message, float duration = 2.5f)
        {
            if (feedbackText == null)
                return;

            if (_feedbackCoroutine != null)
                StopCoroutine(_feedbackCoroutine);

            _feedbackCoroutine = StartCoroutine(ShowFeedbackRoutine(message, duration));
        }

        private IEnumerator ShowFeedbackRoutine(string message, float duration)
        {
            feedbackText.text = message;
            yield return new WaitForSecondsRealtime(duration);
            feedbackText.text = "";
            _feedbackCoroutine = null;
        }

        private void UpdateLivesUI(int lives)
        {
            if (heartImages == null) return;
            for (int i = 0; i < heartImages.Length; i++)
            {
                if (heartImages[i] == null) continue;
                heartImages[i].sprite = i < lives ? fullHeartSprite : emptyHeartSprite;
            }
        }
    }
}
