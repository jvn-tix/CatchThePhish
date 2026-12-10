using UnityEngine;
using UnityEngine.EventSystems;

public class InspectableElement : MonoBehaviour, IPointerClickHandler
{
    public bool isRuleClause; // Centang TRUE untuk kartu pasal di Rulebook, FALSE untuk elemen di MailBox
    public RedFlagType redFlagType;

    [Header("References")]
    public MagnifyingGlass magnifyingGlass;
    public MailBoxControllerUI mailBoxUI;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (magnifyingGlass == null || !magnifyingGlass.IsInvestigationMode) return;

        RectTransform rect = GetComponent<RectTransform>();
        if (isRuleClause)
        {
            magnifyingGlass.PickRule(redFlagType, rect);
        }
        else if (mailBoxUI != null)
        {
            magnifyingGlass.PickEvidence(mailBoxUI.CurrentMessage, redFlagType, rect);
        }
    }
}