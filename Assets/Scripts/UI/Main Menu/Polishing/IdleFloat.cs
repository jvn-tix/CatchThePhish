using UnityEngine;

/// <summary>
/// Makes a UI element gently float up and down with a slight tilt, like it is idling.
/// Add to the Title Logo.
/// </summary>
public class IdleFloat : MonoBehaviour
{
    [Header("Float")]
    [Tooltip("How far the logo moves up and down from its resting spot, in canvas pixels.")]
    [SerializeField] private float bobHeight = 4f;

    [Tooltip("Seconds for one full up-and-down cycle. Higher = slower, calmer.")]
    [SerializeField] private float bobPeriod = 3f;

    [Header("Tilt")]
    [Tooltip("How far the logo rocks either side of straight, in degrees. Keep it small.")]
    [SerializeField] private float tiltAngle = 1.5f;

    [Tooltip("Seconds for one full rock back and forth. A different value than the float looks more natural.")]
    [SerializeField] private float tiltPeriod = 4.5f;

    [Header("Look")]
    [Tooltip("Move in whole canvas pixels so pixel art stays crisp (the float moves in tiny steps).")]
    [SerializeField] private bool snapToPixels = true;

    [Tooltip("Start at a random point in the cycle, so several floating objects don't move in sync.")]
    [SerializeField] private bool randomStartPhase = false;

    private RectTransform rect;
    private Vector2 applied;     // offset currently added to the position
    private float baseAngle;     // the rotation it had in the editor
    private float phase;

    private void Awake()
    {
        rect = (RectTransform)transform;
        baseAngle = rect.localEulerAngles.z;
        if (baseAngle > 180f) baseAngle -= 360f;

        if (randomStartPhase) phase = Random.value * 100f;
    }

    private void Update()
    {
        float t = Time.unscaledTime + phase;

        float y = Mathf.Sin(t * Mathf.PI * 2f / Mathf.Max(0.01f, bobPeriod)) * bobHeight;
        if (snapToPixels) y = Mathf.Round(y);

        // Applied as a change, so it works alongside other scripts that also move this object (e.g. parallax).
        Vector2 offset = new Vector2(0f, y);
        rect.anchoredPosition += offset - applied;
        applied = offset;

        // The tilt is offset in time from the float, so the two don't peak together.
        float z = baseAngle + Mathf.Sin(t * Mathf.PI * 2f / Mathf.Max(0.01f, tiltPeriod) + 1.3f) * tiltAngle;
        rect.localRotation = Quaternion.Euler(0f, 0f, z);
    }

    private void OnDisable()
    {
        if (rect == null) return;

        // Put it back exactly where it started.
        rect.anchoredPosition -= applied;
        applied = Vector2.zero;
        rect.localRotation = Quaternion.Euler(0f, 0f, baseAngle);
    }
}
