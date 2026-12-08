using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class CopyableLink : MonoBehaviour, IPointerClickHandler
{
    public TextMeshProUGUI linkText;
    public TextMeshProUGUI feedbackToast; // Opsional: teks "URL copied!"

    private string urlToCopy;

    public void SetLinkData(string url)
    {
        urlToCopy = url;
        if (linkText != null)
            linkText.text = string.IsNullOrEmpty(url) ? "" : url;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (string.IsNullOrWhiteSpace(urlToCopy) || urlToCopy == "") return;

        GUIUtility.systemCopyBuffer = urlToCopy.Trim();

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