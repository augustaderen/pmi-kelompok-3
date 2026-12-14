using UnityEngine;
using Flip.Managers;
using Flip.UI;

namespace Flip.Gameplay
{
    /// <summary>
    /// Level exit door that stays locked until all coins in the current level are collected.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ExitDoor : MonoBehaviour
    {
        [SerializeField] private Sprite lockedSprite;
        [SerializeField] private Sprite unlockedSprite;

        private SpriteRenderer _spriteRenderer;
        private bool _triggered;
        private float _lastLockedHintTime = -10f;

        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnAllCoinsCollected += OnAllCoinsCollected;
            }
            UpdateDoorVisual();
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnAllCoinsCollected -= OnAllCoinsCollected;
            }
        }

        private void OnAllCoinsCollected()
        {
            UpdateDoorVisual();
            HUDController.Instance?.ShowFeedback("All coins collected! Exit unlocked!");
        }

        private void UpdateDoorVisual()
        {
            if (_spriteRenderer == null)
                return;

            bool unlocked = GameManager.Instance == null || GameManager.Instance.AllLevelCoinsCollected;
            if (unlocked && unlockedSprite != null)
                _spriteRenderer.sprite = unlockedSprite;
            else if (!unlocked && lockedSprite != null)
                _spriteRenderer.sprite = lockedSprite;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_triggered || !other.CompareTag("Player"))
                return;

            if (GameManager.Instance != null && !GameManager.Instance.AllLevelCoinsCollected)
            {
                if (Time.time - _lastLockedHintTime > 1.0f)
                {
                    _lastLockedHintTime = Time.time;
                    AudioManager.Instance?.PlayClick();
                    HUDController.Instance?.ShowFeedback("Collect all coins to unlock the exit!");
                }
                return;
            }

            _triggered = true;
            AudioManager.Instance?.PlayWin();

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.LoadNextLevel();
            }
        }
    }
}
