using System;
using UnityEngine;

public class DayClockManager : MonoBehaviour
{
    [Header("Clock Settings (07:00 = 420, 19:00 = 1140)")]
    public float realSecondsPerInGameHour = 15f;
    private float currentMinutes = 480f;
    private const float StartMinutes = 480f;
    private const float EndMinutes = 1020f;

    public bool IsRunning { get; private set; }
    public float CurrentMinutes => currentMinutes;
    public float NormalizedProgress => Mathf.Clamp01((currentMinutes - StartMinutes) / (EndMinutes - StartMinutes));

    public event Action<float> OnClockTick;
    public event Action OnWorkdayEnded;

    public void StartClock()
    {
        currentMinutes = StartMinutes;
        IsRunning = true;
        OnClockTick?.Invoke(currentMinutes);
    }

    public void StopClock()
    {
        IsRunning = false;
    }

    public void PauseClock()
    {
        IsRunning = false;
    }

    public void ResumeClock()
    {
        if (currentMinutes < EndMinutes)
        {
            IsRunning = true;
        }
    }

    private void Update()
    {
        if (!IsRunning) return;

        float minutesPerSecond = 60f / Mathf.Max(1f, realSecondsPerInGameHour);
        currentMinutes += Time.deltaTime * minutesPerSecond;

        OnClockTick?.Invoke(currentMinutes);

        if (currentMinutes >= EndMinutes)
        {
            currentMinutes = EndMinutes;
            IsRunning = false;
            OnWorkdayEnded?.Invoke();
        }
    }

    public static string FormatMinutes(float minutes)
    {
        int total = Mathf.FloorToInt(minutes);
        int hour = (total / 60) % 24;
        int minute = total % 60;
        return $"{hour:00}:{minute:00}";
    }
}
