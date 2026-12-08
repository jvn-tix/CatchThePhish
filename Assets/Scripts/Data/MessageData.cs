using System;
using System.Collections.Generic;
using UnityEngine;

public enum MessageChannel
{
    MailBox
}

public enum EmailTag
{
    STMT,
    ALERT,
    TXN,
    MAINT,
    TIPS,
    SALARY,
    TMT
}

[CreateAssetMenu(fileName = "NewMessageData", menuName = "CatchThePhish/Message Data")]
public class MessageData : ScriptableObject
{
    public string messageId;
    public MessageChannel channel = MessageChannel.MailBox;
    public CompanyEntry company;
    public EmailTag tag;

    [Range(1, 5)] public int minDay = 1;
    [Range(1, 5)] public int maxDay = 5;

    [Header("Header & Sender")]
    public string senderDisplayName;
    public string senderAddressOrNumber;
    public string subject;

    [Header("Content & Link")]
    [TextArea(4, 10)] public string bodyText;
    public string displayedLinkText;


    [Header("Phishing & Story")]
    public bool isPhishing;
    public List<RedFlagType> redFlags = new List<RedFlagType>();
    public bool isScriptedStoryMessage;
}

[Serializable]
public class MessageInstance
{
    public string instanceId;
    public MessageData sourceData;
    public MessageChannel channel;
    public string senderDisplayName;
    public string senderAddressOrNumber;
    public string subject;
    public string bodyText;
    public string displayedLinkText;
    public bool isPhishing;
    public List<RedFlagType> redFlags;
    public string timestampText;
    public Sprite senderLogo;

    public bool isProcessed;
    public bool wasReported; // true = Report (Quarantine), false = Release

    public MessageInstance(MessageData data, string timeString)
    {
        instanceId = Guid.NewGuid().ToString();
        sourceData = data;
        senderLogo = (data.company != null && data.company.officialLogo != null) ? data.company.officialLogo : null;
        channel = data.channel;
        senderDisplayName = data.senderDisplayName;
        senderAddressOrNumber = data.senderAddressOrNumber;
        subject = data.subject;
        
        string rawBody = data.bodyText ?? "";
        bodyText = rawBody.Replace("{PlayerFullName}", "Nexora").Replace("{Date}", DateTime.Now.ToString("dd MMM yyyy"));

        displayedLinkText = data.displayedLinkText;
        isPhishing = data.isPhishing;
        redFlags = data.redFlags != null ? new List<RedFlagType>(data.redFlags) : new List<RedFlagType>();
        timestampText = timeString;
        isProcessed = false;
        wasReported = false;
    }
}