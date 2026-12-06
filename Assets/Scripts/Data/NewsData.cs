using UnityEngine;

[CreateAssetMenu(fileName = "NewNewsData", menuName = "CatchThePhish/News Data")]
public class NewsData : ScriptableObject
{
    public string newsId;
    [Range(1, 5)] public int minDay = 1;
    public string headline;
    [TextArea(3,6)] public string description;
}
