using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CompanyDirectoryTabUI : MonoBehaviour
{
    public Button selectButton;
    public TextMeshProUGUI nameLabel;

    public void Setup(CompanyEntry entry, bool isSelected, Action onClick)
    {
        if (nameLabel != null)
        {
            nameLabel.text = isSelected ? $"<u><b>{entry.entityName}</b></u>" : entry.entityName;
        }

        if (selectButton != null)
        {
            selectButton.onClick.RemoveAllListeners();
            selectButton.onClick.AddListener(() => onClick?.Invoke());
        }
    }
}