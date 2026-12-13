using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Mouse-driven parallax for UI layers on a Canvas.
/// Put this on the Canvas (or any object), then add each layer in the Inspector.
/// </summary>
public class MenuParallax : MonoBehaviour
{
    [System.Serializable]
    public class Layer
    {
        public RectTransform target;

        [Tooltip("Max pixels this layer moves from its start position at the screen edge.")]
        public Vector2 maxOffset = new Vector2(20f, 12f);

        [Tooltip("1 = move away from the mouse, -1 = follow the mouse. Use a negative value for foreground layers.")]
        public float direction = 1f;

        [HideInInspector] public Vector2 startPos;
    }

    [SerializeField] private Layer[] layers;

    [Tooltip("Higher = snappier, lower = floatier.")]
    [SerializeField] private float smoothing = 6f;

    private Vector2 current; // smoothed, normalised mouse position (-1..1)

    private void Awake()
    {
        foreach (var l in layers)
            if (l.target != null) l.startPos = l.target.anchoredPosition;
    }

    private void Update()
    {
        Vector2 target = GetNormalizedMouse();

        // Frame-rate independent smoothing
        current = Vector2.Lerp(current, target, 1f - Mathf.Exp(-smoothing * Time.unscaledDeltaTime));

        foreach (var l in layers)
        {
            if (l.target == null) continue;
            Vector2 offset = new Vector2(current.x * l.maxOffset.x, current.y * l.maxOffset.y) * l.direction;
            l.target.anchoredPosition = l.startPos + offset;
        }
    }

    private Vector2 GetNormalizedMouse()
    {
        Vector2 pos;
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current == null) return Vector2.zero;
        pos = Mouse.current.position.ReadValue();
#else
        pos = Input.mousePosition;
#endif
        // (0,0) at screen centre, +-1 at the edges
        float x = (pos.x / Screen.width) * 2f - 1f;
        float y = (pos.y / Screen.height) * 2f - 1f;
        return new Vector2(Mathf.Clamp(x, -1f, 1f), Mathf.Clamp(y, -1f, 1f));
    }
}
