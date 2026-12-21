using System;
using System.Collections.Generic;
using UnityEngine;

public enum CompanyCategory
{
    Banking,
    Payment,
    Delivery,
    ECommerce,
    Telecom,
    Utilities,
    Government,
    Internal,
    Employee
}

[CreateAssetMenu(fileName = "NewCompanyEntry", menuName = "CatchThePhish/Company Entry")]
public class CompanyEntry : ScriptableObject
{
    public string entityName;
    public CompanyCategory category;
    [TextArea(2, 4)] public string roleOrDescription;
    public string officialEmailOrHandle;
    public string officialDomain;
    public Sprite officialLogo;

    [Header("Company Directory")]
    [TextArea(2, 4)] public string employeeList = "-";

    [Header("Email Generator Pools")]
    public List<MessageData> validEmailTemplates = new List<MessageData>();
    public List<string> fakeSenderList = new List<string>();
    public List<string> fakeLinks = new List<string>();
    public List<FakeBodySnippet> fakeBodies = new List<FakeBodySnippet>();
    public List<Sprite> IncorrectLogos = new List<Sprite>();
}

[Serializable]
public class FakeBodySnippet
{
    [TextArea(2, 4)] public string text;
    public RedFlagType redFlagType; // SenseOfUrgency, CredentialRequest, atau UnusualRequest
    public List<EmailTag> fitsTags = new List<EmailTag>();
}