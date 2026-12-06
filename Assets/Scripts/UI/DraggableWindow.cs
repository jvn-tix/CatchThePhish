using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableWindow : MonoBehaviour, IBeginDragHandler, IDragHandler, IPointerDownHandler
{
    public RectTransform targetWindow;
    public RectTransform desktopBounds; // Drag objek "Dekstop" ke sini

    private RectTransform parentRect;
    private Vector2 pointerOffset;

    private void Awake()
    {
        if (targetWindow == null)
            targetWindow = transform.parent as RectTransform;

        if (targetWindow != null)
            parentRect = targetWindow.parent as RectTransform;

        if (desktopBounds == null && parentRect != null)
            desktopBounds = parentRect;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (targetWindow != null)
            targetWindow.SetAsLastSibling();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (targetWindow == null || parentRect == null) return;

        targetWindow.SetAsLastSibling();
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect, eventData.position, eventData.pressEventCamera, out Vector2 localPointerPos))
        {
            pointerOffset = targetWindow.anchoredPosition - localPointerPos;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (targetWindow == null || parentRect == null) return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect, eventData.position, eventData.pressEventCamera, out Vector2 localPointerPos))
        {
            Vector2 desiredAnchoredPos = localPointerPos + pointerOffset;
            targetWindow.anchoredPosition = ClampToBounds(desiredAnchoredPos);
        }
    }

    private Vector2 ClampToBounds(Vector2 candidateAnchoredPos)
    {
        if (desktopBounds == null) return candidateAnchoredPos;

        Vector2 originalPos = targetWindow.anchoredPosition;
        targetWindow.anchoredPosition = candidateAnchoredPos;
        targetWindow.ForceUpdateRectTransforms();

        Vector3[] winCorners = new Vector3[4];
        Vector3[] boundCorners = new Vector3[4];
        targetWindow.GetWorldCorners(winCorners);
        desktopBounds.GetWorldCorners(boundCorners);

        Vector3 minBound = boundCorners[0]; // Bottom-left
        Vector3 maxBound = boundCorners[2]; // Top-right

        Vector3 minWin = winCorners[0];
        Vector3 maxWin = winCorners[2];

        float shiftX = 0f;
        float shiftY = 0f;

        // Jika ukuran window lebih kecil dari desktop, tahan agar tidak keluar batas
        if (maxWin.x > maxBound.x)
            shiftX = maxBound.x - maxWin.x;
        else if (minWin.x < minBound.x)
            shiftX = minBound.x - minWin.x;

        if (maxWin.y > maxBound.y)
            shiftY = maxBound.y - maxWin.y;
        else if (minWin.y < minBound.y)
            shiftY = minBound.y - minWin.y;

        targetWindow.anchoredPosition = originalPos;

        if (Mathf.Approximately(shiftX, 0f) && Mathf.Approximately(shiftY, 0f))
            return candidateAnchoredPos;

        Vector3 clampedWorldCenter = targetWindow.TransformPoint(targetWindow.rect.center) + new Vector3(shiftX, shiftY, 0f);
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            RectTransformUtility.WorldToScreenPoint(null, clampedWorldCenter),
            null,
            out Vector2 clampedParentLocal))
        {
            // Geser sesuai selisih center di ruang parent
            Vector2 currentCenterLocal = parentRect.InverseTransformPoint(targetWindow.TransformPoint(targetWindow.rect.center));
            Vector2 desiredCenterLocal = parentRect.InverseTransformPoint(
                targetWindow.TransformPoint(targetWindow.rect.center)
            );
            Vector2 deltaCenter = clampedParentLocal - currentCenterLocal;
            return candidateAnchoredPos + deltaCenter;
        }

        return candidateAnchoredPos;
    }
}