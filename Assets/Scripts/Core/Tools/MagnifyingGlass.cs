using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MagnifyingGlass : MonoBehaviour
{
    [Header("UI References")]
    public Button toggleButton;
    public RectTransform connectorLine; 
    public GameObject resultPanel;
    public TextMeshProUGUI resultStatusText;

    [Header("Daily Usage Limit")]
    public int dailyUsageLimit = 3;
    public TextMeshProUGUI usesText;

    private int remainingUses;
    private MessageInstance lastInspectedMessage;
    private RedFlagType? lastInspectedRule;
    public bool IsInvestigationMode { get; private set; }

    private RedFlagType? selectedRedFlag;
    private Vector2 ruleScreenPos;
    private bool hasRuleSelected;

    public void Awake()
    {
        if (toggleButton != null)
        {
            toggleButton.onClick.AddListener(ToggleMode);
        }
    }

    private void Start()
    {
        ResetDailyUses();
    }

    public void ResetDailyUses()
    {
        remainingUses = dailyUsageLimit;
        IsInvestigationMode = false;
        ResetSelection();
        UpdateUsesUI();
    }

    public void ToggleMode()
    {
        if (remainingUses <= 0 && !IsInvestigationMode)
        {
            Debug.Log("No remaining uses for the Magnifying Glass today.");
            return;
        }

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

    public void PickEvidence(MessageInstance activeMessage, RedFlagType evidenceFlag, RectTransform evidenceElement)
    {
        if (!IsInvestigationMode || !hasRuleSelected || !selectedRedFlag.HasValue || activeMessage == null || evidenceElement == null)
            return;

        Vector2 evidenceScreenPos = RectTransformUtility.WorldToScreenPoint(null, evidenceElement.position);
        DrawLine(ruleScreenPos, evidenceScreenPos);

        bool isBodyElement = (evidenceFlag == RedFlagType.SenseOfUrgency ||
                              evidenceFlag == RedFlagType.CredentialRequest ||
                              evidenceFlag == RedFlagType.UnusualRequest);

        bool isBodyRule = (selectedRedFlag.Value == RedFlagType.SenseOfUrgency ||
                           selectedRedFlag.Value == RedFlagType.CredentialRequest ||
                           selectedRedFlag.Value == RedFlagType.UnusualRequest);

        bool flagMatchesElement = (selectedRedFlag.Value == evidenceFlag);
        bool discrepancyFound = activeMessage.isPhishing && flagMatchesElement && activeMessage.redFlags.Contains(selectedRedFlag.Value);

        if (resultPanel != null) resultPanel.SetActive(true);
        if (resultStatusText != null)
            resultStatusText.text = discrepancyFound ? "DEPEDANCY DETECTED" : "NO DISCREPANCY";

        // Cek apakah pemain mengecek kombinasi email & pasal yang sama persis dengan sebelumnya
        bool isDuplicateCheck = (lastInspectedMessage == activeMessage && lastInspectedRule == selectedRedFlag.Value);

        if (!isDuplicateCheck)
        {
            remainingUses = Mathf.Max(0, remainingUses - 1);
            lastInspectedMessage = activeMessage;
            lastInspectedRule = selectedRedFlag.Value;
            UpdateUsesUI();
        }
    }

    private void UpdateUsesUI()
    {
        if (usesText != null)
            usesText.text = $"{remainingUses}/{dailyUsageLimit}";

        if (toggleButton != null)
            toggleButton.interactable = (remainingUses > 0 || IsInvestigationMode);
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

        if (resultPanel != null && resultPanel.TryGetComponent(out RectTransform resultRect))
        {
            resultRect.anchoredPosition = (startLocal + endLocal) * 0.5f;
        }
    }
}