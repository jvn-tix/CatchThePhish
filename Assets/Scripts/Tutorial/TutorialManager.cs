using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class TutorialManager : MonoBehaviour
{
    public enum TutorialStep
    {
        None,
        WelcomeAtOffice,
        IntroAtDesktop,         // Lanjut setelah pemain klik PC masuk Desktop
        OpenMailbox,
        InspectCompanyDir,
        ReleaseSafeEmail,
        OpenWebsiteChecker,
        OpenRules,
        ExplainRulesAndMagnifier,
        ReportPhishEmail,
        Completed
    }

    [Header("References")]
    public DayClockManager clockManager;
    public InboxCoordinator inboxCoordinator;
    public MessageData safeExampleEmail;    // Email latihan yang AMAN
    public MessageData phishExampleEmail;   // Email latihan yang PHISHING

    [Header("UI Panels")]
    public GameObject officeDialogPanel;      // Dialog Adrian saat di Office
    public TextMeshProUGUI officeDialogText;  // Teks di dalam panel Office

    public GameObject adrianPopupPanel;       // Pop-up Adrian saat di Desktop
    public TextMeshProUGUI adrianText;        // Teks di dalam pop-up Desktop
    public Button nextButton;

    [Header("Tutorial Highlights")]
    public GameObject pcHighlight;
    public GameObject mailboxHighlight;
    public GameObject companyDirHighlight;
    public GameObject webCheckerHighlight;
    public GameObject rulesHighlight;
    public GameObject releaseBtnHighlight;
    public GameObject reportBtnHighlight;

    [Header("Highlight Timing")]
    public float highlightDelay = 0.25f;      // Jeda singkat SETELAH teks selesai diketik
    private Coroutine highlightCoroutine;

    [Header("Animation Settings")]
    public float panelAnimDuration = 0.35f;   // Durasi animasi muncul panel (DOTween)
    public float charsPerSecond = 45f;        // Kecepatan ketik teks (huruf per detik)
    private Coroutine typewriterCoroutine;

    public TutorialStep CurrentStep { get; private set; } = TutorialStep.None;
    public bool IsTutorialActive => CurrentStep != TutorialStep.None && CurrentStep != TutorialStep.Completed;

    private void Awake()
    {
        if (officeDialogPanel != null) officeDialogPanel.SetActive(false);
        if (adrianPopupPanel != null) adrianPopupPanel.SetActive(false);
        if (nextButton != null) nextButton.onClick.AddListener(OnNextClicked);
        HideAllHighlights();
    }

    // Dipanggil saat game mulai di Office (dari GameFlowController.Start() jika Day 1)
    public void StartDay1Tutorial()
    {
        CurrentStep = TutorialStep.WelcomeAtOffice;
        if (adrianPopupPanel != null) adrianPopupPanel.SetActive(false);
        if (nextButton != null) nextButton.gameObject.SetActive(false);

        ShowPanelWithTween(officeDialogPanel);

        if (clockManager != null) clockManager.PauseClock();
        UpdateUI();
    }

    // Dipanggil dari DesktopWindowUI.OpenDesktopFromOffice()
    public void NotifyDesktopOpened()
    {
        if (CurrentStep == TutorialStep.WelcomeAtOffice)
        {
            CurrentStep = TutorialStep.IntroAtDesktop;

            if (officeDialogPanel != null) officeDialogPanel.SetActive(false);
            ShowPanelWithTween(adrianPopupPanel);
            if (nextButton != null) nextButton.gameObject.SetActive(true);

            if (inboxCoordinator != null)
            {
                if (safeExampleEmail != null) inboxCoordinator.SendDirectMessage(safeExampleEmail);
                if (phishExampleEmail != null) inboxCoordinator.SendDirectMessage(phishExampleEmail);
            }

            UpdateUI();
        }
    }

    private void OnNextClicked()
    {
        switch (CurrentStep)
        {
            case TutorialStep.IntroAtDesktop:
                CurrentStep = TutorialStep.OpenMailbox;
                if (nextButton != null) nextButton.gameObject.SetActive(false);
                break;
            case TutorialStep.ExplainRulesAndMagnifier:
                CurrentStep = TutorialStep.ReportPhishEmail;
                if (nextButton != null) nextButton.gameObject.SetActive(false);
                break;
            case TutorialStep.Completed:
                FinishTutorialAndStartWork();
                return;
        }
        UpdateUI();
    }

    // Dipanggil dari DesktopWindowUI.OpenApp(targetWindow)
    public void NotifyAppOpened(string appWindowName)
    {
        if (!IsTutorialActive) return;

        if (CurrentStep == TutorialStep.OpenMailbox && appWindowName.Contains("Mailbox"))
        {
            CurrentStep = TutorialStep.InspectCompanyDir;
            UpdateUI();
        }
        else if (CurrentStep == TutorialStep.InspectCompanyDir && appWindowName.Contains("CompanyDir"))
        {
            CurrentStep = TutorialStep.ReleaseSafeEmail;
            UpdateUI();
        }
        else if (CurrentStep == TutorialStep.OpenWebsiteChecker && appWindowName.Contains("WebChecker"))
        {
            CurrentStep = TutorialStep.OpenRules;
            UpdateUI();
        }
        else if (CurrentStep == TutorialStep.OpenRules && appWindowName.Contains("Rulebook"))
        {
            CurrentStep = TutorialStep.ExplainRulesAndMagnifier;
            if (nextButton != null) nextButton.gameObject.SetActive(true);
            UpdateUI();
        }
    }

    // Dipanggil dari InboxCoordinator saat pemain menekan Release / Report
    public void NotifyDecisionMade(bool choseReport)
    {
        if (!IsTutorialActive) return;

        // Jika pemain menekan Release pada email aman
        if (CurrentStep == TutorialStep.ReleaseSafeEmail && !choseReport)
        {
            CurrentStep = TutorialStep.OpenWebsiteChecker;
            UpdateUI();
        }
        // Jika pemain menekan Report pada email phishing
        else if (CurrentStep == TutorialStep.ReportPhishEmail && choseReport)
        {
            CurrentStep = TutorialStep.Completed;
            if (nextButton != null)
            {
                nextButton.gameObject.SetActive(true);
                TextMeshProUGUI btnLabel = nextButton.GetComponentInChildren<TextMeshProUGUI>();
                if (btnLabel != null) btnLabel.text = "Mulai Kerja";
            }
            UpdateUI();
        }
    }

    private void UpdateUI()
    {
        // Matikan highlight lama saat berpindah step
        if (highlightCoroutine != null)
            StopCoroutine(highlightCoroutine);
        HideAllHighlights();

        switch (CurrentStep)
        {
            case TutorialStep.WelcomeAtOffice:
                PlayTypewriter(officeDialogText, "<b>Adrian Cole:</b>\nSelamat datang di hari pertamamu! Aku Adrian, Lead IT di sini. Silakan klik <b>komputer di mejamu</b> untuk membuka Desktop dan mulai orientasi.");
                break;
            case TutorialStep.IntroAtDesktop:
                PlayTypewriter(adrianText, "<b>Adrian Cole:</b>\nNah, sudah masuk Desktop! Sebelum mulai shift, aku kenalin dulu semua alat kerjamu. Klik <b>Lanjut</b> ya.");
                break;
            case TutorialStep.OpenMailbox:
                PlayTypewriter(adrianText, "<b>Adrian Cole:</b>\nPertama, buka ikon <b>MailBox</b>. Aku sudah kirim 2 email contoh (1 aman, 1 palsu) buat latihan.");
                break;
            case TutorialStep.InspectCompanyDir:
                PlayTypewriter(adrianText, "<b>Adrian Cole:</b>\nLihat email pertama. Untuk memastikan logo & domain pengirimnya asli, coba buka <b>CompanyDir</b>.");
                break;
            case TutorialStep.ReleaseSafeEmail:
                PlayTypewriter(adrianText, "<b>Adrian Cole:</b>\nDi <b>CompanyDir</b> tertulis logo dan domain resminya cocok! Kembali ke MailBox dan klik <b>Release</b> pada email aman tadi.");
                break;
            case TutorialStep.OpenWebsiteChecker:
                PlayTypewriter(adrianText, "<b>Adrian Cole:</b>\nMantap! Nah, email kedua punya link mencurigakan. Buka <b>Website Checker</b> untuk mengecek link tersebut.");
                break;
            case TutorialStep.OpenRules:
                PlayTypewriter(adrianText, "<b>Adrian Cole:</b>\nBagus! Sekarang coba buka <b>rules.txt</b> supaya kamu tahu ciri-ciri lengkap email phishing.");
                break;
            case TutorialStep.ExplainRulesAndMagnifier:
                PlayTypewriter(adrianText, "<b>Adrian Cole:</b>\nDi sini daftar aturannya. Jangan lupa juga ada <b>Magnifying Glass</b> untuk memperbesar logo atau teks kecil yang mencurigakan. Klik <b>Lanjut</b>.");
                break;
            case TutorialStep.ReportPhishEmail:
                PlayTypewriter(adrianText, "<b>Adrian Cole:</b>\nSekarang kembali ke MailBox dan klik <b>Report</b> pada email palsu tadi!");
                break;
            case TutorialStep.Completed:
                PlayTypewriter(adrianText, "<b>Adrian Cole:</b>\nKeren, kamu sudah siap! Sekarang kerjaan sebenarnya dan story hari pertama dimulai. Semoga sukses!");
                break;
        }
    }

    private void ShowPanelWithTween(GameObject panel)
    {
        if (panel == null) return;

        panel.SetActive(true);
        panel.transform.DOKill();

        CanvasGroup cg = panel.GetComponent<CanvasGroup>();
        if (cg == null) cg = panel.AddComponent<CanvasGroup>();

        cg.DOKill();
        cg.alpha = 0f;
        panel.transform.localScale = Vector3.one * 0.85f;

        float dur = panelAnimDuration > 0f ? panelAnimDuration : 0.35f;
        cg.DOFade(1f, dur).SetUpdate(true);
        panel.transform.DOScale(Vector3.one, dur).SetEase(Ease.OutBack).SetUpdate(true);
    }

    private void PlayTypewriter(TextMeshProUGUI targetText, string fullText)
    {
        if (targetText == null) return;

        if (typewriterCoroutine != null)
            StopCoroutine(typewriterCoroutine);

        typewriterCoroutine = StartCoroutine(TypewriterRoutine(targetText, fullText));
    }

    private IEnumerator TypewriterRoutine(TextMeshProUGUI targetText, string fullText)
    {
        // Tunggu 1 frame supaya panel dan TMP selesai inisialisasi
        yield return null;

        targetText.text = fullText;
        targetText.ForceMeshUpdate(true, true);

        int totalChars = targetText.textInfo.characterCount > 0
            ? targetText.textInfo.characterCount
            : fullText.Length;

        targetText.maxVisibleCharacters = 0;

        float speed = charsPerSecond > 0f ? charsPerSecond : 45f;
        float delayPerChar = 1f / speed;

        for (int i = 0; i <= totalChars; i++)
        {
            targetText.maxVisibleCharacters = i;
            yield return new WaitForSecondsRealtime(delayPerChar);
        }

        targetText.maxVisibleCharacters = totalChars;

        // Setelah teks selesai diketik, baru nyalakan highlight
        if (IsTutorialActive)
            highlightCoroutine = StartCoroutine(ShowHighlightAfterDelay());
    }

    private void HideAllHighlights()
    {
        if (pcHighlight != null) pcHighlight.SetActive(false);
        if (mailboxHighlight != null) mailboxHighlight.SetActive(false);
        if (companyDirHighlight != null) companyDirHighlight.SetActive(false);
        if (webCheckerHighlight != null) webCheckerHighlight.SetActive(false);
        if (rulesHighlight != null) rulesHighlight.SetActive(false);
        if (releaseBtnHighlight != null) releaseBtnHighlight.SetActive(false);
        if (reportBtnHighlight != null) reportBtnHighlight.SetActive(false);
    }

    private IEnumerator ShowHighlightAfterDelay()
    {
        yield return new WaitForSecondsRealtime(highlightDelay);

        if (pcHighlight != null) pcHighlight.SetActive(CurrentStep == TutorialStep.WelcomeAtOffice);
        if (mailboxHighlight != null) mailboxHighlight.SetActive(CurrentStep == TutorialStep.OpenMailbox);
        if (companyDirHighlight != null) companyDirHighlight.SetActive(CurrentStep == TutorialStep.InspectCompanyDir);
        if (webCheckerHighlight != null) webCheckerHighlight.SetActive(CurrentStep == TutorialStep.OpenWebsiteChecker);
        if (rulesHighlight != null) rulesHighlight.SetActive(CurrentStep == TutorialStep.OpenRules);
        if (releaseBtnHighlight != null) releaseBtnHighlight.SetActive(CurrentStep == TutorialStep.ReleaseSafeEmail);
        if (reportBtnHighlight != null) reportBtnHighlight.SetActive(CurrentStep == TutorialStep.ReportPhishEmail);
    }

    private void FinishTutorialAndStartWork()
    {
        if (highlightCoroutine != null)
            StopCoroutine(highlightCoroutine);

        if (typewriterCoroutine != null)
            StopCoroutine(typewriterCoroutine);

        HideAllHighlights();

        if (adrianPopupPanel != null)
        {
            CanvasGroup cg = adrianPopupPanel.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.DOFade(0f, 0.2f).SetUpdate(true);
            }
            adrianPopupPanel.transform.DOScale(Vector3.one * 0.85f, 0.2f)
                .SetEase(Ease.InBack)
                .SetUpdate(true)
                .OnComplete(() => adrianPopupPanel.SetActive(false));
        }

        if (clockManager != null) clockManager.ResumeClock();
        if (inboxCoordinator != null)
        {
            inboxCoordinator.spawnCountdown = 5f;
        }
    }
}
