using TMPro;
using UnityEngine;

public class RulebookUI : MonoBehaviour
{
    public TextMeshProUGUI ruleContentText;
    public string resourceFileName = "Rule"; // Membaca Assets/Resources/Rule.txt

    private void Awake()
    {
        TextAsset ruleFile = Resources.Load<TextAsset>(resourceFileName);
        if (ruleFile != null && ruleContentText != null)
        {
            ruleContentText.text = ruleFile.text;
        }
    }
}