using UnityEngine;
using UnityEngine.EventSystems;

public class ResizableWindow : MonoBehaviour,
    IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler,
    IPointerMoveHandler, IPointerExitHandler
{
    [Header("Resize Settings")]
    public RectTransform targetWindow;
    public Vector2 minSize = new Vector2(450f, 280f);
    public Vector2 maxSize = new Vector2(1800f, 1000f);
    [Tooltip("Ketebalan area tepi yang bisa ditarik untuk resize (dalam pixel)")]
    public float borderThickness = 18f;

    [Header("Optional Cursor Icons")]
    public Texture2D horizontalCursor; // ↔
    public Texture2D verticalCursor;   // ↕
    public Texture2D diagonalNESW;     // ↗↙
    public Texture2D diagonalNWSE;     // ↖↘
    public Vector2 cursorHotspot = new Vector2(16f, 16f);

    private RectTransform parentRect;
    private Vector2 startMouseLocal;
    private Vector2 startSize;
    private Vector2 startAnchoredPos;

    private int resizeX = 0;
    private int resizeY = 0;
    private bool isResizing = false;

    private void Awake()
    {
        if (targetWindow == null)
            targetWindow = transform as RectTransform;

        if (targetWindow != null)
            parentRect = targetWindow.parent as RectTransform;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (targetWindow == null) return;

        DetectEdges(eventData.position, eventData.pressEventCamera);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (targetWindow == null || parentRect == null) return;

        DetectEdges(eventData.position, eventData.pressEventCamera);
        isResizing = (resizeX != 0 || resizeY != 0);

        if (!isResizing) return;

        startSize = targetWindow.sizeDelta;
        startAnchoredPos = targetWindow.anchoredPosition;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect, eventData.position, eventData.pressEventCamera, out startMouseLocal
        );

        Debug.Log($"[Resize] x={resizeX}, y={resizeY}, isResizing={isResizing}");

    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isResizing || targetWindow == null || parentRect == null) return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect, eventData.position, eventData.pressEventCamera, out Vector2 currentMouseLocal))
        {
            Vector2 delta = currentMouseLocal - startMouseLocal;

            float newWidth = startSize.x;
            float newHeight = startSize.y;

            if (resizeX == 1)       // Tepi Kanan
                newWidth = Mathf.Clamp(startSize.x + delta.x, minSize.x, maxSize.x);
            else if (resizeX == -1) // Tepi Kiri
                newWidth = Mathf.Clamp(startSize.x - delta.x, minSize.x, maxSize.x);

            if (resizeY == 1)       // Tepi Atas
                newHeight = Mathf.Clamp(startSize.y + delta.y, minSize.y, maxSize.y);
            else if (resizeY == -1) // Tepi Bawah
                newHeight = Mathf.Clamp(startSize.y - delta.y, minSize.y, maxSize.y);

            Vector2 sizeDiff = new Vector2(newWidth - startSize.x, newHeight - startSize.y);
            Vector2 pivot = targetWindow.pivot;

            float posOffsetX = 0f;
            if (resizeX == 1) posOffsetX = sizeDiff.x * pivot.x;
            else if (resizeX == -1) posOffsetX = -sizeDiff.x * (1f - pivot.x);

            float posOffsetY = 0f;
            if (resizeY == 1) posOffsetY = sizeDiff.y * pivot.y;
            else if (resizeY == -1) posOffsetY = -sizeDiff.y * (1f - pivot.y);

            targetWindow.sizeDelta = new Vector2(newWidth, newHeight);
            targetWindow.anchoredPosition = startAnchoredPos + new Vector2(posOffsetX, posOffsetY);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isResizing = false;
        resizeX = 0;
        resizeY = 0;
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if (isResizing || targetWindow == null) return;

        DetectEdges(eventData.position, eventData.pressEventCamera);
        UpdateCursor(resizeX, resizeY);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isResizing)
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    private void DetectEdges(Vector2 screenPos, Camera eventCamera)
    {
        resizeX = 0;
        resizeY = 0;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            targetWindow, screenPos, eventCamera, out Vector2 localPoint))
            return;

        Rect rect = targetWindow.rect;

        if (localPoint.x <= rect.xMin + borderThickness)
            resizeX = -1; // Kiri
        else if (localPoint.x >= rect.xMax - borderThickness)
            resizeX = 1;  // Kanan

        if (localPoint.y <= rect.yMin + borderThickness)
            resizeY = -1; // Bawah
        else if (localPoint.y >= rect.yMax - borderThickness)
            resizeY = 1;  // Atas
    }

    private void UpdateCursor(int x, int y)
    {
        if (x == 0 && y == 0)
        {
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        }
        else if ((x == 1 && y == 1) || (x == -1 && y == -1))
        {
            if (diagonalNESW != null) Cursor.SetCursor(diagonalNESW, cursorHotspot, CursorMode.Auto);
        }
        else if ((x == -1 && y == 1) || (x == 1 && y == -1))
        {
            if (diagonalNWSE != null) Cursor.SetCursor(diagonalNWSE, cursorHotspot, CursorMode.Auto);
        }
        else if (x != 0)
        {
            if (horizontalCursor != null) Cursor.SetCursor(horizontalCursor, cursorHotspot, CursorMode.Auto);
        }
        else if (y != 0)
        {
            if (verticalCursor != null) Cursor.SetCursor(verticalCursor, cursorHotspot, CursorMode.Auto);
        }
    }
}
