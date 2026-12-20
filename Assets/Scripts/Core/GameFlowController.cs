using System;
using UnityEngine;

public class GameFlowController : MonoBehaviour
{
    public static GameFlowController Instance { get; private set; }

    [Header("Sub-Systems")]
    public DayClockManager clockManager;
    public InboxCoordinator inboxCoordinator;
    public ValidationScorer scorer;
    public EconomyAndExpensesManager economyManager;
    public NotificationBannerUI notificationBanner;
    public TutorialManager tutorialManager;

    [Header("End of Day UI")]
    public GameObject jobReportPanel;

    [Header("Day Progression")]
    public int currentDay = 1;
    public int maxDays = 5;
    [Range(0f, 1f)] public float requiredEndingAccuracy = 0.7f;

    private bool caughtAdrianFinalTrap = false;
    private bool hasStartedFirstDay = false;

    public event Action<int> OnDayStarted;
    public event Action<string> OnGameOver;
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
        if (economyManager != null)
            economyManager.OnTwoConsecutiveUnpaidDays += HandleFiredByExpenses;

        if (clockManager != null)
            clockManager.OnWorkdayEnded += HandleWorkdayEnded;
    }

    private void OnDisable()
    {
        if (economyManager != null)
            economyManager.OnTwoConsecutiveUnpaidDays -= HandleFiredByExpenses;

        if (clockManager != null)
            clockManager.OnWorkdayEnded -= HandleWorkdayEnded;
    }

    private void Start()
    {
        if (currentDay == 1 && tutorialManager != null)
        {
            tutorialManager.StartDay1Tutorial();
        }
    }


    public void StartFromDesktop()
    {
        if (hasStartedFirstDay) return;
        hasStartedFirstDay = true;

        StartDay(1);
    }

    // Dipanggil oleh InboxCoordinator.StartWorkday(day)
    public void StartDay(int day)
    {
        currentDay = Mathf.Clamp(day, 1, maxDays);
        if (jobReportPanel != null) jobReportPanel.SetActive(false);

        scorer?.ResetDailyStats();
        economyManager?.ResetDailyModifiers();

        if (inboxCoordinator != null)
            inboxCoordinator.PrepareNewDay(currentDay);

        if (tutorialManager != null && tutorialManager.IsTutorialActive)
        {
            clockManager?.PauseClock();
        }
        else
        {
            clockManager?.StartClock();
        }

        OnDayStarted?.Invoke(currentDay);
    }

    public void SubmitMessageDecision(MessageInstance message, bool choseReport)
    {
        if (scorer == null || economyManager == null) return;
        if (tutorialManager != null && tutorialManager.IsTutorialActive) return;

        bool isCorrect = scorer.Evaluate(message, choseReport);
        economyManager.RecordDecisionOutcome(isCorrect);

        if(!isCorrect && notificationBanner != null)
        {
            string reason = message.isPhishing ? "Anda gagal melaporkan email phishing." : "Anda melaporkan email yang sah sebagai phishing.";
            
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
        if (jobReportPanel != null)
            jobReportPanel.SetActive(true);
        else
            CompleteDayAndGoNext();
    }

    public void CompleteDayAndGoNext()
    {
        economyManager?.ReceivePaycheck();

        if (currentDay >= maxDays)
        {
            float acc = scorer != null ? scorer.AccuracyRatio : 1f;
            bool survivedExpenses = economyManager == null || economyManager.consecutiveUnpaidDays < 2;

            if (acc >= requiredEndingAccuracy && survivedExpenses && caughtAdrianFinalTrap)
                OnEndingReached?.Invoke("Cybersecurity Hero: You exposed Adrian Cole's insider breach and protected NEXORA.");
            else
                OnEndingReached?.Invoke("Data Breach: Too many phishing threats bypassed security.");
            return;
        }

        StartDay(currentDay + 1);
    }

    private void HandleFiredByExpenses()
    {
        clockManager?.StopClock();
        OnGameOver?.Invoke("You're Fired: Failed to pay living expenses for two consecutive days.");
    }

    public void RestartGame()
    {
        caughtAdrianFinalTrap = false;
        economyManager?.ResetEconomyForNewRun();

        if (inboxCoordinator != null)
            inboxCoordinator.StartWorkday(1);
        else
            StartDay(1);
    }
}
