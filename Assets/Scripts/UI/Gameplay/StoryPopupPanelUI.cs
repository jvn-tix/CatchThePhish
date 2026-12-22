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

    private bool isInitialized = false;

    private void Awake()
    {
        if (panelRoot == null) panelRoot = gameObject;

        if (closeButton != null)
        {
            closeButton.onClick.RemoveListener(ClosePanel);
            closeButton.onClick.AddListener(ClosePanel);
        }

        // Hanya sembunyikan saat awal game jika ShowStoryMessage belum sempat dipanggil
        if (!isInitialized)
        {
            panelRoot.SetActive(false);
        }
    }

    public void ShowStoryMessage(MessageData data)
    {
        if (data == null)
        {
            Debug.LogWarning("[StoryPopup] MessageData yang dikirim NULL!");
            return;
        }

        isInitialized = true;
        if (panelRoot == null) panelRoot = gameObject;

        // Pastikan GameObject tempat script ini berada juga aktif
        if (!gameObject.activeSelf)
            gameObject.SetActive(true);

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
        panelRoot.transform.SetAsLastSibling();
        Debug.Log($"[StoryPopup] Menampilkan story: {data.subject}");
    }

    public void ClosePanel()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }
}
