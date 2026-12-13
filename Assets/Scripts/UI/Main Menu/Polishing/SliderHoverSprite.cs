using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Same hover behavior as SliderHover, but instead of a white highlight it swaps sprites:
/// each image changes to its "hover" sprite while the slider (or its text button) is hovered,
/// or while you drag it, and goes back to its normal sprite afterwards.
/// Add to the Music Slider / SFX Slider object.
/// </summary>
public class SliderHoverSprite : SliderHoverBase
{
    [System.Serializable]
    public class SpriteSwap
    {
        [Tooltip("The Image to change, e.g. Background, Fill or Handle.")]
        public Image image;

        [Tooltip("Sprite shown while hovered. Leave empty to keep this image unchanged.")]
        public Sprite hoverSprite;

        [Tooltip("Resize the image to the new sprite's own size. Good for the handle; leave off for stretched images like the fill.")]
        public bool setNativeSize = false;

        [HideInInspector] public Sprite normalSprite;
        [HideInInspector] public Vector2 normalSize;
    }

    [Tooltip("One entry per image that should change. The sprite already on the image is used as the normal one.")]
    [SerializeField] private SpriteSwap[] swaps;

    private void Awake()
    {
        foreach (var s in swaps)
        {
            if (s.image == null) continue;
            s.normalSprite = s.image.sprite;
            s.normalSize = s.image.rectTransform.sizeDelta;
        }
    }

    protected override void SetHighlighted(bool on)
    {
        foreach (var s in swaps)
        {
            if (s.image == null || s.hoverSprite == null) continue;

            s.image.sprite = on ? s.hoverSprite : s.normalSprite;

            if (s.setNativeSize)
            {
                if (on) s.image.SetNativeSize();
                else s.image.rectTransform.sizeDelta = s.normalSize;
            }
        }
    }

    protected override void ResetHighlightImmediate()
    {
        SetHighlighted(false);
    }
}
