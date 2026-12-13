using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Iris wipe: a black screen with a see-through circle. Close() shrinks the circle from
/// screen-sized down to nothing (pitch black). Open() grows it back.
///
/// Add to an empty object and assign a Material that uses the "UI/IrisWipe" shader.
/// It builds its own overlay canvas at runtime, so there is nothing else to set up.
/// </summary>
public class IrisTransition : MonoBehaviour
{
    [Tooltip("A material using the UI/IrisWipe shader. A private copy is made at runtime.")]
    [SerializeField] private Material irisMaterial;

    [Header("Timing")]
    [SerializeField] private float closeDuration = 0.8f;
    [SerializeField] private float openDuration = 0.8f;

    [Tooltip("Speeds up in the middle, eases at both ends.")]
    [SerializeField] private AnimationCurve ease = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Look")]
    [Tooltip("Where the circle is centered, 0..1 across the screen. (0.5, 0.5) = middle.")]
    [SerializeField] private Vector2 center = new Vector2(0.5f, 0.5f);

    [Tooltip("0 = smooth circle. Set to your art's reference height (e.g. 270) for a chunky pixel-art edge.")]
    [SerializeField] private int pixelsHigh = 0;

    [Tooltip("Soft edge width, in screen heights. 0 = hard edge.")]
    [Range(0f, 0.2f)]
    [SerializeField] private float softness = 0f;

    [Header("When")]
    [Tooltip("Start with a black screen and open the circle when the scene loads. Put one in the game scene too.")]
    [SerializeField] private bool openOnStart = false;

    [Tooltip("Draw order of the overlay. Higher draws on top of other canvases.")]
    [SerializeField] private int sortingOrder = 1000;

    private static readonly int RadiusId = Shader.PropertyToID("_Radius");
    private static readonly int CenterId = Shader.PropertyToID("_Center");
    private static readonly int SoftnessId = Shader.PropertyToID("_Softness");
    private static readonly int PixelsHighId = Shader.PropertyToID("_PixelsHigh");

    private Image image;
    private Material material;
    private Coroutine routine;

    /// <summary>True while a close or open is running.</summary>
    public bool IsBusy { get; private set; }

    /// <summary>True once the screen is fully black (after Close, before Open).</summary>
    public bool IsClosed { get; private set; }

    private void Awake()
    {
        if (irisMaterial == null)
        {
            Debug.LogWarning("IrisTransition: assign a material that uses the UI/IrisWipe shader.", this);
            enabled = false;
            return;
        }

        // Own overlay canvas, drawn above everything. It also blocks clicks while it is showing.
        var canvasObject = new GameObject("Iris Canvas");
        canvasObject.transform.SetParent(transform, false);

        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;
        canvasObject.AddComponent<GraphicRaycaster>();

        var imageObject = new GameObject("Iris");
        imageObject.transform.SetParent(canvasObject.transform, false);

        var rect = imageObject.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        material = new Material(irisMaterial);
        image = imageObject.AddComponent<Image>();
        image.material = material;
        image.color = Color.white;      // the shader's own Color (black) is applied on top
        image.raycastTarget = true;

        if (openOnStart)
        {
            Apply(0f);                  // fully black, from the very first frame
            image.enabled = true;
            IsClosed = true;
        }
        else
        {
            Apply(1f);
            image.enabled = false;
        }
    }

    private void Start()
    {
        if (openOnStart) Open();
    }

    /// <summary>Shrinks the circle to nothing. onDone is called once the screen is pitch black.</summary>
    public void Close(Action onDone = null)
    {
        Run(1f, 0f, closeDuration, onDone);
    }

    /// <summary>Grows the circle back from nothing to the full screen.</summary>
    public void Open(Action onDone = null)
    {
        Run(0f, 1f, openDuration, onDone);
    }

    private void Run(float from, float to, float duration, Action onDone)
    {
        if (!enabled) { onDone?.Invoke(); return; }

        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(Animate(from, to, duration, onDone));
    }

    private IEnumerator Animate(float from, float to, float duration, Action onDone)
    {
        IsBusy = true;
        IsClosed = false;
        image.enabled = true;
        Apply(from);

        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float n = ease.Evaluate(Mathf.Clamp01(t / duration));
            Apply(Mathf.Lerp(from, to, n));
            yield return null;
        }

        Apply(to);

        if (to >= 1f) image.enabled = false;   // fully open: nothing to draw, stop blocking clicks
        else IsClosed = true;

        IsBusy = false;
        routine = null;
        onDone?.Invoke();
    }

    // amount: 1 = circle covers the whole screen, 0 = pitch black.
    private void Apply(float amount)
    {
        float radius;
        if (amount <= 0f)
        {
            radius = -1f;   // negative = no hole at all, truly pitch black
        }
        else
        {
            // Big enough to reach the farthest screen corner from the circle's center.
            float aspect = (float)Screen.width / Mathf.Max(1, Screen.height);
            float dx = Mathf.Max(center.x, 1f - center.x) * aspect;
            float dy = Mathf.Max(center.y, 1f - center.y);
            float maxRadius = Mathf.Sqrt(dx * dx + dy * dy) + softness + 0.01f;

            radius = maxRadius * amount;
        }

        material.SetFloat(RadiusId, radius);
        material.SetVector(CenterId, new Vector4(center.x, center.y, 0f, 0f));
        material.SetFloat(SoftnessId, softness);
        material.SetFloat(PixelsHighId, pixelsHigh);
    }

    private void OnDestroy()
    {
        if (material != null) Destroy(material);
    }
}
