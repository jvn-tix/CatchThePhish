using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Makes a UI Slider control a volume. Add to the Music Slider / SFX Slider object.
/// Volume is saved in PlayerPrefs, and loaded again when the menu opens.
///
/// Recommended: an AudioMixer with exposed parameters (e.g. "MusicVolume", "SFXVolume").
/// Without a mixer it falls back to the AudioSources you list, which works for Music if
/// the music player lives in this scene.
/// </summary>
[RequireComponent(typeof(Slider))]
public class VolumeSlider : MonoBehaviour, IPointerUpHandler
{
    [Header("Where the volume goes")]
    [Tooltip("The mixer that has the exposed volume parameter. Leave empty to use Fallback Sources instead.")]
    [SerializeField] private AudioMixer mixer;

    [Tooltip("Exact name of the exposed parameter in the mixer (right-click the Volume field in the mixer > Expose).")]
    [SerializeField] private string exposedParameter = "MusicVolume";

    [Tooltip("Used only when no mixer is assigned. Their volume is set directly.")]
    [SerializeField] private AudioSource[] fallbackSources;

    [Header("Saving")]
    [Tooltip("Unique key per slider, e.g. MusicVolume / SFXVolume. Must match the key used by VolumeLoader.")]
    [SerializeField] private string saveKey = "MusicVolume";

    [Range(0f, 1f)]
    [SerializeField] private float defaultValue = 0.8f;

    [Header("Preview (optional, nice for SFX)")]
    [Tooltip("Plays this source when you let go of the slider, so you can hear the level.")]
    [SerializeField] private AudioSource previewSource;

    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
    }

    private void OnEnable()
    {
        float saved = PlayerPrefs.GetFloat(saveKey, defaultValue);

        // Set the handle without triggering a save, then apply the volume once.
        slider.SetValueWithoutNotify(saved);
        Apply(saved);

        slider.onValueChanged.AddListener(OnValueChanged);
    }

    private void OnDisable()
    {
        slider.onValueChanged.RemoveListener(OnValueChanged);
        PlayerPrefs.Save();
    }

    private void OnValueChanged(float value)
    {
        Apply(value);
        PlayerPrefs.SetFloat(saveKey, value);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (previewSource != null) previewSource.Play();
    }

    private void Apply(float value)
    {
        if (mixer != null)
        {
            mixer.SetFloat(exposedParameter, ToDecibels(value));
        }
        else if (fallbackSources != null)
        {
            foreach (var s in fallbackSources)
                if (s != null) s.volume = value;
        }
    }

    /// <summary>Slider 0..1 to mixer decibels. Mixers need dB, and 0 must be fully silent (-80 dB).</summary>
    public static float ToDecibels(float value)
    {
        return value <= 0.0001f ? -80f : Mathf.Log10(value) * 20f;
    }
}
