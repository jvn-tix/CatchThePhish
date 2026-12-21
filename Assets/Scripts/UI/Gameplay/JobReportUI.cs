using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class JobReportUI : MonoBehaviour
{
    [Header("References")]
    public GameFlowController gameFlow;
    public ValidationScorer scorer;

    [Header("UI Text Fields")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI totalProcessedText;
    public TextMeshProUGUI correctText;
    public TextMeshProUGUI incorrectText;
    public TextMeshProUGUI accuracyText;
    public TextMeshProUGUI statusMessageText;

    [Header("Button")]
    public Button nextDayButton;
    public TextMeshProUGUI nextDayButtonLabel;

    [Header("Animation")]
    public float animDuration = 0.3f;

    private CanvasGroup canvasGroup;

    private void Awake()
    {
        if (nextDayButton != null)
            nextDayButton.onClick.AddListener(OnNextDayClicked);

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    // Otomatis jalan setiap kali GameFlowController memanggil jobReportPanel.SetActive(true)
    private void OnEnable()
    {
        if (gameFlow == null) gameFlow = GameFlowController.Instance;
        if (scorer == null && gameFlow != null) scorer = gameFlow.scorer;

        RefreshReportUI();
        PlayShowAnimation();
    }

    private void RefreshReportUI()
    {
        int day = gameFlow != null ? gameFlow.currentDay : 1;
        int maxDays = gameFlow != null ? gameFlow.maxDays : 3;

        int correct = scorer != null ? scorer.CorrectCount : 0;
        int incorrect = scorer != null ? scorer.IncorrectCount : 0;
        int total = correct + incorrect;
        float accuracy = scorer != null ? scorer.AccuracyRatio * 100f : 0f;

        if (titleText != null)
            titleText.text = $"LAPORAN KERJA — HARI {day}";

        if (totalProcessedText != null)
            totalProcessedText.text = $"Total Email Diproses : {total}";

        if (correctText != null)
            correctText.text = $"Keputusan Benar      : {correct}";

        if (incorrectText != null)
            incorrectText.text = $"Keputusan Salah      : {incorrect}";

        if (accuracyText != null)
            accuracyText.text = $"Akurasi              : {accuracy:F0}%";

        // Pesan evaluasi singkat berdasarkan akurasi
        if (statusMessageText != null)
        {
            if (accuracy >= 80f)
                statusMessageText.text = "Kerja bagus! Keamanan NEXORA terjaga dengan baik.";
            else if (accuracy >= 70f)
                statusMessageText.text = "Cukup baik, tapi tetap waspada terhadap trik phishing baru.";
            else
                statusMessageText.text = "Perlu lebih teliti! Beberapa ancaman berhasil lolos.";
        }

        // Ubah teks tombol di hari terakhir
        if (nextDayButtonLabel != null)
        {
            nextDayButtonLabel.text = (day >= maxDays) ? "Lihat Hasil Akhir" : $"Lanjut ke Hari {day + 1}";
        }
    }

    private void OnNextDayClicked()
    {
        if (gameFlow != null)
            gameFlow.CompleteDayAndGoNext();
        else
            gameObject.SetActive(false);
    }

    private void PlayShowAnimation()
    {
        transform.DOKill();
        canvasGroup.DOKill();

        canvasGroup.alpha = 0f;
        transform.localScale = Vector3.one * 0.9f;

        canvasGroup.DOFade(1f, animDuration).SetUpdate(true);
        transform.DOScale(Vector3.one, animDuration).SetEase(Ease.OutBack).SetUpdate(true);
    }
}
