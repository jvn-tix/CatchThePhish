using UnityEngine;

public enum StoryTriggerPhase
{
    Early,  // Pagi / awal hari
    Mid,    // Pertengahan shift
    Late,   // Akhir hari / setelah shift
    Ending  // Layar ending
}

[CreateAssetMenu(fileName = "NewStoryPopup", menuName = "CatchThePhish/Story Data")]
public class StoryData : ScriptableObject
{
    public string storyId;

    [Range(1, 3)]
    public int dayNumber = 1;
    public StoryTriggerPhase triggerPhase = StoryTriggerPhase.Mid;

    [Header("Speaker / Header")]
    public string speakerName;      // Contoh: "Unknown Sender", "Adrian Cole", "Daily News"
    public string title;            // Contoh: "A Small Warning"


    [Header("Content")]
    [TextArea(3, 8)]
    public string bodyText;
}
