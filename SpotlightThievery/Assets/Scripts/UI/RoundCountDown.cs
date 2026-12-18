using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class RoundCountDown : MonoBehaviour
{
    [SerializeField] private float countDown = 3f;
    [SerializeField] private RawImage one;
    [SerializeField] private RawImage two;
    [SerializeField] private RawImage three;
    private AudioManager audioManager;
    private void Start()
    {
        audioManager = FindAnyObjectByType<AudioManager>();
        StartCoroutine(StartRoundPaused());
        
    }

    public IEnumerator StartRoundPaused()
    {
        if (one == null || two == null || three == null)
        {
            Debug.LogError("Assign all countdown RawImages in the Inspector.");
            yield break;
        }

        one.enabled = false;
        two.enabled = false;
        three.enabled = false;

        float timePerNumber = countDown / 3f;
        float previousTimeScale = Time.timeScale;

        Time.timeScale = 0f;

        one.enabled = true;
        audioManager.PlaySFX(audioManager.CountDown);
        yield return new WaitForSecondsRealtime(timePerNumber);

        one.enabled = false;
        two.enabled = true;
        audioManager.PlaySFX(audioManager.CountDown);
        yield return new WaitForSecondsRealtime(timePerNumber);

        two.enabled = false;
        three.enabled = true;
        audioManager.PlaySFX(audioManager.CountDown);
        yield return new WaitForSecondsRealtime(timePerNumber);

        three.enabled = false;
        Time.timeScale = previousTimeScale;
        audioManager.PlaySFX(audioManager.FinalCount);
    }
}
