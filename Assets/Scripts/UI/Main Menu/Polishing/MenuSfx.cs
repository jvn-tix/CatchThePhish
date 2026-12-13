using UnityEngine;

/// <summary>
/// One shared place that plays the menu's sound effects, so they all go through the same
/// AudioSource. Put this on an object in the scene and set that AudioSource's Output to your
/// SFX mixer group, so the SFX slider controls every menu sound.
///
/// Other scripts just call MenuSfx.Play(clip, volume).
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class MenuSfx : MonoBehaviour
{
    private static MenuSfx instance;

    [Tooltip("Keep playing across scene loads, so the click sound isn't cut off when Play loads the game scene.")]
    [SerializeField] private bool persistAcrossScenes = true;

    private AudioSource source;

    private bool ready;

    private void Awake()
    {
        Setup();
    }

    private void Setup()
    {
        if (ready) return;

        // One instance only. If we come back to the menu, the persistent one is kept.
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        ready = true;
        instance = this;
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;   // 2D sound

        if (persistAcrossScenes)
        {
            // DontDestroyOnLoad only works on root objects.
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    /// <summary>Plays a clip once, overlapping other sounds. Safe to call with a null clip.</summary>
    public static void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;

        // Another script's OnEnable can run before our Awake on the first frame, so look for ourselves.
        if (instance == null)
        {
            var found = FindFirstObjectByType<MenuSfx>();
            if (found != null) found.Setup();
        }

        if (instance == null)
        {
            Debug.LogWarning("MenuSfx: add a MenuSfx component to the scene so menu sounds can play.");
            return;
        }

        instance.source.PlayOneShot(clip, volume);
    }
}
