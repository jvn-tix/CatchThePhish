using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Arrow that stretches in from zero width (with a bounce) when its button is hovered,
/// flashes, and holds the same translucent white highlight as the button text.
/// The arrow's rect width is animated directly, so the parent layout group (with Control Child Size
/// OFF) moves the text: flush left while hidden, sliding right as the arrow grows.
/// Put this on the Pointer object and assign it to the button's ButtonHoverSquash.
/// </summary>
public class PointerArrow : MonoBehaviour
{
    private static readonly int FlashAmountId = Shader.PropertyToID("_FlashAmount");

    [Header("Size")]
    [Tooltip("Full width of the arrow in pixels. 0 = detect automatically at start.")]
    [SerializeField] private float fullWidth = 0f;

    [Header("Stretch in")]
    [Tooltip("Seconds for the arrow to stretch from no width to full width.")]
    [SerializeField] private float growDuration = 0.25f;

    [Tooltip("Bounce strength. 0 = no overshoot, 1.7 = a small bounce, 3 = big bounce.")]
    [SerializeField] private float overshoot = 1.7f;

    [Header("Hide")]
    [Tooltip("Seconds for the arrow to shrink away when the pointer leaves.")]
    [SerializeField] private float hideDuration = 0.08f;

    [Header("Spin animation (spritesheet)")]
    [Tooltip("Animator on this object with your looping spin clip. Auto-filled if left empty. It is switched on while the arrow is visible and off when hidden.")]
    [SerializeField] private Animator animator;

    [Header("Flash + Highlight (same as the button text)")]
    [Tooltip("Material using the UI/Flash shader. A private copy is made for this arrow.")]
    [SerializeField] private Material flashMaterial;
    [SerializeField] private float flashDuration = 0.1f;

    [Range(0f, 1f)]
    [SerializeField] private float highlightAmount = 0.35f;

    private RectTransform rect;
    private Graphic graphic;
    private Material runtimeMaterial;
    private float currentWidth;   // 0 = hidden, 1 = full width
    private float currentFlash;
    private Coroutine routine;

    private void Awake()
    {
        rect = (RectTransform)transform;
        graphic = GetComponent<Graphic>();

        if (animator == null) animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.updateMode = AnimatorUpdateMode.UnscaledTime;
            animator.enabled = false;   // only runs while the arrow is visible
        }

        if (fullWidth <= 0f)
        {
            fullWidth = rect.rect.width;
            if (fullWidth <= 0f && graphic is Image img && img.sprite != null)
                fullWidth = img.sprite.rect.width;
        }

        if (graphic != null)
        {
            // The arrow must not block the pointer, or hovering it would "leave" the button.
            graphic.raycastTarget = false;

            if (flashMaterial != null)
            {
                runtimeMaterial = new Material(flashMaterial);
                graphic.material = runtimeMaterial;
            }
        }

        SetWidth(0f);
        SetFlash(0f);
    }

    public void Show()
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(ShowRoutine());
    }

    public void Hide()
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(HideRoutine());
    }

    public void HideImmediate()
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
        SetWidth(0f);
        SetFlash(0f);
        StopSpin();
    }

    private void StartSpin()
    {
        if (animator == null) return;
        animator.enabled = true;
        animator.Rebind();          // restart from the first frame of the default state
        animator.Update(0f);
    }

    private void StopSpin()
    {
        if (animator != null) animator.enabled = false;
    }

    private IEnumerator ShowRoutine()
    {
        StartSpin();
        float startWidth = currentWidth;
        float t = 0f;
        float length = Mathf.Max(growDuration, flashDuration);

        while (t < length)
        {
            t += Time.unscaledDeltaTime;

            float n = Mathf.Clamp01(t / growDuration);
            SetWidth(Mathf.LerpUnclamped(startWidth, 1f, EaseOutBack(n, overshoot)));

            // Flash fades from full white down to the highlight level
            float f = 1f - Mathf.Clamp01(t / flashDuration);
            SetFlash(Mathf.Lerp(highlightAmount, 1f, f));

            yield return null;
        }

        SetWidth(1f);
        SetFlash(highlightAmount);   // hold while hovered
        routine = null;
    }

    private IEnumerator HideRoutine()
    {
        float startWidth = currentWidth;
        float startFlash = currentFlash;
        float t = 0f;

        while (t < hideDuration)
        {
            t += Time.unscaledDeltaTime;
            float n = Mathf.Clamp01(t / hideDuration);
            SetWidth(Mathf.Lerp(startWidth, 0f, n));
            SetFlash(Mathf.Lerp(startFlash, 0f, n));
            yield return null;
        }

        SetWidth(0f);
        SetFlash(0f);
        StopSpin();
        routine = null;
    }

    // Overshoots past 1 and settles back, which gives the bounce.
    private static float EaseOutBack(float t, float s)
    {
        t -= 1f;
        return t * t * ((s + 1f) * t + s) + 1f;
    }

    // With Control Child Size off, the layout group uses the rect's own width to place
    // its siblings, so changing it moves the text together with the arrow.
    private void SetWidth(float w)
    {
        currentWidth = Mathf.Max(0f, w);
        if (rect == null) return;

        rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, fullWidth * currentWidth);
    }

    private void SetFlash(float amount)
    {
        currentFlash = Mathf.Clamp01(amount);
        if (runtimeMaterial != null) runtimeMaterial.SetFloat(FlashAmountId, currentFlash);
    }

    private void OnDisable()
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
        SetWidth(0f);
        SetFlash(0f);
        StopSpin();
    }

    private void OnDestroy()
    {
        if (runtimeMaterial != null) Destroy(runtimeMaterial);
    }
}