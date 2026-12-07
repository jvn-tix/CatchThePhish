using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class CopyableLink : MonoBehaviour, IPointerClickHandler
{
    public TextMeshProUGUI linkText;
    public TextMeshProUGUI feedbackToast; // Opsional: teks "URL copied!"

    private string actualUrl;

    public void SetLinkData(string displayedText, string realUrl)
    {
        if (linkText != null)
            linkText.text = string.IsNullOrEmpty(displayedText) ? "No Link" : displayedText;

        actualUrl = !string.IsNullOrWhiteSpace(realUrl) ? realUrl : displayedText;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (string.IsNullOrWhiteSpace(actualUrl) || actualUrl == "No Link") return;

        GUIUtility.systemCopyBuffer = actualUrl.Trim();

        if (feedbackToast != null)
        {
            feedbackToast.text = "URL disalin ke clipboard!";
            feedbackToast.gameObject.SetActive(true);
            CancelInvoke(nameof(HideToast));
            Invoke(nameof(HideToast), 1.5f);
        }
    }

    private void HideToast()
    {
        if (feedbackToast != null)
            feedbackToast.gameObject.SetActive(false);
    }
}