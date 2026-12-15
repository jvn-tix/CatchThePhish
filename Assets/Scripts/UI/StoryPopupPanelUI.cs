using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StoryPopupPanelUI : MonoBehaviour
{
    [Header("Panel & Text References")]
    public GameObject panelRoot;
    public TMP_Text senderText;
    public TMP_Text subjectText;
    public TMP_Text bodyText;
    public Button closeButton;
    private void Awake()
    {
        if (panelRoot == null) panelRoot = gameObject;

        if (closeButton != null)
        {
            closeButton.onClick.RemoveListener(ClosePanel);
            closeButton.onClick.AddListener(ClosePanel);
        }

        panelRoot.SetActive(false);
    }

    public void ShowStoryMessage(MessageData data)
    {
        if (data == null) return;

        if (senderText != null)
        {
            bool hasSender = !string.IsNullOrEmpty(data.senderDisplayName);
            senderText.gameObject.SetActive(hasSender);
            senderText.text = data.senderDisplayName;
        }

        if (subjectText != null)
            subjectText.text = data.subject;

        if (bodyText != null)
            bodyText.text = data.bodyText;

        panelRoot.SetActive(true);
        panelRoot.transform.SetAsLastSibling(); // Pastikan tampil paling depan di Canvas
    }

    public void ClosePanel()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }
}
