using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MagnifyingGlass : MonoBehaviour
{
    [Header("UI References")]
    public Button toggleButton;
    public RectTransform connectorLine; // UI Image dengan pivot kiri (0, 0.5)
    public GameObject resultPanel;
    public TextMeshProUGUI resultStatusText;

    public bool IsInvestigationMode { get; private set; }

    private RedFlagType? selectedRedFlag;
    private Vector2 ruleScreenPos;
    private bool hasRuleSelected;

    public void ToggleMode()
    {
        IsInvestigationMode = !IsInvestigationMode;
        ResetSelection();
    }

    public void ResetSelection()
    {
        hasRuleSelected = false;
        selectedRedFlag = null;

        if (connectorLine != null) connectorLine.gameObject.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(false);
    }

    public void PickRule(RedFlagType redFlag, RectTransform ruleElement)
    {
        if (!IsInvestigationMode || ruleElement == null) return;

        selectedRedFlag = redFlag;
        ruleScreenPos = RectTransformUtility.WorldToScreenPoint(null, ruleElement.position);
        hasRuleSelected = true;
    }

    public void PickEvidence(MessageInstance activeMessage, RectTransform evidenceElement)
    {
        if (!IsInvestigationMode || !hasRuleSelected || !selectedRedFlag.HasValue || activeMessage == null || evidenceElement == null)
            return;

        Vector2 evidenceScreenPos = RectTransformUtility.WorldToScreenPoint(null, evidenceElement.position);
        DrawLine(ruleScreenPos, evidenceScreenPos);

        bool discrepancyFound = activeMessage.isPhishing && activeMessage.redFlags.Contains(selectedRedFlag.Value);

        if (resultPanel != null) resultPanel.SetActive(true);
        if (resultStatusText != null)
        {
            resultStatusText.text = discrepancyFound ? "DISCREPANCY DETECTED" : "NO DISCREPANCY";
        }
    }

    private void DrawLine(Vector2 startScreen, Vector2 endScreen)
    {
        if (connectorLine == null || !(connectorLine.parent is RectTransform parentRect)) return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, startScreen, null, out Vector2 startLocal);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, endScreen, null, out Vector2 endLocal);

        connectorLine.gameObject.SetActive(true);
        connectorLine.anchoredPosition = startLocal;

        Vector2 delta = endLocal - startLocal;
        float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
        connectorLine.localRotation = Quaternion.Euler(0f, 0f, angle);
        connectorLine.sizeDelta = new Vector2(delta.magnitude, connectorLine.sizeDelta.y);
    }
}