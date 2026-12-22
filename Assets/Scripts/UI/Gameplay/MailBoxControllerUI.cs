using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MailBoxControllerUI : MonoBehaviour
{
    public enum MailTabType { ReviewQueue, Quarantine, Released }

    public InboxCoordinator coordinator;

    [Header("List & Tabs")]
    public Transform listContainer;
    public MessageListItemUI rowPrefab;
    public TextMeshProUGUI reviewQueueCountText;

    [Header("Reading Pane")]
    public Image senderLogoImage;
    public TextMeshProUGUI senderText;
    public TextMeshProUGUI subjectText;
    public TextMeshProUGUI bodyText;
    public CopyableLink copyableLink;
    public Button reportButton;
    public Button releaseButton;
    public NotificationBannerUI notificationUI;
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

        if (notificationUI != null)
        {
            notificationUI.ShowNotification($"Email baru dari {msg.senderDisplayName}");
        }
    }

    public void SetTab(int tabIndex)
    {
        activeTab = (MailTabType)tabIndex;
        RefreshList();
    }

    private void Decide(bool choseReport)
    {
        if (currentMessage == null || currentMessage.isProcessed || coordinator == null) return;

        TutorialManager tutorial = FindAnyObjectByType<TutorialManager>();
        if(tutorial != null && tutorial.IsTutorialActive)
        {
            if(tutorial.CurrentStep == TutorialManager.TutorialStep.ReleaseSafeEmail)
            {
                if(choseReport || currentMessage.isPhishing)
                {
                    if(notificationUI != null)
                    {
                        notificationUI.ShowNotification("Ikuti instruksi tutorial");
                    }
                    return;
                }
            }
            else if (tutorial.CurrentStep == TutorialManager.TutorialStep.ReportPhishEmail)
            {
                if (!choseReport || !currentMessage.isPhishing)
                {
                    if (notificationUI != null)
                        notificationUI.ShowNotification("Ikuti instruksi tutorial");
                    return;
                }
            }
            else
            {
                // Di luar step Release/Report (misal masih baca rules / cek link), cegah keputusan dulu
                if (notificationUI != null)
                    notificationUI.ShowNotification("Selesaikan instruksi tutorial terlebih dahulu.");
                return;
            }
        }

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

        if (senderLogoImage != null)
        {
            if (msg.senderLogo != null)
            {
                senderLogoImage.sprite = msg.senderLogo;
                senderLogoImage.gameObject.SetActive(msg.senderLogo != null);
            }
        }

        if (senderText != null) senderText.text = $"{msg.senderDisplayName} <{msg.senderAddressOrNumber}>";
        if (subjectText != null) subjectText.text = string.IsNullOrEmpty(msg.subject) ? "(No Subject)" : msg.subject;
        if (bodyText != null) bodyText.text = msg.bodyText;
        if (copyableLink != null) copyableLink.SetLinkData(msg.displayedLinkText);
        
        bool interactable = !msg.isProcessed;
        if (reportButton != null) reportButton.interactable = interactable;
        if (releaseButton != null) releaseButton.interactable = interactable;
    }

    private void ClearReader()
    {
        if (senderText != null) senderText.text = "";
        if(senderLogoImage != null) senderLogoImage.gameObject.SetActive(false);
        if (subjectText != null) subjectText.text = "";
        if (bodyText != null) bodyText.text = "";
        if (copyableLink != null) copyableLink.SetLinkData("");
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
    public MessageInstance CurrentMessage => currentMessage;
    public bool HasPendingMessages => reviewQueue.Count > 0;
}