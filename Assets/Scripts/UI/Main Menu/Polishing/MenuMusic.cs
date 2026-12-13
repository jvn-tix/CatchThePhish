using System.Collections;
using UnityEngine;

/// <summary>
/// Looping background music for the main menu, with a fade-in.
/// Put this on an object with an AudioSource whose Output is your Music mixer group,
/// so the Music slider controls it.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class MenuMusic : MonoBehaviour
{
    [Tooltip("The menu track. (Or leave empty and set the clip on the AudioSource.)")]
    [SerializeField] private AudioClip music;

    [Range(0f, 1f)]
    [Tooltip("Level of this track before the mixer. Leave at 1 and use the Music slider.")]
    [SerializeField] private float volume = 1f;

    [Tooltip("Seconds the music takes to fade in when the menu opens. 0 = start at full volume.")]
    [SerializeField] private float fadeInDuration = 2f;

    [Tooltip("Seconds to wait before the music starts.")]
    [SerializeField] private float startDelay = 0f;

    private AudioSource source;
    private Coroutine routine;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;   // 2D sound
        if (music != null) source.clip = music;
    }

    private void Start()
    {
        if (source.clip == null)
        {
            Debug.LogWarning("MenuMusic: no music clip assigned.", this);
            return;
        }

        routine = StartCoroutine(FadeIn());
    }

    private IEnumerator FadeIn()
    {
        source.volume = fadeInDuration > 0f ? 0f : volume;

        if (startDelay > 0f) yield return new WaitForSecondsRealtime(startDelay);

        source.Play();

        float t = 0f;
        while (t < fadeInDuration)
        {
            t += Time.unscaledDeltaTime;
            source.volume = Mathf.Lerp(0f, volume, Mathf.Clamp01(t / fadeInDuration));
            yield return null;
        }

        source.volume = volume;
        routine = null;
    }

    /// <summary>Fades the music out and stops it. Call from other scripts, e.g. before loading the game.</summary>
    public void FadeOut(float duration = 1f)
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(FadeOutRoutine(duration));
    }

    private IEnumerator FadeOutRoutine(float duration)
    {
        float start = source.volume;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            source.volume = Mathf.Lerp(start, 0f, Mathf.Clamp01(t / duration));
            yield return null;
        }

        source.Stop();
        routine = null;
    }
}
