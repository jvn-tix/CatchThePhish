using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NotificationBannerUI : MonoBehaviour
{
    [Header("Template & Container")]
    public GameObject bannerRoot;       // Dijadikan prefab/template (otomatis di-disable saat Awake)
    public Transform stackContainer;    // Parent ber-VerticalLayoutGroup (kosongkan jika sama dengan parent bannerRoot)
    public Color defaultColor = new Color(0.18f, 0.22f, 0.28f, 0.95f);

    [Header("Stack Settings")]
    public int maxVisibleNotifications = 4;
    public bool newestOnTop = true;     // true = notif terbaru di atas, yang lama turun ke bawah

    [Header("Timing & Animation")]
    public float showSeconds = 3f;
    public float animDuration = 0.25f;
    public Vector2 slideOffset = new Vector2(80f, 0f); // Geser tipis dari kanan (seperti toast Windows)

    private readonly List<GameObject> activeBanners = new List<GameObject>();

    private void Awake()
    {
        if (bannerRoot == null) return;

        if (stackContainer == null)
            stackContainer = bannerRoot.transform.parent;

        Image templateImg = bannerRoot.GetComponent<Image>();
        if (templateImg != null)
            defaultColor = templateImg.color;

        // Sembunyikan template asli agar tidak ikut tampil di layar
        bannerRoot.SetActive(false);
    }

    public void ShowNotification(string text)
    {
        ShowNotification(text, defaultColor);
    }

    public void ShowNotification(string text, Color bgColor)
    {
        if (bannerRoot == null || stackContainer == null) return;

        // Jika stack penuh, hapus notif paling lama
        if (activeBanners.Count >= maxVisibleNotifications)
        {
            GameObject oldest = newestOnTop
                ? activeBanners[activeBanners.Count - 1]
                : activeBanners[0];

            activeBanners.Remove(oldest);
            if (oldest != null) Destroy(oldest);
        }

        // Buat clone baru dari template
        GameObject item = Instantiate(bannerRoot, stackContainer);
        item.SetActive(true);

        if (newestOnTop)
        {
            item.transform.SetAsFirstSibling();
            activeBanners.Insert(0, item);
        }
        else
        {
            item.transform.SetAsLastSibling();
            activeBanners.Add(item);
        }

        // Isi teks & warna background
        TextMeshProUGUI msgText = item.GetComponentInChildren<TextMeshProUGUI>(true);
        if (msgText != null)
            msgText.text = text;

        Image bgImg = item.GetComponent<Image>();
        if (bgImg != null)
            bgImg.color = bgColor;

        CanvasGroup cg = item.GetComponent<CanvasGroup>();
        if (cg == null)
            cg = item.AddComponent<CanvasGroup>();

        StartCoroutine(AnimateBannerRoutine(item, cg));
    }

    private IEnumerator AnimateBannerRoutine(GameObject item, CanvasGroup cg)
    {
        RectTransform rect = item.GetComponent<RectTransform>();
        Vector2 basePos = rect != null ? rect.anchoredPosition : Vector2.zero;

        // 1. Fade In (+ slide tipis kalau tidak sedang dikunci Layout Group)
        float elapsed = 0f;
        while (elapsed < animDuration)
        {
            if (item == null) yield break;

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / animDuration);
            float ease = 1f - Mathf.Pow(1f - t, 3f);

            cg.alpha = ease;
            if (rect != null && slideOffset != Vector2.zero)
                rect.anchoredPosition = basePos + slideOffset * (1f - ease);

            yield return null;
        }

        if (item == null) yield break;
        cg.alpha = 1f;

        // 2. Tahan selama showSeconds
        yield return new WaitForSeconds(showSeconds);

        // 3. Fade Out
        elapsed = 0f;
        while (elapsed < animDuration)
        {
            if (item == null) yield break;

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / animDuration);
            cg.alpha = 1f - (t * t);
            yield return null;
        }

        if (item != null)
        {
            activeBanners.Remove(item);
            Destroy(item);
        }
    }

    // Panggil saat ganti hari / reset game agar sisa notif hari kemarin langsung bersih
    public void ClearQueue()
    {
        StopAllCoroutines();
        for (int i = activeBanners.Count - 1; i >= 0; i--)
        {
            if (activeBanners[i] != null)
                Destroy(activeBanners[i]);
        }
        activeBanners.Clear();
    }
}
