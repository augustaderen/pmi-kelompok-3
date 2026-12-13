using UnityEngine;
using UnityEngine.UI;
using Flip.Managers;

namespace Flip.UI
{
    /// <summary>
    /// Controls the Audio Settings panel (BGM/SFX sliders, mute toggles, and percentage labels).
    /// </summary>
    public class AudioSettingsUI : MonoBehaviour
    {
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject mainButtonsPanel;
        [SerializeField] private Slider bgmSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Text bgmPercentText;
        [SerializeField] private Text sfxPercentText;
        [SerializeField] private Text bgmMuteLabel;
        [SerializeField] private Text sfxMuteLabel;

        public bool IsOpen => settingsPanel != null && settingsPanel.activeSelf;

        private void Start()
        {
            SyncUI();

            if (bgmSlider != null)
                bgmSlider.onValueChanged.AddListener(OnBGMChanged);
            if (sfxSlider != null)
                sfxSlider.onValueChanged.AddListener(OnSFXChanged);
        }

        public void OpenSettings()
        {
            AudioManager.Instance?.PlayClick();
            SyncUI();
            if (settingsPanel != null) settingsPanel.SetActive(true);
            if (mainButtonsPanel != null) mainButtonsPanel.SetActive(false);
        }

        public void CloseSettings()
        {
            AudioManager.Instance?.PlayClick();
            if (settingsPanel != null) settingsPanel.SetActive(false);
            if (mainButtonsPanel != null) mainButtonsPanel.SetActive(true);
        }

        public void ToggleMuteBGM()
        {
            if (AudioManager.Instance == null) return;
            AudioManager.Instance.PlayClick();
            AudioManager.Instance.MuteBGM(!AudioManager.Instance.IsBGMMuted);
            SyncUI();
        }

        public void ToggleMuteSFX()
        {
            if (AudioManager.Instance == null) return;
            AudioManager.Instance.MuteSFX(!AudioManager.Instance.IsSFXMuted);
            AudioManager.Instance.PlayClick();
            SyncUI();
        }

        private void OnBGMChanged(float val)
        {
            AudioManager.Instance?.SetBGMVolume(val);
            if (bgmPercentText != null)
                bgmPercentText.text = $"{Mathf.RoundToInt(val * 100f)}%";
        }

        private void OnSFXChanged(float val)
        {
            AudioManager.Instance?.SetSFXVolume(val);
            if (sfxPercentText != null)
                sfxPercentText.text = $"{Mathf.RoundToInt(val * 100f)}%";
        }

        private void SyncUI()
        {
            if (AudioManager.Instance == null) return;

            if (bgmSlider != null)
                bgmSlider.SetValueWithoutNotify(AudioManager.Instance.BGMVolume);
            if (sfxSlider != null)
                sfxSlider.SetValueWithoutNotify(AudioManager.Instance.SFXVolume);

            if (bgmPercentText != null)
                bgmPercentText.text = $"{Mathf.RoundToInt(AudioManager.Instance.BGMVolume * 100f)}%";
            if (sfxPercentText != null)
                sfxPercentText.text = $"{Mathf.RoundToInt(AudioManager.Instance.SFXVolume * 100f)}%";

            if (bgmMuteLabel != null)
                bgmMuteLabel.text = AudioManager.Instance.IsBGMMuted ? "UNMUTE" : "MUTE";
            if (sfxMuteLabel != null)
                sfxMuteLabel.text = AudioManager.Instance.IsSFXMuted ? "UNMUTE" : "MUTE";
        }
    }
}
