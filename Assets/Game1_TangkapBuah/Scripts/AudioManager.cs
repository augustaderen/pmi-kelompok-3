using UnityEngine;

namespace TangkapBuah
{
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip bgmLoop;
    [SerializeField] private AudioClip sfxCatch;
    [SerializeField] private AudioClip sfxRotten;
    [SerializeField] private AudioClip sfxGameOver;
    [SerializeField] private AudioClip sfxClick;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        PlayBGM();
    }

    public void PlayBGM()
    {
        if (bgmSource != null && bgmLoop != null)
        {
            bgmSource.clip = bgmLoop;
            bgmSource.loop = true;
            if (!bgmSource.isPlaying)
            {
                bgmSource.Play();
            }
        }
    }

    public void StopBGM()
    {
        if (bgmSource != null && bgmSource.isPlaying)
        {
            bgmSource.Stop();
        }
    }

    public void PlayCatch() => PlaySFX(sfxCatch);
    public void PlayRotten() => PlaySFX(sfxRotten);
    public void PlayGameOver() => PlaySFX(sfxGameOver);
    public void PlayClick() => PlaySFX(sfxClick);

    private void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}


}

