using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class DelayedSoundPlayer : MonoBehaviour
{
    [Header("Настройки")]
    public float delay = 10f;
    public AudioClip soundClip;

    private AudioSource audioSource;
    private Coroutine pendingPlay;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlaySoundDelayed()
    {
        if (pendingPlay != null)
            StopCoroutine(pendingPlay);

        pendingPlay = StartCoroutine(PlayAfterDelay());
    }

    private IEnumerator PlayAfterDelay()
    {
        yield return new WaitForSeconds(delay);

        if (soundClip != null)
            audioSource.PlayOneShot(soundClip);
        else
            audioSource.Play();

        pendingPlay = null;
    }

    /// <summary>
    /// Включает фоновую музыку в цикле (без задержки).
    /// </summary>
    public void PlayMusicLoop()
    {
        if (soundClip == null)
        {
            Debug.LogWarning("soundClip не назначен!");
            return;
        }

        // Настраиваем AudioSource на цикл
        audioSource.clip = soundClip;
        audioSource.loop = true;
        audioSource.Play();
    }

    /// <summary>
    /// Включает фоновую музыку в цикле с задержкой.
    /// </summary>
    public void PlayMusicLoopDelayed()
    {
        if (pendingPlay != null)
            StopCoroutine(pendingPlay);

        pendingPlay = StartCoroutine(PlayMusicAfterDelay());
    }

    private IEnumerator PlayMusicAfterDelay()
    {
        yield return new WaitForSeconds(delay);

        PlayMusicLoop();
        pendingPlay = null;
    }

    /// <summary>
    /// Останавливает музыку.
    /// </summary>
    public void StopMusic()
    {
        if (pendingPlay != null)
        {
            StopCoroutine(pendingPlay);
            pendingPlay = null;
        }

        audioSource.loop = false;
        audioSource.Stop();
    }
}