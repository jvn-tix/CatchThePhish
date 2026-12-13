using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Plays a staggered slide-in whenever this panel is switched on: row by row from top to bottom,
/// each row slides in from the right and settles at its normal position (with a small bounce).
///
/// Put it on the panel object that MainMenu turns on and off (e.g. "Settings", "Player Actions"),
/// then list that panel's rows in the Inspector. Items in the same row move together
/// (e.g. "Music Container" + "Music Slider").
/// </summary>
public class MenuPanelSlideIn : MonoBehaviour
{
    [System.Serializable]
    public class Row
    {
        [Tooltip("Everything that should slide in together on this row.")]
        public RectTransform[] items;
    }

    [Tooltip("Top row first.")]
    [SerializeField] private Row[] rows;

    [Header("Motion")]
    [Tooltip("How far to the right (canvas pixels) items start.")]
    [SerializeField] private float slideDistance = 160f;

    [Tooltip("Seconds each row takes to slide in.")]
    [SerializeField] private float duration = 0.35f;

    [Tooltip("Seconds between one row starting and the next.")]
    [SerializeField] private float rowDelay = 0.08f;

    [Tooltip("0 = no bounce, 1 = small bounce past the final spot, 2 = big bounce.")]
    [SerializeField] private float overshoot = 1f;

    [Tooltip("Fade each row in while it slides.")]
    [SerializeField] private bool fade = true;

    [Tooltip("Move in whole canvas pixels so pixel art stays crisp.")]
    [SerializeField] private bool snapToPixels = true;

    [Header("Sounds (played through MenuSfx)")]
    [Tooltip("Plays once when the panel starts sliding in.")]
    [SerializeField] private AudioClip panelSound;
    [Range(0f, 1f)]
    [SerializeField] private float panelVolume = 1f;

    [Tooltip("Plays as each row starts to slide in (once per row).")]
    [SerializeField] private AudioClip rowSound;
    [Range(0f, 1f)]
    [SerializeField] private float rowVolume = 1f;

    [Header("When")]
    [Tooltip("Play every time this panel is switched on (including the first time the scene loads).")]
    [SerializeField] private bool playOnEnable = true;

    private class Item
    {
        public RectTransform rect;
        public CanvasGroup group;
        public Vector2 basePos;
    }

    private Item[][] built;          // built[row][i]
    private Coroutine routine;
    private bool changed;            // items are hidden / displaced and need restoring
    private bool positionsCaptured;  // basePos values are real (taken after the layout was built)

    private void OnEnable()
    {
        if (playOnEnable) Play();
    }

    private void OnDisable()
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
        Restore();
    }

    public void Play()
    {
        if (routine != null) StopCoroutine(routine);
        Restore();
        routine = StartCoroutine(Animate());
    }

    private IEnumerator Animate()
    {
        // Hide everything right away, so nothing shows at its final spot while the layout settles.
        Build();
        changed = true;
        positionsCaptured = false;
        foreach (var row in built)
            foreach (var it in row)
            {
                it.group.alpha = 0f;
                it.group.blocksRaycasts = false;   // no hover or clicks while moving
            }

        // A panel that was just switched on has not been laid out yet (its layout groups only
        // start working after this OnEnable). Wait a frame, then read the real resting spots.
        yield return null;
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)transform);
        foreach (var row in built)
            foreach (var it in row)
                it.basePos = it.rect.anchoredPosition;
        positionsCaptured = true;

        foreach (var row in built)
            foreach (var it in row)
                SetOffset(it, slideDistance);

        MenuSfx.Play(panelSound, panelVolume);
        bool[] rowStarted = new bool[built.Length];

        float t = 0f;
        float total = duration + rowDelay * Mathf.Max(0, built.Length - 1);

        while (t < total)
        {
            t += Time.unscaledDeltaTime;

            for (int r = 0; r < built.Length; r++)
            {
                if (!rowStarted[r] && t >= r * rowDelay)
                {
                    rowStarted[r] = true;
                    MenuSfx.Play(rowSound, rowVolume);
                }

                float n = Mathf.Clamp01((t - r * rowDelay) / duration);
                float eased = EaseOutBack(n, overshoot);

                foreach (var it in built[r])
                {
                    SetOffset(it, slideDistance * (1f - eased));

                    if (n <= 0f) it.group.alpha = 0f;                           // hasn't started yet
                    else it.group.alpha = fade ? Mathf.Clamp01(n * 2.5f) : 1f;  // fully visible early in the slide

                    if (n >= 1f) it.group.blocksRaycasts = true;
                }
            }

            yield return null;
        }

        Restore();   // exact resting positions, full alpha, clickable
        routine = null;
    }

    private void Build()
    {
        built = new Item[rows.Length][];
        for (int r = 0; r < rows.Length; r++)
        {
            var list = new System.Collections.Generic.List<Item>();
            if (rows[r].items != null)
            {
                foreach (var rt in rows[r].items)
                {
                    if (rt == null) continue;

                    var group = rt.GetComponent<CanvasGroup>();
                    if (group == null) group = rt.gameObject.AddComponent<CanvasGroup>();

                    list.Add(new Item { rect = rt, group = group });
                }
            }
            built[r] = list.ToArray();
        }
    }

    private void SetOffset(Item it, float offsetX)
    {
        if (snapToPixels) offsetX = Mathf.Round(offsetX);
        it.rect.anchoredPosition = it.basePos + new Vector2(offsetX, 0f);
    }

    // Puts everything back to its resting position, fully visible and clickable.
    private void Restore()
    {
        if (!changed || built == null) return;
        changed = false;

        foreach (var row in built)
            foreach (var it in row)
            {
                if (it.rect == null) continue;

                if (positionsCaptured) it.rect.anchoredPosition = it.basePos;
                it.group.alpha = 1f;
                it.group.blocksRaycasts = true;

                // Whatever the layout group thinks is right wins, so a stale position can never stick.
                if (it.rect.parent is RectTransform parent && it.rect.gameObject.activeInHierarchy)
                    LayoutRebuilder.MarkLayoutForRebuild(parent);
            }

        positionsCaptured = false;
    }

    // Overshoots past 1 and settles back, which gives the small bounce.
    private static float EaseOutBack(float t, float s)
    {
        t -= 1f;
        return t * t * ((s + 1f) * t + s) + 1f;
    }
}