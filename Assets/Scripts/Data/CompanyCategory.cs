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
    Employee
}

[CreateAssetMenu(fileName = "NewCompanyEntry", menuName = "CatchThePhish/Company Entry")]
public class CompanyEntry : ScriptableObject
{
    public string entityName;
    public CompanyCategory category;
    public string roleOrDescription;
    public string officialEmailOrHandle;
    public string officialDomain;
    public Sprite officialLogo;
}