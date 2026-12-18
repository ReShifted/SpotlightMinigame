using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private LoadNextLevel level;
    private int currentLevel = -1;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip backgroundStage1;
    public AudioClip backgroundStage2;
    public AudioClip backgroundStage3;
    public AudioClip backgroundStage4;
    public AudioClip HammerHit;
    public AudioClip CountDown;
    public AudioClip FinalCount;
    public AudioClip PickUpHammer;
    public AudioClip ClaimSpotlight;
    public AudioClip Walking;

    private void Start()
    {
        level = FindAnyObjectByType<LoadNextLevel>();

        UpdateMusic();
    }

    private void Update()
    {
        UpdateMusic();
    }

    private void UpdateMusic()
    {
        if (level == null)
        {
            level = FindAnyObjectByType<LoadNextLevel>();
        }

        if (level == null || musicSource == null || currentLevel == level.loadLevel)
        {
            return;
        }

        currentLevel = level.loadLevel;

        AudioClip clip = GetMusicForLevel(currentLevel);

        musicSource.Stop();
        musicSource.clip = clip;

        if (clip != null)
        {
            musicSource.Play();
        }
    }

    private AudioClip GetMusicForLevel(int levelIndex)
    {
        return levelIndex switch
        {
            0 => backgroundStage1,
            1 => backgroundStage2,
            2 => backgroundStage3,
            3 => backgroundStage4,
            _ => null
        };
    }

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}       