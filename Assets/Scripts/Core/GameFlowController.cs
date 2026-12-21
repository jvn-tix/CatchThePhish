using System;
using UnityEngine;

public class GameFlowController : MonoBehaviour
{
    public static GameFlowController Instance { get; private set; }

    [Header("Sub-Systems")]
    public DayClockManager clockManager;
    public InboxCoordinator inboxCoordinator;
    public ValidationScorer scorer;
    public NotificationBannerUI notificationBanner;
    public TutorialManager tutorialManager;
    public MagnifyingGlass magnifyingGlass;

    [Header("End of Day UI")]
    public DesktopWindowUI desktopWindowUI;
    public GameObject jobReportPanel;
    public DayTransitionUI dayTransition;

    [Header("Day Progression")]
    public int currentDay = 1;
    public int maxDays = 3;
    [Range(0f, 1f)] public float requiredEndingAccuracy = 0.7f;

    private bool caughtAdrianFinalTrap = false;
    private bool isShiftRunning = false;

    public event Action<int> OnDayStarted;
    public event Action<string> OnEndingReached;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnEnable()
    {
        if (clockManager != null)
            clockManager.OnWorkdayEnded += HandleWorkdayEnded;
    }

    private void OnDisable()
    {
        if (clockManager != null)
            clockManager.OnWorkdayEnded -= HandleWorkdayEnded;
    }

    private void Start()
    {
        if (currentDay == 1)
        {
            if (dayTransition != null)
            {
                dayTransition.PlayTransition(
                    1,
                    onScreenBlack: () =>
                    {
                        if (desktopWindowUI != null)
                            desktopWindowUI.ReturnToOffice();
                        StartDay(1);
                    },
                    onComplete: () =>
                    {
                        if (tutorialManager != null)
                            tutorialManager.StartDay1Tutorial();
                    }
                );
            }
            else
            {
                StartDay(1);
                if (tutorialManager != null)
                    tutorialManager.StartDay1Tutorial();
            }
        }
    }

    // Dipanggil oleh DesktopWindowUI.OpenDesktopFromOffice()
    public void StartFromDesktop()
    {
        if (isShiftRunning) return;
        isShiftRunning = true;

        if (currentDay == 1 && tutorialManager != null && tutorialManager.IsTutorialActive)
        {
            clockManager?.PauseClock();
        }
        else
        {
            clockManager?.StartClock();
        }
    }

    public void StartDay(int day)
    {
        currentDay = Mathf.Clamp(day, 1, maxDays);
        isShiftRunning = false;

        if(desktopWindowUI != null)
            desktopWindowUI.CloseAllApps();

        if (jobReportPanel != null)
            jobReportPanel.SetActive(false);

        if(magnifyingGlass != null)
            magnifyingGlass.ResetDailyUses();

        scorer?.ResetDailyStats();

        if (inboxCoordinator != null)
            inboxCoordinator.PrepareNewDay(currentDay);

        clockManager?.PauseClock();

        OnDayStarted?.Invoke(currentDay);
    }

    public void SubmitMessageDecision(MessageInstance message, bool choseReport)
    {
        if (scorer == null) return;
        if (tutorialManager != null && tutorialManager.IsTutorialActive) return;

        bool isCorrect = scorer.Evaluate(message, choseReport);

        if (!isCorrect && notificationBanner != null)
        {
            string reason = message.isPhishing
                ? "Anda gagal melaporkan email phishing."
                : "Anda melaporkan email yang sah sebagai phishing.";

            Color errorRed = new Color(0.82f, 0.2f, 0.2f, 0.95f);
            notificationBanner.ShowNotification(reason, errorRed);
        }

        if (currentDay == maxDays && message != null && message.sourceData != null)
        {
            if (message.sourceData.isScriptedStoryMessage && message.isPhishing && choseReport)
            {
                caughtAdrianFinalTrap = true;
            }
        }
    }

    private void HandleWorkdayEnded()
    {
        if (desktopWindowUI != null)
            desktopWindowUI.ReturnToOffice();

        if (jobReportPanel != null)
            jobReportPanel.SetActive(true);
        else
            CompleteDayAndGoNext();
    }

    public void CompleteDayAndGoNext()
    {
        if (jobReportPanel != null)
            jobReportPanel.SetActive(false);

        if (currentDay >= maxDays)
        {
            float acc = scorer != null ? scorer.AccuracyRatio : 1f;

            if (acc >= requiredEndingAccuracy && caughtAdrianFinalTrap)
                OnEndingReached?.Invoke("Cybersecurity Hero: You exposed Adrian Cole's insider breach and protected NEXORA.");
            else
                OnEndingReached?.Invoke("Data Breach: Too many phishing threats bypassed security.");
            return;
        }

        int nextDay = currentDay + 1;

        if (dayTransition != null)
        {
            dayTransition.PlayTransition(
                nextDay,
                onScreenBlack: () =>
                {
                    if (desktopWindowUI != null)
                        desktopWindowUI.ReturnToOffice();
                    StartDay(nextDay);
                }
            );
        }
        else
        {
            StartDay(nextDay);
        }
    }

    public void RestartGame()
    {
        caughtAdrianFinalTrap = false;

        if (inboxCoordinator != null)
            inboxCoordinator.StartWorkday(1);
        else
            StartDay(1);
    }
}
