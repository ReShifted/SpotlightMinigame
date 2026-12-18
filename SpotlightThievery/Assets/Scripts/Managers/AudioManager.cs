using UnityEngine;

public class AudioManager : MonoBehaviour
{


    [Header("Audio Sources")]
    public AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Audio Clips")]
    public AudioClip background;
    public AudioClip HammerHit;
    public AudioClip CountDown;
    public AudioClip FinalCount;
    public AudioClip PickUpHammer;
    public AudioClip ClaimSpotlight;
    public AudioClip Walking;

    private void Start()
    {
        // Play background music on start
        musicSource.clip = background;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        // Play a sound effect using the SFX audio source
        sfxSource.PlayOneShot(clip);
    }
}