using UnityEngine;

public class InboxCoordinator : MonoBehaviour
{
    [Header("System References")]
    public GameFlowController flowController;
    public InboxMessageGenerator messageGenerator;
    public StorylineDirector storylineDirector;

    [Header("UI References")]
    public MailBoxControllerUI mailBoxUI;
    public TextLineControllerUI textLineUI;
    public NotificationBannerUI notificationUI;

    [Header("Spawn Settings")]
    public float randomSpawnIntervalSeconds = 16f;
    private float spawnCountdown;

    private DayClockManager clock => flowController != null ? flowController.clockManager : null;

    private System.Collections.IEnumerator Start()
    {
        yield return null; // Tunggu 1 frame agar semua Awake/OnEnable selesai
        StartWorkday(1);
    }

    private void OnEnable()
    {
        if (storylineDirector != null)
        {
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

    public void StartWorkday(int day)
    {
        if (mailBoxUI != null) mailBoxUI.ClearAll();
        if (textLineUI != null) textLineUI.ClearAll();

        spawnCountdown = 3f;
        if (storylineDirector != null) storylineDirector.PrepareDay(day);
        if (flowController != null) flowController.StartDay(day);
    }

    private void Update()
    {
        if (flowController == null || clock == null || !clock.IsRunning) return;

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
        string clockLabel = clock != null
            ? DayClockManager.FormatMinutes(clock.CurrentMinutes)
            : "07:00";
        DeliverMessage(new MessageInstance(data, clockLabel));
    }

    public void DeliverMessage(MessageInstance msg)
    {
        Debug.Log($"InboxCoordinator: Delivering message {msg.instanceId} from {msg.senderDisplayName} ({msg.channel})");
        if (msg == null) return;

        if (msg.channel == MessageChannel.MailBox && mailBoxUI != null)
        {
            mailBoxUI.ReceiveMessage(msg);
        }
        else if (msg.channel == MessageChannel.TextLine && textLineUI != null)
        {
            textLineUI.ReceiveMessage(msg);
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

        flowController.SubmitMessageDecision(msg, choseReport);

        if (msg.channel == MessageChannel.MailBox && mailBoxUI != null)
        {
            mailBoxUI.MoveProcessedMessage(msg, choseReport);
        }
        else if (msg.channel == MessageChannel.TextLine && textLineUI != null)
        {
            textLineUI.UpdateProcessedSms(msg, choseReport);
        }
    }
}