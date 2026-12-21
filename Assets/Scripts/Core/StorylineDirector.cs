using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class StoryBeat
{
    public string beatName;
    [Range(1, 3)] public int day = 1;
    [Range(0f, 1f)] public float dayProgressTrigger = 0.1f;

    [Header("Isi Salah Satu")]
    public StoryData popupToDeliver;   // Untuk popup karakter (Olivia, Adrian)
    public MessageData messageToDeliver;    // Khusus email MailBox (misal phishing terakhir Adrian di Day 3)

    [NonSerialized] public bool alreadyTriggered;
}

public class StorylineDirector : MonoBehaviour
{
    private float debugTimer = 0f;
    public List<StoryBeat> storyBeats = new List<StoryBeat>();

    public event Action<StoryData> OnStoryPopupTriggered;
    public event Action<MessageData> OnStoryMessageTriggered;

    private void Awake()
    {
        if (storyBeats.Count > 0 && storyBeats[0] != null)
        {
            Debug.Log($"Beat[0]: day={storyBeats[0].day}, trigger={storyBeats[0].dayProgressTrigger}, popup={storyBeats[0].popupToDeliver}, msg={storyBeats[0].messageToDeliver}");
        }

        foreach (var beat in storyBeats)
        {
            if (beat != null)
                beat.alreadyTriggered = false;
        }
    }

    public void PrepareDay(int day)
    {
        foreach (var beat in storyBeats)
        {
            if (beat != null)
            {
                beat.day = Mathf.Clamp(beat.day, 1, 3);
                beat.alreadyTriggered = false;
            }
        }
    }

    public void CheckProgress(int currentDay, float normalizedDayProgress)
    {
        debugTimer += Time.deltaTime;
        if (debugTimer > 2f)
        {
            debugTimer = 0f;
            Debug.Log($"StorylineDirector: Checking progress for day {currentDay} at normalized progress {normalizedDayProgress}");
        }

        foreach (var beat in storyBeats)
        {
            if (beat == null || beat.day != currentDay || beat.alreadyTriggered)
                continue;

            if (beat.popupToDeliver == null && beat.messageToDeliver == null)
            {
                Debug.LogWarning($"StorylineDirector: Story beat '{beat.beatName}' for day {currentDay} has no popup or message to deliver.");
                beat.alreadyTriggered = true;
                continue;
            }

            if (normalizedDayProgress >= beat.dayProgressTrigger)
            {
                Debug.Log($"StorylineDirector: Triggering story beat '{beat.beatName}' for day {currentDay} at progress {normalizedDayProgress}");
                beat.alreadyTriggered = true;

                if (beat.popupToDeliver != null)
                    OnStoryPopupTriggered?.Invoke(beat.popupToDeliver);

                if (beat.messageToDeliver != null)
                    OnStoryMessageTriggered?.Invoke(beat.messageToDeliver);
            }
        }
    }
}
