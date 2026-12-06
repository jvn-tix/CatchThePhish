using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MailBoxControllerUI : MonoBehaviour
{
    public enum MailTabType { ReviewQueue, Quarantine, Released }

    public InboxCoordinator coordinator;
    public WebsiteChecker websiteChecker;
    public FileChecker fileChecker;

    [Header("List & Tabs")]
    public Transform listContainer;
    public MessageListItemUI rowPrefab;
    public TextMeshProUGUI reviewQueueCountText;

    [Header("Reading Pane")]
    public TextMeshProUGUI senderText;
    public TextMeshProUGUI subjectText;
    public TextMeshProUGUI timestampText;
    public TextMeshProUGUI bodyText;
    public TextMeshProUGUI linkText;
    public TextMeshProUGUI attachmentText;
    public Button reportButton;
    public Button releaseButton;
    private readonly List<MessageInstance> reviewQueue = new List<MessageInstance>();
    private readonly List<MessageInstance> quarantineList = new List<MessageInstance>();
    private readonly List<MessageInstance> releasedList = new List<MessageInstance>();

    private MailTabType activeTab = MailTabType.ReviewQueue;
    private MessageInstance currentMessage;

    private void Awake()
    {
        if (reportButton != null) reportButton.onClick.AddListener(() => Decide(true));
        if (releaseButton != null) releaseButton.onClick.AddListener(() => Decide(false));
    }
    private void OnEnable()
    {
        RefreshList();
    }

    public void ClearAll()
    {
        reviewQueue.Clear();
        quarantineList.Clear();
        releasedList.Clear();
        currentMessage = null;
        ClearReader();
        RefreshList();
    }

    public void ReceiveMessage(MessageInstance msg)
    {
        reviewQueue.Insert(0, msg);
        if (currentMessage == null && activeTab == MailTabType.ReviewQueue)
        {
            SelectMessage(msg);
        }
        RefreshList();
    }

    public void SetTab(int tabIndex)
    {
        activeTab = (MailTabType)tabIndex;
        RefreshList();
    }

    private void Decide(bool choseReport)
    {
        if (currentMessage == null || currentMessage.isProcessed || coordinator == null) return;
        coordinator.ProcessDecision(currentMessage, choseReport);
    }

    public void MoveProcessedMessage(MessageInstance msg, bool reported)
    {
        reviewQueue.Remove(msg);
        if (reported) quarantineList.Insert(0, msg);
        else releasedList.Insert(0, msg);

        if (currentMessage == msg)
        {
            currentMessage = reviewQueue.Count > 0 ? reviewQueue[0] : null;
            if (currentMessage != null) SelectMessage(currentMessage);
            else ClearReader();
        }
        RefreshList();
    }

    public void SelectMessage(MessageInstance msg)
    {
        currentMessage = msg;
        if (msg == null)
        {
            ClearReader();
            return;
        }

        if (senderText != null) senderText.text = $"{msg.senderDisplayName} <{msg.senderAddressOrNumber}>";
        if (subjectText != null) subjectText.text = string.IsNullOrEmpty(msg.subject) ? "(No Subject)" : msg.subject;
        if (timestampText != null) timestampText.text = msg.timestampText;
        if (bodyText != null) bodyText.text = msg.bodyText;
        if (linkText != null) linkText.text = string.IsNullOrEmpty(msg.displayedLinkText) ? "No Link" : msg.displayedLinkText;
        if (attachmentText != null) attachmentText.text = string.IsNullOrEmpty(msg.attachmentFileName) ? "No Attachment" : $"Attachment: {msg.attachmentFileName}";

        bool interactable = !msg.isProcessed;
        if (reportButton != null) reportButton.interactable = interactable;
        if (releaseButton != null) releaseButton.interactable = interactable;

        if (fileChecker != null)
        {
            fileChecker.StageFile(msg.attachmentFileName, msg.attachmentIsMalicious);
        }
    }

    private void ClearReader()
    {
        if (senderText != null) senderText.text = "";
        if (subjectText != null) subjectText.text = "";
        if (timestampText != null) timestampText.text = "";
        if (bodyText != null) bodyText.text = "Pilih email untuk diperiksa.";
        if (linkText != null) linkText.text = "";
        if (attachmentText != null) attachmentText.text = "";
        if (reportButton != null) reportButton.interactable = false;
        if (releaseButton != null) releaseButton.interactable = false;
    }

    private void RefreshList()
    {
        if (reviewQueueCountText != null) reviewQueueCountText.text = reviewQueue.Count.ToString();
        if (listContainer == null || rowPrefab == null) return;

        foreach (Transform child in listContainer)
        {
            Destroy(child.gameObject);
        }

        List<MessageInstance> list = activeTab switch
        {
            MailTabType.Quarantine => quarantineList,
            MailTabType.Released => releasedList,
            _ => reviewQueue
        };

        foreach (var item in list)
        {
            MessageListItemUI row = Instantiate(rowPrefab, listContainer);
            row.Setup(item, () => SelectMessage(item));
        }
    }
}