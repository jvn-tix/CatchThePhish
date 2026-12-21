using System;
using System.Collections;
using TMPro;
using UnityEngine;
using DG.Tweening;

public class DayTransitionUI : MonoBehaviour
{
    [Header("UI References")]
    public CanvasGroup fadeGroup;
    public TextMeshProUGUI dayTitleText;
    public TextMeshProUGUI daySubtitleText;

    [Header("Timing")]
    public float fadeDuration = 0.6f;
    public float holdDuration = 1.8f;

    private void Awake()
    {
        if (fadeGroup != null)
        {
            fadeGroup.alpha = 0f;
            fadeGroup.blocksRaycasts = false;
        }
        gameObject.SetActive(false);
    }

    public void PlayTransition(int nextDay, Action onScreenBlack = null, Action onComplete = null)
    {
        gameObject.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(TransitionRoutine(nextDay, onScreenBlack, onComplete));
    }

    private IEnumerator TransitionRoutine(int nextDay, Action onScreenBlack, Action onComplete)
    {
        if (fadeGroup != null) fadeGroup.blocksRaycasts = true;

        // Kosongkan teks dulu saat mulai fade ke hitam
        if (dayTitleText != null) dayTitleText.alpha = 0f;
        if (daySubtitleText != null) daySubtitleText.alpha = 0f;

        // 1. Fade to Black
        yield return fadeGroup.DOFade(1f, fadeDuration).SetUpdate(true).WaitForCompletion();

        // 2. Ganti state hari & reset UI saat layar sedang hitam total
        onScreenBlack?.Invoke();

        // Set teks hari berikutnya
        if (dayTitleText != null) dayTitleText.text = $"DAY {nextDay}";
        if (daySubtitleText != null) daySubtitleText.text = GetSubtitleForDay(nextDay);

        // Munculkan teks pelan-pelan
        if (dayTitleText != null) dayTitleText.DOFade(1f, 0.4f).SetUpdate(true);
        if (daySubtitleText != null) daySubtitleText.DOFade(1f, 0.4f).SetDelay(0.15f).SetUpdate(true);

        // 3. Tahan sebentar biar player sempat baca
        yield return new WaitForSecondsRealtime(holdDuration);

        // Hilangkan teks sebelum layar kembali terang
        if (dayTitleText != null) dayTitleText.DOFade(0f, 0.3f).SetUpdate(true);
        if (daySubtitleText != null) daySubtitleText.DOFade(0f, 0.3f).SetUpdate(true);
        yield return new WaitForSecondsRealtime(0.3f);

        // 4. Fade In ke Office
        yield return fadeGroup.DOFade(0f, fadeDuration).SetUpdate(true).WaitForCompletion();

        if (fadeGroup != null) fadeGroup.blocksRaycasts = false;
        gameObject.SetActive(false);

        onComplete?.Invoke();
    }

    private string GetSubtitleForDay(int day)
    {
        return day switch
        {
            2 => "Something Is Wrong",
            3 => "The Final Catch",
            _ => "First Day at Work"
        };
    }
}
