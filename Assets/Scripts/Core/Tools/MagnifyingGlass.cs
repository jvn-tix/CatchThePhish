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

    [Header("Visual Feedback")]
    public GameObject investigationOverlay;
    public Color normalButtonColor = new Color(0.54f, 0.58f, 0.84f, 1f);
    public Color activeButtonColor = new Color(1f, 0.82f, 0.25f, 1f);

    private int remainingUses;
    private MessageInstance lastInspectedMessage;
    private RedFlagType? lastInspectedRule;
    public bool IsInvestigationMode { get; private set; }

    private RedFlagType? selectedRedFlag;
    private RectTransform selectedRuleRect;
    private RectTransform selectedEvidenceRect;
    private bool hasRuleSelected;
    private bool hasCompletedPair;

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
        StopAllCoroutines();
        remainingUses = dailyUsageLimit;
        lastInspectedMessage = null;
        lastInspectedRule = null;
        IsInvestigationMode = false;
        ResetSelection();
        UpdateUsesUI();
        UpdateVisualState();
    }


    private void UpdateVisualState()
    {
        if (investigationOverlay != null)
        {
            investigationOverlay.SetActive(IsInvestigationMode);
        }
        if (toggleButton != null)
        {
           toggleButton.targetGraphic.color = IsInvestigationMode ? activeButtonColor : normalButtonColor;
        }   
    }
      
    public void ToggleMode()
    {
        if (remainingUses <= 0)
        {
            IsInvestigationMode = false;
            ResetSelection();
            UpdateUsesUI();
            UpdateVisualState();
            Debug.Log("No remaining uses for the Magnifying Glass today.");
            return;
        }

        IsInvestigationMode = !IsInvestigationMode;
        ResetSelection();
        UpdateUsesUI();
        UpdateVisualState();
    }

    public void ResetSelection()
    {
        hasRuleSelected = false;
        selectedRedFlag = null;
        selectedRuleRect = null;
        selectedEvidenceRect = null;
        hasCompletedPair = false;

        if (connectorLine != null) connectorLine.gameObject.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(false);
    }

    public void PickRule(RedFlagType redFlag, RectTransform ruleElement)
    {
        if (!IsInvestigationMode || remainingUses <= 0 || ruleElement == null) return;
        
        ResetSelection();

        selectedRedFlag = redFlag;
        selectedRuleRect = ruleElement;
        hasRuleSelected = true;
    }

    public void PickEvidence(MessageInstance activeMessage, RedFlagType evidenceFlag, RectTransform evidenceElement)
    {
        if (!IsInvestigationMode || !hasRuleSelected || !selectedRedFlag.HasValue || activeMessage == null || evidenceElement == null)
            return;

        bool isDuplicateCheck = (lastInspectedMessage == activeMessage && lastInspectedRule == selectedRedFlag.Value);

        if (remainingUses <= 0 && !isDuplicateCheck)
        {
            ForceExitInvestigationMode();
            return;
        }

        selectedEvidenceRect = evidenceElement;
        hasCompletedPair = true;
        UpdateLinePositions();

        bool isBodyElement = (evidenceFlag == RedFlagType.SenseOfUrgency ||
                              evidenceFlag == RedFlagType.CredentialRequest ||
                              evidenceFlag == RedFlagType.UnusualRequest);

        bool isBodyRule = (selectedRedFlag.Value == RedFlagType.SenseOfUrgency ||
                           selectedRedFlag.Value == RedFlagType.CredentialRequest ||
                           selectedRedFlag.Value == RedFlagType.UnusualRequest);

        bool flagMatchesElement = (selectedRedFlag.Value == evidenceFlag) || (isBodyElement && isBodyRule);
        bool discrepancyFound = activeMessage.isPhishing && flagMatchesElement && activeMessage.redFlags.Contains(selectedRedFlag.Value);

        if (resultPanel != null) resultPanel.SetActive(true);
        if (resultStatusText != null)
            resultStatusText.text = discrepancyFound ? "DISCREPANCY DETECTED" : "NO DISCREPANCY";

        if (!isDuplicateCheck)
        {
            remainingUses = Mathf.Max(0, remainingUses - 1);
            lastInspectedMessage = activeMessage;
            lastInspectedRule = selectedRedFlag.Value;
            UpdateUsesUI();
            UpdateVisualState();

            // Jika kuota baru saja habis (0/3), beri jeda 1.5 detik agar hasil terbaca lalu otomatis matikan mode
            if (remainingUses <= 0)
            {
                StopAllCoroutines();
                StartCoroutine(AutoExitAfterDelay(1.5f));
            }
        }
    }

    private System.Collections.IEnumerator AutoExitAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        ForceExitInvestigationMode();
    }

    public void ForceExitInvestigationMode()
    {
        IsInvestigationMode = false;
        ResetSelection();
        UpdateUsesUI();
        UpdateVisualState();
    }

    private void UpdateUsesUI()
    {
        if (usesText != null)
            usesText.text = $"{remainingUses}/{dailyUsageLimit}";

        if (toggleButton != null)
            toggleButton.interactable = (remainingUses > 0 || IsInvestigationMode);
    }

    private void LateUpdate()
    {
        if (!IsInvestigationMode || !hasCompletedPair) return;

        // Jika salah satu jendela ditutup saat garis aktif, sembunyikan garis & panel hasil
        if (selectedRuleRect == null || selectedEvidenceRect == null ||
            !selectedRuleRect.gameObject.activeInHierarchy || !selectedEvidenceRect.gameObject.activeInHierarchy)
        {
            ResetSelection();
            return;
        }

        UpdateLinePositions();
    }

    private void UpdateLinePositions()
    {
        if (selectedRuleRect == null || selectedEvidenceRect == null) return;

        Vector2 startScreen = RectTransformUtility.WorldToScreenPoint(null, selectedRuleRect.position);
        Vector2 endScreen = RectTransformUtility.WorldToScreenPoint(null, selectedEvidenceRect.position);
        DrawLine(startScreen, endScreen);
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