using UnityEngine;
using UnityEngine.UI;

public class TutorialHighlight : MonoBehaviour
{
    public enum EffectType
    {
        Bounce,
        PulseFade,
        Both
    }

    [Header("Effect Settings")]
    public EffectType effectType = EffectType.Both;

    [Header("Bounce Settings (Untuk Panah)")]
    public Vector2 bounceOffset = new Vector2(0f, 15f);
    public float bounceSpeed = 4f;

    [Header("Pulse Fade Settings (Untuk Bingkai / Outline)")]
    [Range(0f, 1f)] public float minAlpha = 0.25f;
    [Range(0f, 1f)] public float maxAlpha = 1f;
    public float fadeSpeed = 4f;

    private RectTransform rectTransform;
    private Image targetImage;
    private Vector2 initialAnchoredPos;
    private bool initialized = false;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        targetImage = GetComponent<Image>();

        if (rectTransform != null)
        {
            initialAnchoredPos = rectTransform.anchoredPosition;
            initialized = true;
        }
    }

    private void OnEnable()
    {
        if (initialized && rectTransform != null)
        {
            rectTransform.anchoredPosition = initialAnchoredPos;
        }
    }

    private void Update()
    {
        // Pakai unscaledTime supaya animasi tetap jalan meskipun Time.timeScale = 0
        float t = Time.unscaledTime;

        if ((effectType == EffectType.Bounce || effectType == EffectType.Both) && rectTransform != null)
        {
            float wave = Mathf.Sin(t * bounceSpeed);
            rectTransform.anchoredPosition = initialAnchoredPos + bounceOffset * wave;
        }

        if ((effectType == EffectType.PulseFade || effectType == EffectType.Both) && targetImage != null)
        {
            float alpha = Mathf.Lerp(minAlpha, maxAlpha, (Mathf.Sin(t * fadeSpeed) + 1f) * 0.5f);
            Color c = targetImage.color;
            c.a = alpha;
            targetImage.color = c;
        }
    }
}
