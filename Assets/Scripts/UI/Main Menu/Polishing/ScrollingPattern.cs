using UnityEngine;

/// <summary>
/// Endlessly scrolls a seamless UI pattern (e.g. the zigzag edge of the Text Background).
/// It clones the target and keeps the clone one "loop length" behind it, so as the target
/// scrolls the clone fills the gap and the pattern never runs out.
///
/// Add this to an object that is NOT the target (e.g. the Canvas) and drag the target in.
/// The art must repeat seamlessly over the loop length (its height, for vertical scrolling).
/// </summary>
public class ScrollingPattern : MonoBehaviour
{
    [Tooltip("The image to scroll, e.g. Text Background.")]
    [SerializeField] private RectTransform target;

    [Tooltip("Which way the pattern moves. Only the dominant axis is used: (0,-1) = down, (0,1) = up, (1,0) = right, (-1,0) = left.")]
    [SerializeField] private Vector2 direction = new Vector2(0f, -1f);

    [Tooltip("Scroll speed in canvas pixels per second.")]
    [SerializeField] private float speed = 20f;

    [Tooltip("Distance after which the art repeats seamlessly. 0 = use the target's height (or width when scrolling sideways). Must be a multiple of one zigzag tooth.")]
    [SerializeField] private float loopLength = 0f;

    [Tooltip("Move in whole canvas pixels so pixel art stays crisp.")]
    [SerializeField] private bool snapToPixels = true;

    private RectTransform copy;
    private Vector2 dir;
    private float length;
    private float offset;     // 0..length, how far the pattern has travelled this loop
    private float applied;    // portion of 'offset' already added to the target's position

    // True while we are instantiating the loop copy, so the copy's own Awake does nothing.
    private static bool cloning;

    private void Awake()
    {
        if (cloning)
        {
            Destroy(this);
            return;
        }

        if (target == null)
        {
            Debug.LogWarning("ScrollingPattern: no target assigned.", this);
            enabled = false;
            return;
        }

        // Reduce to a single axis so the clone lines up exactly.
        bool vertical = Mathf.Abs(direction.y) >= Mathf.Abs(direction.x);
        dir = vertical
            ? new Vector2(0f, direction.y >= 0f ? 1f : -1f)
            : new Vector2(direction.x >= 0f ? 1f : -1f, 0f);

        length = loopLength > 0f ? loopLength : (vertical ? target.rect.height : target.rect.width);
        if (length <= 0f)
        {
            Debug.LogWarning("ScrollingPattern: loop length is 0. Set Loop Length.", this);
            enabled = false;
            return;
        }

        cloning = true;
        try { copy = (RectTransform)Instantiate(target.gameObject, target.parent).transform; }
        finally { cloning = false; }
        copy.name = target.name + " (loop copy)";
        copy.SetSiblingIndex(target.GetSiblingIndex());   // sits just behind the original
        PlaceCopy();
    }

    private void Update()
    {
        offset = Mathf.Repeat(offset + Mathf.Abs(speed) * Time.unscaledDeltaTime, length);
        float next = snapToPixels ? Mathf.Round(offset) : offset;

        // Delta-based, so other scripts that also nudge this object (parallax) don't fight it.
        target.anchoredPosition += dir * (next - applied);
        applied = next;
    }

    // After every script has moved the target this frame, keep the clone glued behind it.
    private void LateUpdate()
    {
        PlaceCopy();
    }

    private void PlaceCopy()
    {
        copy.anchoredPosition = target.anchoredPosition - dir * length;
    }

    private void OnDestroy()
    {
        if (copy != null) Destroy(copy.gameObject);
    }
}