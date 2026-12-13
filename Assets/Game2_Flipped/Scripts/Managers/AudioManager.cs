using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Flip.Managers
{
    /// <summary>
    /// Centralized Singleton AudioManager with smooth BGM crossfade, separate SFX channel, and PlayerPrefs persistence.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private const string BgmVolKey = "FLIP_BGMVolume";
        private const string SfxVolKey = "FLIP_SFXVolume";
        private const string BgmMuteKey = "FLIP_BGMMute";
        private const string SfxMuteKey = "FLIP_SFXMute";

        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Fade Settings")]
        [SerializeField] private float fadeDuration = 0.35f;

        [Header("Music Clips")]
        [SerializeField] private AudioClip titleMusic;
        [SerializeField] private AudioClip level1Music;
        [SerializeField] private AudioClip level2Music;
        [SerializeField] private AudioClip level3Music;
        [SerializeField] private AudioClip endingMusic;

        [Header("SFX Clips")]
        [SerializeField] private AudioClip jumpSfx;
        [SerializeField] private AudioClip landSfx;
        [SerializeField] private AudioClip flipSfx;
        [SerializeField] private AudioClip coinSfx;
        [SerializeField] private AudioClip deathSfx;
        [SerializeField] private AudioClip batHitSfx;
        [SerializeField] private AudioClip winSfx;
        [SerializeField] private AudioClip clickSfx;

        private Coroutine _fadeCoroutine;

        public float BGMVolume { get; private set; } = 0.5f;
        public float SFXVolume { get; private set; } = 0.8f;
        public bool IsBGMMuted { get; private set; }
        public bool IsSFXMuted { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadSettings();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                SceneManager.sceneLoaded -= OnSceneLoaded;
            }
        }

        private void LoadSettings()
        {
            float defBgm = DeveloperSettings.Instance != null ? DeveloperSettings.Instance.DefaultBGMVolume : 0.5f;
            float defSfx = DeveloperSettings.Instance != null ? DeveloperSettings.Instance.DefaultSFXVolume : 0.8f;
            bool defBgmMute = DeveloperSettings.Instance != null && !DeveloperSettings.Instance.BGMEnabled;
            bool defSfxMute = DeveloperSettings.Instance != null && !DeveloperSettings.Instance.SFXEnabled;

            BGMVolume = PlayerPrefs.GetFloat(BgmVolKey, defBgm);
            SFXVolume = PlayerPrefs.GetFloat(SfxVolKey, defSfx);
            IsBGMMuted = PlayerPrefs.GetInt(BgmMuteKey, defBgmMute ? 1 : 0) == 1;
            IsSFXMuted = PlayerPrefs.GetInt(SfxMuteKey, defSfxMute ? 1 : 0) == 1;

            ApplyVolumes();
        }

        private void ApplyVolumes()
        {
            if (musicSource != null)
            {
                musicSource.volume = IsBGMMuted ? 0f : BGMVolume;
                musicSource.mute = IsBGMMuted;
            }
            if (sfxSource != null)
            {
                sfxSource.volume = IsSFXMuted ? 0f : SFXVolume;
                sfxSource.mute = IsSFXMuted;
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == "MainHub")
            {
                if (musicSource != null) musicSource.Stop();
                return;
            }

            AudioClip target = scene.name switch
            {
                "Flipped" => titleMusic,
                "MainMenu" => titleMusic,
                "Level1" => level1Music,
                "Level2" => level2Music,
                "Level3" => level3Music,
                "GameComplete" => endingMusic,
                _ => level1Music
            };

            PlayBGM(target);
        }

        public void PlayBGM(AudioClip clip)
        {
            if (musicSource == null || clip == null)
                return;

            if (musicSource.clip == clip && musicSource.isPlaying)
                return;

            if (_fadeCoroutine != null)
            {
                StopCoroutine(_fadeCoroutine);
            }
            _fadeCoroutine = StartCoroutine(FadeToTrack(clip));
        }

        private IEnumerator FadeToTrack(AudioClip nextClip)
        {
            float targetVol = IsBGMMuted ? 0f : BGMVolume;

            if (musicSource.isPlaying && musicSource.volume > 0.01f)
            {
                float startVol = musicSource.volume;
                float elapsed = 0f;
                while (elapsed < fadeDuration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    musicSource.volume = Mathf.Lerp(startVol, 0f, elapsed / fadeDuration);
                    yield return null;
                }
            }

            musicSource.Stop();
            musicSource.clip = nextClip;
            musicSource.loop = true;
            musicSource.volume = 0f;
            musicSource.Play();

            float fadeInElapsed = 0f;
            while (fadeInElapsed < fadeDuration)
            {
                fadeInElapsed += Time.unscaledDeltaTime;
                float currentTarget = IsBGMMuted ? 0f : BGMVolume;
                musicSource.volume = Mathf.Lerp(0f, currentTarget, fadeInElapsed / fadeDuration);
                yield return null;
            }

            musicSource.volume = IsBGMMuted ? 0f : BGMVolume;
            _fadeCoroutine = null;
        }

        public void PlaySFX(AudioClip clip, float volumeScale = 1f)
        {
            if (sfxSource != null && clip != null && !IsSFXMuted)
            {
                sfxSource.PlayOneShot(clip, SFXVolume * Mathf.Clamp01(volumeScale));
            }
        }

        public void SetBGMVolume(float volume)
        {
            BGMVolume = Mathf.Clamp01(volume);
            PlayerPrefs.SetFloat(BgmVolKey, BGMVolume);
            PlayerPrefs.Save();
            if (_fadeCoroutine == null) ApplyVolumes();
        }

        public void SetSFXVolume(float volume)
        {
            SFXVolume = Mathf.Clamp01(volume);
            PlayerPrefs.SetFloat(SfxVolKey, SFXVolume);
            PlayerPrefs.Save();
            ApplyVolumes();
        }

        public void MuteBGM(bool mute)
        {
            IsBGMMuted = mute;
            PlayerPrefs.SetInt(BgmMuteKey, mute ? 1 : 0);
            PlayerPrefs.Save();
            ApplyVolumes();
        }

        public void MuteSFX(bool mute)
        {
            IsSFXMuted = mute;
            PlayerPrefs.SetInt(SfxMuteKey, mute ? 1 : 0);
            PlayerPrefs.Save();
            ApplyVolumes();
        }

        public void PlayJump() => PlaySFX(jumpSfx);
        public void PlayLand() => PlaySFX(landSfx);
        public void PlayFlip(float volumeScale = 1f) => PlaySFX(flipSfx, volumeScale);
        public void PlayCoin() => PlaySFX(coinSfx);
        public void PlayDeath() => PlaySFX(deathSfx);
        public void PlayBatHit() => PlaySFX(batHitSfx);
        public void PlayWin() => PlaySFX(winSfx);
        public void PlayClick() => PlaySFX(clickSfx);
        public void PlayGameComplete() => PlaySFX(winSfx);
    }
}
