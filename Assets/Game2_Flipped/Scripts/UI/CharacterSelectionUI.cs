using UnityEngine;
using UnityEngine.UI;
using Flip.Managers;

namespace Flip.UI
{
    /// <summary>
    /// Handles Character Selection screen with 3 visual-only characters saved via PlayerPrefs.
    /// </summary>
    public class CharacterSelectionUI : MonoBehaviour
    {
        public const string SelectedCharacterKey = "FLIP_SelectedCharacter";

        [Header("Panels")]
        [SerializeField] private GameObject characterPanel;
        [SerializeField] private GameObject mainButtonsPanel;

        [Header("UI Elements")]
        [SerializeField] private Image previewImage;
        [SerializeField] private Text characterNameText;
        [SerializeField] private Text selectStatusText;

        [Header("Buttons")]
        [SerializeField] private Button prevButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private Button selectButton;
        [SerializeField] private Button backButton;

        [Header("Character Data")]
        [SerializeField] private Sprite[] characterSprites;
        [SerializeField] private string[] characterNames = { "VOLT-BOT", "RUSTY", "SPARKY" };

        private int _currentIndex;
        private Vector2 _previewBasePos;
        private bool _listenersBound;

        private void Awake()
        {
            if (previewImage != null)
                _previewBasePos = previewImage.rectTransform.anchoredPosition;

            BindButtonListeners();

            int saved = PlayerPrefs.GetInt(SelectedCharacterKey, 0);
            Debug.Log($"[FLIP-CHAR] CharacterSelectionUI initialized. Saved index={saved}");
        }

        private void BindButtonListeners()
        {
            if (_listenersBound) return;
            _listenersBound = true;

            if (prevButton != null) prevButton.onClick.AddListener(PreviousCharacter);
            if (nextButton != null) nextButton.onClick.AddListener(NextCharacter);
            if (selectButton != null) selectButton.onClick.AddListener(SelectCharacter);
            if (backButton != null) backButton.onClick.AddListener(CloseCharacterPanel);
        }

        private void Start()
        {
            _currentIndex = PlayerPrefs.GetInt(SelectedCharacterKey, 0);
            ClampIndex();
            RefreshView();
        }

        private void Update()
        {
            if (characterPanel != null && characterPanel.activeSelf && previewImage != null)
            {
                float offsetY = Mathf.Sin(Time.unscaledTime * 3.5f) * 8f;
                previewImage.rectTransform.anchoredPosition = _previewBasePos + new Vector2(0f, offsetY);
            }
        }

        public void OpenCharacterPanel()
        {
            AudioManager.Instance?.PlayClick();
            _currentIndex = PlayerPrefs.GetInt(SelectedCharacterKey, 0);
            ClampIndex();
            RefreshView();
            if (characterPanel != null) characterPanel.SetActive(true);
            if (mainButtonsPanel != null) mainButtonsPanel.SetActive(false);
        }

        public void CloseCharacterPanel()
        {
            AudioManager.Instance?.PlayClick();
            if (characterPanel != null) characterPanel.SetActive(false);
            if (mainButtonsPanel != null) mainButtonsPanel.SetActive(true);
            var mm = GetComponent<MainMenuController>();
            if (mm != null) mm.RefreshMascot();
        }

        public void NextCharacter()
        {
            AudioManager.Instance?.PlayClick();
            if (characterSprites == null || characterSprites.Length == 0) return;
            _currentIndex = (_currentIndex + 1) % characterSprites.Length;
            Debug.Log($"[FLIP-CHAR] NEXT clicked, previewIndex={_currentIndex}");
            RefreshView();
        }

        public void PreviousCharacter()
        {
            AudioManager.Instance?.PlayClick();
            if (characterSprites == null || characterSprites.Length == 0) return;
            _currentIndex = (_currentIndex - 1 + characterSprites.Length) % characterSprites.Length;
            Debug.Log($"[FLIP-CHAR] PREV clicked, previewIndex={_currentIndex}");
            RefreshView();
        }

        public void SelectCharacter()
        {
            AudioManager.Instance?.PlayClick();
            Debug.Log($"[FLIP-CHAR] SELECT clicked, selectedIndex={_currentIndex}");

            PlayerPrefs.SetInt(SelectedCharacterKey, _currentIndex);
            PlayerPrefs.Save();

            int readback = PlayerPrefs.GetInt(SelectedCharacterKey, -1);
            string charName = (characterNames != null && _currentIndex < characterNames.Length) ? characterNames[_currentIndex] : "Unknown";
            Debug.Log($"[FLIP-CHAR] Saved character index={_currentIndex} name={charName} | PlayerPrefs readback={readback}");
            RefreshView();
        }

        private void ClampIndex()
        {
            if (characterSprites == null || characterSprites.Length == 0)
            {
                _currentIndex = 0;
                return;
            }
            _currentIndex = Mathf.Clamp(_currentIndex, 0, characterSprites.Length - 1);
        }

        private void RefreshView()
        {
            if (characterSprites != null && _currentIndex < characterSprites.Length && previewImage != null)
            {
                previewImage.sprite = characterSprites[_currentIndex];
                previewImage.preserveAspect = true;
            }
            if (characterNames != null && _currentIndex < characterNames.Length && characterNameText != null)
            {
                characterNameText.text = characterNames[_currentIndex];
            }
            if (selectStatusText != null)
            {
                int saved = PlayerPrefs.GetInt(SelectedCharacterKey, 0);
                selectStatusText.text = _currentIndex == saved ? "SELECTED" : "SELECT";
            }
        }
    }
}
