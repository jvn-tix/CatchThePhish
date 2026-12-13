using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// Applies the saved Music / SFX volumes when a scene starts. Put one in your game scene
/// (and any scene that has audio but no sliders) so the settings carry over.
/// </summary>
public class VolumeLoader : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;

    [Tooltip("Mixer parameter names and the PlayerPrefs keys used by the sliders.")]
    [SerializeField] private string musicParameter = "MusicVolume";
    [SerializeField] private string musicSaveKey = "MusicVolume";
    [SerializeField] private string sfxParameter = "SFXVolume";
    [SerializeField] private string sfxSaveKey = "SFXVolume";

    [Range(0f, 1f)]
    [SerializeField] private float defaultValue = 0.8f;

    private void Start()
    {
        if (mixer == null) return;

        mixer.SetFloat(musicParameter, VolumeSlider.ToDecibels(PlayerPrefs.GetFloat(musicSaveKey, defaultValue)));
        mixer.SetFloat(sfxParameter, VolumeSlider.ToDecibels(PlayerPrefs.GetFloat(sfxSaveKey, defaultValue)));
    }
}
