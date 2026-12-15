using UnityEngine;

public class InboxCoordinator : MonoBehaviour
{
    [Header("System References")]
    public GameFlowController flowController;
    public InboxMessageGenerator messageGenerator;
    public StorylineDirector storylineDirector;

    [Header("UI References")]
    public MailBoxControllerUI mailBoxUI;
    public StoryPopupPanelUI storyPopupUI;
    public NotificationBannerUI notificationUI;

    [Header("Spawn Settings")]
    public float randomSpawnIntervalSeconds = 16f;
    private float spawnCountdown;

    private bool isOvertimeStopped = false;

    private void Awake()
    {
        if (storylineDirector == null)
            storylineDirector = GetComponent<StorylineDirector>();
    }

    private void OnEnable()
    {
        if (storylineDirector != null)
        {
            storylineDirector.OnStoryMessageTriggered -= HandleStoryMessageTriggered;
            storylineDirector.OnStoryMessageTriggered += HandleStoryMessageTriggered;
        }
    }

    private void OnDisable()
    {
        if (storylineDirector != null)
        {
            storylineDirector.OnStoryMessageTriggered -= HandleStoryMessageTriggered;
        }
    }

    public void ResetForNewDay()
    {
        isOvertimeStopped = false;
    }

    public void StopOvertime()
    {
        isOvertimeStopped = true;
    }

    public void PrepareNewDay(int day)
    {
        Debug.Log("InboxCoordinator: Preparing new day " + day);
        if (mailBoxUI != null) mailBoxUI.ClearAll();
        spawnCountdown = 8f;
        if (storylineDirector != null) storylineDirector.PrepareDay(day);
        else Debug.LogWarning("InboxCoordinator: StorylineDirector reference is missing, cannot prepare day " + day);

        ResetForNewDay();
    }

    public void StartWorkday(int day)
    {
        if(flowController != null)
        {
            flowController.StartDay(day);
        }
        else
        {
            PrepareNewDay(day);
        }
    }

    private void Update()
    {
        if (flowController == null || clock == null || !clock.IsRunning || isOvertimeStopped) return;

        if (storylineDirector != null)
        {
            storylineDirector.CheckProgress(flowController.currentDay, clock.NormalizedProgress);
        }

        spawnCountdown -= Time.deltaTime;
        if (spawnCountdown <= 0f)
        {
            spawnCountdown = randomSpawnIntervalSeconds;
            string clockLabel = DayClockManager.FormatMinutes(clock.CurrentMinutes);
            MessageInstance generated = messageGenerator.GenerateMessage(flowController.currentDay, clockLabel);
            if (generated != null)
            {
                DeliverMessage(generated);
            }
        }
    }

    private void HandleStoryMessageTriggered(MessageData data)
    {
        if (data == null) return;

        if (storyPopupUI != null)
        {
            storyPopupUI.ShowStoryMessage(data);
        }
        else
        {
            Debug.LogWarning("InboxCoordinator: storyPopupUI belum di-assign di Inspector!");
        }
    }

    public void DeliverMessage(MessageInstance msg)
    {
        Debug.Log($"InboxCoordinator: Delivering message {msg.instanceId} from {msg.senderDisplayName} ({msg.channel})");
        if (msg == null) return;

        if (msg.channel == MessageChannel.MailBox && mailBoxUI != null)
        {
            mailBoxUI.ReceiveMessage(msg);
        }

        if (notificationUI != null)
        {
            string kind = msg.channel == MessageChannel.MailBox ? "Email Masuk" : "SMS Masuk";
            string detail = !string.IsNullOrEmpty(msg.subject) ? msg.subject : msg.senderDisplayName;
            notificationUI.ShowNotification($"{kind}: {detail}");
        }
    }

    public void ProcessDecision(MessageInstance msg, bool choseReport)
    {
        if (msg == null || msg.isProcessed || flowController == null) return;
        msg.isProcessed = true; // [DITAMBAHKAN] Cegah klik ganda

        if (msg.channel == MessageChannel.MailBox && mailBoxUI != null)
        {
            mailBoxUI.MoveProcessedMessage(msg, choseReport);
        }

        flowController.SubmitMessageDecision(msg, choseReport);
    }

    public bool HasUnresolvedMessages => mailBoxUI != null && mailBoxUI.HasPendingMessages;
    private DayClockManager clock => flowController != null ? flowController.clockManager : null;
}
