using System;
using System.Collections.Generic;
using UnityEngine;

public enum MessageChannel
{
    MailBox,
    TextLine
}

[CreateAssetMenu(fileName = "NewMessageData", menuName = "CatchThePhish/Message Data")]
public class MessageData : ScriptableObject
{
    public string messageId;
    public MessageChannel channel = MessageChannel.MailBox;

    [Range(1, 5)] public int minDay = 1;
    [Range(1, 5)] public int maxDay = 5;

    [Header("Header & Sender")]
    public string senderDisplayName;
    public string senderAddressOrNumber;
    public string subject;
    public string claimedCompanyOrDepartment;

    [Header("Content, Link & Attachment")]
    [TextArea(4, 10)] public string bodyText;
    public string displayedLinkText;
    public string actualUrl;
    public string attachmentFileName;
    public bool attachmentIsMalicious;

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
    public string claimedCompanyOrDepartment;
    public string bodyText;
    public string displayedLinkText;
    public string actualUrl;
    public string attachmentFileName;
    public bool attachmentIsMalicious;
    public bool isPhishing;
    public List<RedFlagType> redFlags;
    public string timestampText;

    public bool isProcessed;
    public bool wasReported; // true = Report (Quarantine), false = Release

    public MessageInstance(MessageData data, string timeString)
    {
        instanceId = Guid.NewGuid().ToString();
        sourceData = data;
        channel = data.channel;
        senderDisplayName = data.senderDisplayName;
        senderAddressOrNumber = data.senderAddressOrNumber;
        subject = data.subject;
        claimedCompanyOrDepartment = data.claimedCompanyOrDepartment;
        bodyText = data.bodyText;
        displayedLinkText = data.displayedLinkText;
        actualUrl = data.actualUrl;
        attachmentFileName = data.attachmentFileName;
        attachmentIsMalicious = data.attachmentIsMalicious;
        isPhishing = data.isPhishing;
        redFlags = data.redFlags != null ? new List<RedFlagType>(data.redFlags) : new List<RedFlagType>();
        timestampText = timeString;
        isProcessed = false;
        wasReported = false;
    }
}