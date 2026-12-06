using System.Collections;
using TMPro;
using UnityEngine;

public class NotificationBannerUI : MonoBehaviour
{
    public GameObject bannerRoot;
    public TextMeshProUGUI messageText;
    public float showSeconds = 3f;
    private Coroutine hideCoroutine;

    private void Awake()
    {
        if (bannerRoot != null) bannerRoot.SetActive(false);
    }

    public void ShowNotification(string text)
    {
        if (bannerRoot == null || messageText == null) return;

        messageText.text = text;
        bannerRoot.SetActive(true);

        if (hideCoroutine != null) StopCoroutine(hideCoroutine);
        hideCoroutine = StartCoroutine(HideAfterSeconds());
    }

    private IEnumerator HideAfterSeconds()
    {
        yield return new WaitForSeconds(showSeconds);
        bannerRoot.SetActive(false);
    }
}