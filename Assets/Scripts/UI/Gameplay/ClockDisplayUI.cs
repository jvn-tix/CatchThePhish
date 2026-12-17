using TMPro;
using UnityEngine;

public class ClockDisplayUI : MonoBehaviour
{
    public DayClockManager clockManager;
    public TextMeshProUGUI clockText;
    public TextMeshProUGUI dayText; // Opsional jika mau tampilkan "Day 1"

    private void OnEnable()
    {
        if (clockManager != null)
            clockManager.OnClockTick += UpdateClockText;

        if (GameFlowController.Instance != null)
            GameFlowController.Instance.OnDayStarted += UpdateDayText;
    }

    private void OnDisable()
    {
        if (clockManager != null)
            clockManager.OnClockTick -= UpdateClockText;

        if (GameFlowController.Instance != null)
            GameFlowController.Instance.OnDayStarted -= UpdateDayText;
    }

    private void Start()
    {
        if (clockManager != null)
            UpdateClockText(clockManager.CurrentMinutes);

        if (GameFlowController.Instance != null)
            UpdateDayText(GameFlowController.Instance.currentDay);
    }

    private void UpdateClockText(float currentMinutes)
    {
        if (clockText != null)
        {
            clockText.text = DayClockManager.FormatMinutes(currentMinutes);
        }
    }

    private void UpdateDayText(int day)
    {
        if (dayText != null)
        {
            dayText.text = $"Day {day}";
        }
    }
}
