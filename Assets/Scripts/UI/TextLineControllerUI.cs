using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TextLineControllerUI : MonoBehaviour
{
    public InboxCoordinator coordinator;
    public Transform smsListContainer;
    public MessageListItemUI smsRowPrefab;

    public TextMeshProUGUI senderHeaderText;
    public TextMeshProUGUI bodyText;
    public TextMeshProUGUI statusText;
    public Button reportButton;
    public Button releaseButton;

    private readonly List<MessageInstance> smsList = new List<MessageInstance>();
    private MessageInstance selectedSms;

    private void Awake()
    {
        if (reportButton != null) reportButton.onClick.AddListener(() => Decide(true));
        if (releaseButton != null) releaseButton.onClick.AddListener(() => Decide(false));
    }

    public void ClearAll()
    {
        smsList.Clear();
        selectedSms = null;
        if (senderHeaderText != null) senderHeaderText.text = "";
        if (bodyText != null) bodyText.text = "Belum ada SMS dipilih.";
        if (statusText != null) statusText.text = "";
        RefreshList();
    }

    public void ReceiveMessage(MessageInstance msg)
    {
        smsList.Insert(0, msg);
        if (selectedSms == null) SelectSms(msg);
        RefreshList();
    }

    private void Decide(bool choseReport)
    {
        if (selectedSms == null || selectedSms.isProcessed || coordinator == null) return;
        coordinator.ProcessDecision(selectedSms, choseReport);
    }

    public void UpdateProcessedSms(MessageInstance msg, bool reported)
    {
        if (selectedSms == msg && statusText != null)
        {
            statusText.text = reported ? "[REPORTED]" : "[RELEASED]";
        }
        if (reportButton != null) reportButton.interactable = false;
        if (releaseButton != null) releaseButton.interactable = false;
    }

    public void SelectSms(MessageInstance msg)
    {
        selectedSms = msg;
        if (msg == null) return;

        if (senderHeaderText != null)
        {
            senderHeaderText.text = $"{msg.senderDisplayName} ({msg.senderAddressOrNumber}) • {msg.timestampText}";
        }
        if (bodyText != null) bodyText.text = msg.bodyText;

        if (msg.isProcessed)
        {
            if (statusText != null) statusText.text = msg.wasReported ? "[REPORTED]" : "[RELEASED]";
            if (reportButton != null) reportButton.interactable = false;
            if (releaseButton != null) releaseButton.interactable = false;
        }
        else
        {
            if (statusText != null) statusText.text = "[PENDING]";
            if (reportButton != null) reportButton.interactable = true;
            if (releaseButton != null) releaseButton.interactable = true;
        }
    }

    private void RefreshList()
    {
        if (smsListContainer == null || smsRowPrefab == null) return;
        foreach (Transform child in smsListContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (var msg in smsList)
        {
            MessageListItemUI row = Instantiate(smsRowPrefab, smsListContainer);
            row.Setup(msg, () => SelectSms(msg));
        }
    }
}