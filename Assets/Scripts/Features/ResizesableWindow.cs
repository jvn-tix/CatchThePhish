using UnityEngine;
using UnityEngine.EventSystems;

public class ResizableWindow : MonoBehaviour, IBeginDragHandler, IDragHandler
{
    public RectTransform targetWindow;
    public Vector2 minSize = new Vector2(450f, 280f);
    public Vector2 maxSize = new Vector2(1800f, 1000f);

    private RectTransform parentRect;
    private Vector2 startMouseLocal;
    private Vector2 startSize;
    private Vector2 startAnchoredPos;

    private void Awake()
    {
        if (targetWindow == null)
            targetWindow = transform.parent as RectTransform;

        if (targetWindow != null)
            parentRect = targetWindow.parent as RectTransform;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (targetWindow == null || parentRect == null) return;

        startSize = targetWindow.sizeDelta;
        startAnchoredPos = targetWindow.anchoredPosition;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect, eventData.position, eventData.pressEventCamera, out startMouseLocal
        );
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (targetWindow == null || parentRect == null) return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect, eventData.position, eventData.pressEventCamera, out Vector2 currentMouseLocal))
        {
            Vector2 delta = currentMouseLocal - startMouseLocal;

            float newWidth = Mathf.Clamp(startSize.x + delta.x, minSize.x, maxSize.x);
            float newHeight = Mathf.Clamp(startSize.y - delta.y, minSize.y, maxSize.y);

            Vector2 newSize = new Vector2(newWidth, newHeight);
            Vector2 sizeDiff = newSize - startSize;

            targetWindow.sizeDelta = newSize;
            targetWindow.anchoredPosition = startAnchoredPos + new Vector2(
                sizeDiff.x * (1f - targetWindow.pivot.x),
                -sizeDiff.y * targetWindow.pivot.y
            );
        }
    }
}