using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NotificationBannerUI : MonoBehaviour
{
    public GameObject bannerRoot;
    public TextMeshProUGUI messageText;
    public Image backgroundImage;
    public Color defaultColor = new Color(0.18f, 0.22f, 0.28f, 0.95f);

    [Header("Timing & Animation")]
    public float showSeconds = 3f;
    public float animDuration = 0.25f;
    public float delayBetweenNotifications = 0.15f; // Jeda tipis antar notif agar transisi terasa rapi
    public Vector2 slideOffset = new Vector2(0f, 80f);

    private struct NotificationRequest
    {
        public string text;
        public Color bgColor;

        public NotificationRequest(string text, Color bgColor)
        {
            this.text = text;
            this.bgColor = bgColor;
        }
    }

    private readonly Queue<NotificationRequest> notificationQueue = new Queue<NotificationRequest>();
    private CanvasGroup canvasGroup;
    private RectTransform bannerRect;
    private Vector2 targetAnchoredPos;
    private Coroutine queueCoroutine;

    private void Awake()
    {
        if (bannerRoot == null) return;

        if (backgroundImage == null)
            backgroundImage = bannerRoot.GetComponent<Image>();

        if (backgroundImage != null)
            defaultColor = backgroundImage.color;

        canvasGroup = bannerRoot.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = bannerRoot.AddComponent<CanvasGroup>();

        bannerRect = bannerRoot.GetComponent<RectTransform>();
        targetAnchoredPos = bannerRect.anchoredPosition;

        bannerRoot.SetActive(false);
    }

    public void ShowNotification(string text)
    {
        ShowNotification(text, defaultColor);
    }

    public void ShowNotification(string text, Color bgColor)
    {
        if (bannerRoot == null || messageText == null) return;

        // Masukkan ke antrean
        notificationQueue.Enqueue(new NotificationRequest(text, bgColor));

        // Jalankan pemroses antrean hanya jika sedang tidak berjalan
        if (queueCoroutine == null)
        {
            queueCoroutine = StartCoroutine(ProcessQueueRoutine());
        }
    }

    private IEnumerator ProcessQueueRoutine()
    {
        while (notificationQueue.Count > 0)
        {
            NotificationRequest current = notificationQueue.Dequeue();

            messageText.text = current.text;
            if (backgroundImage != null)
                backgroundImage.color = current.bgColor;

            yield return PlaySingleBannerRoutine();

            // Jeda sebentar jika masih ada notif berikutnya di antrean
            if (notificationQueue.Count > 0 && delayBetweenNotifications > 0f)
            {
                yield return new WaitForSeconds(delayBetweenNotifications);
            }
        }

        queueCoroutine = null;
    }

    private IEnumerator PlaySingleBannerRoutine()
    {
        bannerRoot.SetActive(true);

        Vector2 startPos = targetAnchoredPos + slideOffset;
        Vector2 endPos = targetAnchoredPos;

        // 1. Slide + Fade In
        float elapsed = 0f;
        while (elapsed < animDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / animDuration);
            float ease = 1f - Mathf.Pow(1f - t, 3f);

            canvasGroup.alpha = ease;
            bannerRect.anchoredPosition = Vector2.LerpUnclamped(startPos, endPos, ease);
            yield return null;
        }

        canvasGroup.alpha = 1f;
        bannerRect.anchoredPosition = endPos;

        // 2. Tahan selama showSeconds
        yield return new WaitForSeconds(showSeconds);

        // 3. Slide + Fade Out
        elapsed = 0f;
        while (elapsed < animDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / animDuration);
            float ease = 1f - Mathf.Pow(t, 2f);

            canvasGroup.alpha = ease;
            bannerRect.anchoredPosition = Vector2.LerpUnclamped(startPos, endPos, ease);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        bannerRect.anchoredPosition = endPos;
        bannerRoot.SetActive(false);
    }

    // Opsional: panggil saat ganti hari / reset game agar sisa notif hari kemarin tidak muncul di hari baru
    public void ClearQueue()
    {
        notificationQueue.Clear();
        if (queueCoroutine != null)
        {
            StopCoroutine(queueCoroutine);
            queueCoroutine = null;
        }

        if (bannerRoot != null)
        {
            bannerRect.anchoredPosition = targetAnchoredPos;
            bannerRoot.SetActive(false);
        }
    }
}
