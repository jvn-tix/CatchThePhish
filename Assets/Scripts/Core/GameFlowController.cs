using System;
using UnityEngine;

public class GameFlowController : MonoBehaviour
{
    public static GameFlowController Instance { get; private set; }

    [Header("Sub-Systems")]
    public DayClockManager clockManager;
    public ValidationScorer scorer;
    public EconomyAndExpensesManager economyManager;

    [Header("Day Progression")]
    public int currentDay = 1;
    public int maxDays = 5;
    [Range(0f, 1f)] public float requiredEndingAccuracy = 0.7f;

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
    }

    private void OnDisable()
    {
        if (economyManager != null)
            economyManager.OnTwoConsecutiveUnpaidDays -= HandleFiredByExpenses;
    }

    public void StartDay(int day)
    {
        currentDay = Mathf.Clamp(day, 1, maxDays);
        scorer?.ResetDailyStats();
        economyManager?.ResetDailyModifiers();
        clockManager?.StartClock();
        OnDayStarted?.Invoke(currentDay);
    }

    public void SubmitMessageDecision(MessageInstance message, bool choseReport)
    {
        if (scorer == null || economyManager == null) return;
        bool isCorrect = scorer.Evaluate(message, choseReport);
        economyManager.RecordDecisionOutcome(isCorrect);
    }

    public void CompleteDayAndGoNext()
    {
        economyManager?.ReceivePaycheck();

        if (currentDay >= maxDays)
        {
            float acc = scorer != null ? scorer.AccuracyRatio : 1f;
            bool survivedExpenses = economyManager == null || economyManager.consecutiveUnpaidDays < 2;

            if (acc >= requiredEndingAccuracy && survivedExpenses)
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
        economyManager?.ResetEconomyForNewRun();
        StartDay(1);
    }
}