using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Highlights a slider (flash, then a translucent white that holds) while it is hovered or dragged,
/// and triggers the hover effect of its text button at the same time.
/// Add to the Music Slider / SFX Slider object.
/// </summary>
public class SliderHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    private static readonly int FlashAmountId = Shader.PropertyToID("_FlashAmount");

    [Header("Linked text button")]
    [Tooltip("The text button (e.g. Music Button) whose hover effect should play along with this slider.")]
    [SerializeField] private ButtonHoverSquash linkedButton;

    [Header("Highlight")]
    [Tooltip("Material using the UI/Flash shader. Each slider image gets its own copy.")]
    [SerializeField] private Material flashMaterial;
    [SerializeField] private float flashDuration = 0.1f;

    [Range(0f, 1f)]
    [SerializeField] private float highlightAmount = 0.35f;
    [SerializeField] private float fadeOutDuration = 0.08f;

    private Graphic[] graphics;
    private Material[] materials;
    private bool pointerInside;
    private bool pointerDown;
    private bool externalHover;   // true while the mouse is on the linked text button
    private bool buttonLinked;    // true while we are driving the linked button's hover
    private bool hovered;
    private float currentFlash;
    private Coroutine routine;

    private void Awake()
    {
        graphics = GetComponentsInChildren<Graphic>(true);
        materials = new Material[graphics.Length];

        if (flashMaterial == null) return;
        for (int i = 0; i < graphics.Length; i++)
        {
            materials[i] = new Material(flashMaterial);
            graphics[i].material = materials[i];
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        pointerInside = true;
        Refresh();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        pointerInside = false;
        Refresh();
    }

    // Keep the highlight while dragging, even if the mouse slips off the slider.
    public void OnPointerDown(PointerEventData eventData)
    {
        pointerDown = true;
        Refresh();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        pointerDown = false;
        Refresh();
    }

    /// <summary>Called by the linked text button when the mouse enters or leaves it.</summary>
    public void SetExternalHover(bool value)
    {
        externalHover = value;
        Refresh();
    }

    private void Refresh()
    {
        // 1. Mouse on the slider itself: also play the text button's hover.
        bool pointerActive = pointerInside || pointerDown;
        if (pointerActive != buttonLinked)
        {
            buttonLinked = pointerActive;
            if (linkedButton != null)
            {
                if (pointerActive) linkedButton.HoverEnter();
                else linkedButton.HoverExit();
            }
        }

        // 2. Highlight the slider when the mouse is on it OR on its text button.
        bool shouldHover = pointerActive || externalHover;
        if (shouldHover == hovered) return;
        hovered = shouldHover;

        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(hovered ? FlashIn() : FadeOut());
    }

    private IEnumerator FlashIn()
    {
        float t = 0f;
        while (t < flashDuration)
        {
            t += Time.unscaledDeltaTime;
            float f = 1f - Mathf.Clamp01(t / flashDuration);
            SetFlash(Mathf.Lerp(highlightAmount, 1f, f));
            yield return null;
        }

        SetFlash(highlightAmount);
        routine = null;
    }

    private IEnumerator FadeOut()
    {
        float start = currentFlash;
        float t = 0f;
        while (t < fadeOutDuration)
        {
            t += Time.unscaledDeltaTime;
            SetFlash(Mathf.Lerp(start, 0f, Mathf.Clamp01(t / fadeOutDuration)));
            yield return null;
        }

        SetFlash(0f);
        routine = null;
    }

    private void SetFlash(float amount)
    {
        currentFlash = Mathf.Clamp01(amount);
        foreach (var m in materials)
            if (m != null) m.SetFloat(FlashAmountId, currentFlash);
    }

    private void OnDisable()
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
        pointerInside = pointerDown = externalHover = false;
        if (buttonLinked && linkedButton != null) linkedButton.HoverExit();
        buttonLinked = false;
        hovered = false;
        SetFlash(0f);
    }

    private void OnDestroy()
    {
        foreach (var m in materials)
            if (m != null) Destroy(m);
    }
}