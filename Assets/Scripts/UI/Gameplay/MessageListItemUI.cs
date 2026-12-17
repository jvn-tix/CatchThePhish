using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MessageListItemUI : MonoBehaviour
{
    public TextMeshProUGUI senderLabel;
    public TextMeshProUGUI previewLabel;
    public TextMeshProUGUI timeLabel;
    public Button selectButton;

    public void Setup(MessageInstance msg, Action onSelected)
    {
        if (senderLabel != null) senderLabel.text = msg.senderDisplayName;
        if (previewLabel != null)
        {
            previewLabel.text = !string.IsNullOrEmpty(msg.subject) ? msg.subject : msg.bodyText;
        }
        if (timeLabel != null) timeLabel.text = msg.timestampText;

        if (selectButton != null)
        {
            selectButton.onClick.RemoveAllListeners();
            selectButton.onClick.AddListener(() => {
                Debug.Log("klik masuk" + msg.subject);
                onSelected?.Invoke();
                });
            
        }
    }
}