using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Shared hover logic for slider highlights: hovering or dragging the slider triggers its linked text
/// button, hovering the text button highlights the slider, and the highlight is held while dragging.
/// Subclasses decide HOW the slider is highlighted (flash, sprite swap, ...).
/// </summary>
public abstract class SliderHoverBase : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Linked text button")]
    [Tooltip("The text button (e.g. Music Button) whose hover effect should play along with this slider.")]
    [SerializeField] protected ButtonHoverSquash linkedButton;

    private bool pointerInside;
    private bool pointerDown;
    private bool externalHover;   // true while the mouse is on the linked text button
    private bool buttonLinked;    // true while we are driving the linked button's hover
    private bool hovered;

    /// <summary>Show or hide the highlight. Called only when the state actually changes.</summary>
    protected abstract void SetHighlighted(bool on);

    /// <summary>Put the slider back to its normal look immediately (used when disabled).</summary>
    protected virtual void ResetHighlightImmediate() { }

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

        SetHighlighted(hovered);
    }

    protected virtual void OnDisable()
    {
        pointerInside = pointerDown = externalHover = false;
        if (buttonLinked && linkedButton != null) linkedButton.HoverExit();
        buttonLinked = false;
        hovered = false;
        ResetHighlightImmediate();
    }
}
