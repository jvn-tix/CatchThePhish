using System.Collections.Generic;
using UnityEngine;

public class InboxMessageGenerator : MonoBehaviour
{
    public List<MessageData> safeMessagePool = new List<MessageData>();
    public List<MessageData> phishingMessagePool = new List<MessageData>();
    public List<CompanyEntry> directoryEntries = new List<CompanyEntry>();

    [Range(0f, 1f)]
    public float[] phishingProbabilityByDay = { 0.35f, 0.45f, 0.55f, 0.65f, 0.75f };

    public MessageInstance GenerateMessage(int currentDay, string currentTimeString)
    {
        int dayIndex = Mathf.Clamp(currentDay - 1, 0, phishingProbabilityByDay.Length - 1);
        bool shouldGeneratePhishing = Random.value < phishingProbabilityByDay[dayIndex];

        List<MessageData> sourcePool = shouldGeneratePhishing ? phishingMessagePool : safeMessagePool;
        List<MessageData> eligible = new List<MessageData>();

        foreach (var msg in sourcePool)
        {
            if (msg != null && !msg.isScriptedStoryMessage && currentDay >= msg.minDay && currentDay <= msg.maxDay)
            {
                eligible.Add(msg);
            }
        }

        if (eligible.Count == 0)
        {
            foreach (var msg in sourcePool)
            {
                if (msg != null && !msg.isScriptedStoryMessage) eligible.Add(msg);
            }
        }

        if (eligible.Count == 0) return null;

        MessageData selected = eligible[Random.Range(0, eligible.Count)];
        MessageInstance instance = new MessageInstance(selected, currentTimeString);

        // Nilai cadangan otomatis jika template phishing tidak mengisi URL/lampiran secara manual
        if (instance.isPhishing && instance.redFlags.Contains(RedFlagType.FakeLink) && string.IsNullOrEmpty(instance.actualUrl))
        {
            CompanyEntry sample = directoryEntries.Count > 0 ? directoryEntries[Random.Range(0, directoryEntries.Count)] : null;
            string domainBase = (sample != null && !string.IsNullOrEmpty(sample.officialDomain))
                ? sample.officialDomain.Replace(".example", "-verify.example")
                : "nexora-security-check.example";
            instance.actualUrl = $"https://{domainBase}/login";
        }

        if (instance.isPhishing && instance.redFlags.Contains(RedFlagType.SuspiciousAttachment) && string.IsNullOrEmpty(instance.attachmentFileName))
        {
            instance.attachmentFileName = "urgent_invoice.pdf.exe";
            instance.attachmentIsMalicious = true;
        }

        return instance;
    }
}