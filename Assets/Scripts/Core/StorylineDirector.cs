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
    [HideInInspector] public bool alreadyTriggered;
}

public class StorylineDirector : MonoBehaviour
{
    public List<StoryBeat> storyBeats = new List<StoryBeat>();
    public event Action<MessageData> OnStoryMessageTriggered;

    public void PrepareDay(int day)
    {
        foreach (var beat in storyBeats)
        {
            if (beat.day == day)
            {
                beat.alreadyTriggered = false;
            }
        }
    }

    public void CheckProgress(int currentDay, float normalizedDayProgress)
    {
        foreach (var beat in storyBeats)
        {
            if (beat.day == currentDay && !beat.alreadyTriggered && beat.messageToDeliver != null)
            {
                if (normalizedDayProgress >= beat.dayProgressTrigger)
                {
                    beat.alreadyTriggered = true;
                    OnStoryMessageTriggered?.Invoke(beat.messageToDeliver);
                }
            }
        }
    }
}