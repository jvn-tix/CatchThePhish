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
        IntroAtDesktop,
        OpenMailbox,
        InspectCompanyDir,
        ReleaseSafeEmail,
        OpenWebsiteChecker,
        CheckLinkInWebChecker,  // [BARU] Step khusus masukkan & cek link di Website Checker
        OpenRules,
        ExplainRulesAndMagnifier,
        ExplainPhishSender,     // Red Flag 1: Alamat pengirim palsu
        ExplainPhishSubject,    // Red Flag 2: Kata [URGENT]
        ExplainPhishLink,       // Red Flag 3: Link mencurigakan .xyz
        ReportPhishEmail,
        Completed
    }

    [Header("References")]
    public DayClockManager clockManager;
    public InboxCoordinator inboxCoordinator;
    public MessageData safeExampleEmail;
    public MessageData phishExampleEmail;

    [Header("Single Unified Dialog UI")]
    public GameObject dialogPanel;          // Satu panel untuk Office & Desktop
    public TextMeshProUGUI dialogText;      // Satu teks untuk semua dialog Adrian
    public Button nextButton;

    [Header("Tutorial Highlights")]
    public GameObject pcHighlight;
    public GameObject mailboxHighlight;
    public GameObject companyDirHighlight;
    public GameObject webCheckerHighlight;
    public GameObject webCheckerInputHighlight; // [BARU] Highlight input / tombol cek di WebChecker
    public GameObject rulesHighlight;
    public GameObject releaseBtnHighlight;
    public GameObject reportBtnHighlight;

    [Header("Phishing Red Flag Highlights")]
    public GameObject phishSenderHighlight;
    public GameObject phishSubjectHighlight;
    public GameObject phishLinkHighlight;

    [Header("Highlight Timing")]
    public float highlightDelay = 0.25f;
    private Coroutine highlightCoroutine;

    [Header("Animation Settings")]
    public float panelAnimDuration = 0.35f;
    public float charsPerSecond = 45f;
    private Coroutine typewriterCoroutine;

    public TutorialStep CurrentStep { get; private set; } = TutorialStep.None;
    public bool IsTutorialActive => CurrentStep != TutorialStep.None && CurrentStep != TutorialStep.Completed;

    private void Awake()
    {
        if (dialogPanel != null) dialogPanel.SetActive(false);
        if (nextButton != null) nextButton.onClick.AddListener(OnNextClicked);
        HideAllHighlights();
    }

    public void StartDay1Tutorial()
    {
        CurrentStep = TutorialStep.WelcomeAtOffice;
        if (nextButton != null) nextButton.gameObject.SetActive(false);

        ShowPanelWithTween(dialogPanel);

        if (clockManager != null) clockManager.PauseClock();
        UpdateUI();
    }

    public void NotifyDesktopOpened()
    {
        if (CurrentStep == TutorialStep.WelcomeAtOffice)
        {
            CurrentStep = TutorialStep.IntroAtDesktop;

            if (dialogPanel != null && !dialogPanel.activeSelf)
                ShowPanelWithTween(dialogPanel);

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
                CurrentStep = TutorialStep.ExplainPhishSender;
                if (nextButton != null) nextButton.gameObject.SetActive(true);
                break;
            case TutorialStep.ExplainPhishSender:
                CurrentStep = TutorialStep.ExplainPhishSubject;
                if (nextButton != null) nextButton.gameObject.SetActive(true);
                break;
            case TutorialStep.ExplainPhishSubject:
                CurrentStep = TutorialStep.ExplainPhishLink;
                if (nextButton != null) nextButton.gameObject.SetActive(true);
                break;
            case TutorialStep.ExplainPhishLink:
                CurrentStep = TutorialStep.OpenWebsiteChecker;
                if (nextButton != null) nextButton.gameObject.SetActive(false);
                break;
            case TutorialStep.Completed:
                FinishTutorialAndStartWork();
                return;
        }
        UpdateUI();
    }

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
            // [UBAH] Lanjut ke step memasukkan & mengecek link
            CurrentStep = TutorialStep.CheckLinkInWebChecker;
            UpdateUI();
        }
        else if (CurrentStep == TutorialStep.OpenRules && appWindowName.Contains("Rulebook"))
        {
            CurrentStep = TutorialStep.ExplainRulesAndMagnifier;
            if (nextButton != null) nextButton.gameObject.SetActive(true);
            UpdateUI();
        }
    }

    // [BARU] Panggil fungsi ini dari script WebsiteChecker saat pemain menekan tombol Check/Scan link
    public void NotifyLinkChecked()
    {
        if (!IsTutorialActive) return;

        if (CurrentStep == TutorialStep.CheckLinkInWebChecker)
        {
            CurrentStep = TutorialStep.ReportPhishEmail;
            UpdateUI();
        }
    }

    public void NotifyDecisionMade(bool choseReport)
    {
        if (!IsTutorialActive) return;

        if (CurrentStep == TutorialStep.ReleaseSafeEmail && !choseReport)
        {
            CurrentStep = TutorialStep.OpenRules;
            UpdateUI();
        }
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
        if (highlightCoroutine != null)
            StopCoroutine(highlightCoroutine);
        HideAllHighlights();

        switch (CurrentStep)
        {
            case TutorialStep.WelcomeAtOffice:
                PlayTypewriter("<b>Adrian Cole:</b>\nSelamat datang di hari pertamamu! Aku Adrian, Lead IT di sini. Silakan klik <b>komputer di mejamu</b> untuk membuka Desktop dan mulai orientasi.");
                break;
            case TutorialStep.IntroAtDesktop:
                PlayTypewriter("<b>Adrian Cole:</b>\nNah, sudah masuk Desktop! Sebelum mulai shift, aku kenalin dulu semua alat kerjamu. Klik <b>Lanjut</b> ya.");
                break;
            case TutorialStep.OpenMailbox:
                PlayTypewriter("<b>Adrian Cole:</b>\nPertama, buka ikon <b>MailBox</b>. Aku sudah kirim 2 email contoh (1 aman, 1 palsu) buat latihan.");
                break;
            case TutorialStep.InspectCompanyDir:
                PlayTypewriter("<b>Adrian Cole:</b>\nLihat email pertama. Untuk memastikan logo & domain pengirimnya asli, coba buka <b>Company Directory</b>. Kamu bisa menggeser atau memperbesar/memperkecil jendelanya biar bisa dilihat berdampingan!");
                break;
            case TutorialStep.ReleaseSafeEmail:
                PlayTypewriter("<b>Adrian Cole:</b>\nDi <b>Company Directory</b> tertulis logo dan domain resminya cocok! Kembali ke MailBox dan klik <b>Release</b> pada email aman tadi.");
                break;
            case TutorialStep.OpenWebsiteChecker:
                PlayTypewriter("<b>Adrian Cole:</b>\nCoba <b>salin link</b> mencurigakan tadi, lalu buka <b>Website Checker</b>!");
                break;
            case TutorialStep.CheckLinkInWebChecker:
                PlayTypewriter("<b>Adrian Cole:</b>\nSekarang <b>masukkan link</b> yang tadi ke kolom input dengan ctrl+v di <b>Website Checker</b> lalu tekan tombol <b>Check</b> untuk melihat apakah link-nya aman atau palsu!");
                break;
            case TutorialStep.OpenRules:
                PlayTypewriter("<b>Adrian Cole:</b>\nBagus! Sekarang coba buka <b>rules.txt</b> supaya kamu tahu ciri-ciri lengkap email phishing.");
                break;
            case TutorialStep.ExplainRulesAndMagnifier:
                PlayTypewriter("<b>Adrian Cole:</b>\nDi sini daftar aturannya. Kamu juga punya <b>Magnifying Glass</b> untuk mencocokkan logo atau teks pengirim di email dengan <b>rules.txt</b> agar bisa langsung tahu apakah itu phishing atau bukan—tapi ingat, alat ini <b>cuma bisa dipakai 3 kali sehari</b>! Klik <b>Lanjut</b>.");
                break;
            case TutorialStep.ExplainPhishSender:
                PlayTypewriter("<b>Adrian Cole:</b>\nRed flag <b>pertama</b>! Lihat alamat pengirimnya: <b>admin@b3stcentralbank.net</b>. Pakai angka <b>3</b> dan bukan domain resmi di <b>Company Directory</b>! Klik <b>Lanjut</b>.");
                break;
            case TutorialStep.ExplainPhishSubject:
                PlayTypewriter("<b>Adrian Cole:</b>\nRed flag <b>kedua</b>! Perhatikan judulnya ada kata <b>[URGENT]</b>. Email phishing sering memakai nada mendesak biar kamu panik dan tidak teliti. Klik <b>Lanjut</b>.");
                break;
            case TutorialStep.ExplainPhishLink:
                PlayTypewriter("<b>Adrian Cole:</b>\nRed flag <b>ketiga</b>! Link di bawah mengarah ke <b>bestcentralbank-verifikasi.xyz</b>—kelihatan mencurigakan banget! Ayo kita buktikan. Klik <b>Lanjut</b>.");
                break;
            case TutorialStep.ReportPhishEmail:
                PlayTypewriter("<b>Adrian Cole:</b>\nNahkan, linknya palus, sekarang kembali ke MailBox dan klik <b>Report</b> pada email palsu tadi!");
                break;
            case TutorialStep.Completed:
                PlayTypewriter("<b>Adrian Cole:</b>\nKeren, kamu sudah siap! Sekarang kerjaan sebenarnya dan story hari pertama dimulai. Semoga sukses!");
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

    private void PlayTypewriter(string fullText)
    {
        if (dialogText == null) return;

        if (typewriterCoroutine != null)
            StopCoroutine(typewriterCoroutine);

        typewriterCoroutine = StartCoroutine(TypewriterRoutine(dialogText, fullText));
    }

    private IEnumerator TypewriterRoutine(TextMeshProUGUI targetText, string fullText)
    {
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

        if (IsTutorialActive)
            highlightCoroutine = StartCoroutine(ShowHighlightAfterDelay());
    }

    private void HideAllHighlights()
    {
        if (pcHighlight != null) pcHighlight.SetActive(false);
        if (mailboxHighlight != null) mailboxHighlight.SetActive(false);
        if (companyDirHighlight != null) companyDirHighlight.SetActive(false);
        if (webCheckerHighlight != null) webCheckerHighlight.SetActive(false);
        if (webCheckerInputHighlight != null) webCheckerInputHighlight.SetActive(false);
        if (rulesHighlight != null) rulesHighlight.SetActive(false);
        if (releaseBtnHighlight != null) releaseBtnHighlight.SetActive(false);
        if (reportBtnHighlight != null) reportBtnHighlight.SetActive(false);

        if (phishSenderHighlight != null) phishSenderHighlight.SetActive(false);
        if (phishSubjectHighlight != null) phishSubjectHighlight.SetActive(false);
        if (phishLinkHighlight != null) phishLinkHighlight.SetActive(false);
    }

    private IEnumerator ShowHighlightAfterDelay()
    {
        yield return new WaitForSecondsRealtime(highlightDelay);

        if (pcHighlight != null) pcHighlight.SetActive(CurrentStep == TutorialStep.WelcomeAtOffice);
        if (mailboxHighlight != null) mailboxHighlight.SetActive(CurrentStep == TutorialStep.OpenMailbox);
        if (companyDirHighlight != null) companyDirHighlight.SetActive(CurrentStep == TutorialStep.InspectCompanyDir);
        if (webCheckerHighlight != null) webCheckerHighlight.SetActive(CurrentStep == TutorialStep.OpenWebsiteChecker);
        if (webCheckerInputHighlight != null) webCheckerInputHighlight.SetActive(CurrentStep == TutorialStep.CheckLinkInWebChecker);
        if (rulesHighlight != null) rulesHighlight.SetActive(CurrentStep == TutorialStep.OpenRules);
        if (releaseBtnHighlight != null) releaseBtnHighlight.SetActive(CurrentStep == TutorialStep.ReleaseSafeEmail);
        if (reportBtnHighlight != null) reportBtnHighlight.SetActive(CurrentStep == TutorialStep.ReportPhishEmail);

        if (phishSenderHighlight != null) phishSenderHighlight.SetActive(CurrentStep == TutorialStep.ExplainPhishSender);
        if (phishSubjectHighlight != null) phishSubjectHighlight.SetActive(CurrentStep == TutorialStep.ExplainPhishSubject);
        if (phishLinkHighlight != null)
            phishLinkHighlight.SetActive(
                CurrentStep == TutorialStep.ExplainPhishLink ||
                CurrentStep == TutorialStep.OpenWebsiteChecker
            );
    }

    private void FinishTutorialAndStartWork()
    {
        if (highlightCoroutine != null)
            StopCoroutine(highlightCoroutine);

        if (typewriterCoroutine != null)
            StopCoroutine(typewriterCoroutine);

        HideAllHighlights();

        if (dialogPanel != null)
        {
            CanvasGroup cg = dialogPanel.GetComponent<CanvasGroup>();
            if (cg != null)
                cg.DOFade(0f, 0.2f).SetUpdate(true);

            dialogPanel.transform.DOScale(Vector3.one * 0.85f, 0.2f)
                .SetEase(Ease.InBack)
                .SetUpdate(true)
                .OnComplete(() => dialogPanel.SetActive(false));
        }

        if (clockManager != null) clockManager.ResumeClock();
        if (inboxCoordinator != null)
        {
            inboxCoordinator.spawnCountdown = 5f;
        }
    }
}
