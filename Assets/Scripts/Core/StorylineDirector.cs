using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class StoryBeat
{
    public string beatName;
    [Range(1, 5)] public int day = 1;
    [Range(0f, 1f)] public float dayProgressTrigger = 0.1f;
    public MessageData messageToDeliver;
    [NonSerialized] public bool alreadyTriggered;
}

public class StorylineDirector : MonoBehaviour
{
    private float debugTimer = 0f;
    public List<StoryBeat> storyBeats = new List<StoryBeat>();
    public event Action<MessageData> OnStoryMessageTriggered;

    private void Awake()
    {
        Debug.Log($"Beat[0]: day={storyBeats[0].day}, trigger={storyBeats[0].dayProgressTrigger}, msg={storyBeats[0].messageToDeliver}");
        foreach (var beat in storyBeats)
            beat.alreadyTriggered = false;
    }


    public void PrepareDay(int day)
    {
        foreach (var beat in storyBeats)
        {
            if (beat != null)
            {
                beat.day = Mathf.Clamp(beat.day, 1, 5);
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
            Debug.Log("StorylineDirector: Checking progress for day " + currentDay + " at normalized progress " + normalizedDayProgress);
        }
        foreach (var beat in storyBeats)
        {
            if (beat.day == currentDay && !beat.alreadyTriggered)
            {
                if (beat.messageToDeliver == null)
                {
                    Debug.LogWarning($"StorylineDirector: Story beat '{beat.beatName}' for day {currentDay} has no message to deliver.");
                    beat.alreadyTriggered = true;
                    continue;
                }
                if (normalizedDayProgress >= beat.dayProgressTrigger)
                {
                    Debug.Log($"StorylineDirector: Triggering story beat '{beat.beatName}' for day {currentDay} at progress {normalizedDayProgress}");
                    beat.alreadyTriggered = true;
                    OnStoryMessageTriggered?.Invoke(beat.messageToDeliver);
                }
            }
        }
    }
}