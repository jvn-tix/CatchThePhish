using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CompanyDirectoryUI : MonoBehaviour
{
    [Header("Data Sumber")]
    public List<CompanyEntry> companyEntries = new List<CompanyEntry>();

    [Header("Panel Kiri (Daftar Perusahaan)")]
    public Transform listContainer;
    public CompanyDirectoryTabUI tabPrefab;

    [Header("Panel Kanan (Detail Perusahaan)")]
    public TextMeshProUGUI companyNameText;
    public Image companyLogoImage;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI domainValueText;
    public TextMeshProUGUI senderValueText;
    public TextMeshProUGUI categoryValueText;


    private CompanyEntry selectedEntry;

    private void OnEnable()
    {
        if (selectedEntry == null && companyEntries.Count > 0)
        {
            selectedEntry = companyEntries[0];
        }
        RefreshUI();
    }

    public void SelectCompany(CompanyEntry entry)
    {
        selectedEntry = entry;
        RefreshUI();
    }

    public void RefreshUI()
    {
        // 1. Render daftar tombol perusahaan di panel kiri
        if (listContainer != null && tabPrefab != null)
        {
            foreach (Transform child in listContainer)
            {
                Destroy(child.gameObject);
            }

            foreach (CompanyEntry entry in companyEntries)
            {
                if (entry == null) continue;
                CompanyDirectoryTabUI tab = Instantiate(tabPrefab, listContainer);
                bool isSelected = (entry == selectedEntry);
                tab.Setup(entry, isSelected, () => SelectCompany(entry));
            }
        }

        // 2. Render detail perusahaan di panel kanan
        if (selectedEntry == null)
        {
            if (companyNameText != null) companyNameText.text = "Pilih Perusahaan";
            if (companyLogoImage != null) companyLogoImage.gameObject.SetActive(false);
            if (descriptionText != null) descriptionText.text = "-";
            if (domainValueText != null) domainValueText.text = "-";
            if (senderValueText != null) senderValueText.text = "-";
            if (categoryValueText != null) categoryValueText.text = "-";
            return;
        }

        if (companyNameText != null)
            companyNameText.text = selectedEntry.entityName;

        if (companyLogoImage != null)
        {
            companyLogoImage.sprite = selectedEntry.officialLogo;
            companyLogoImage.gameObject.SetActive(selectedEntry.officialLogo != null);
        }

        if (descriptionText != null)
        {
            descriptionText.text = selectedEntry.roleOrDescription;
        }

        if (domainValueText != null)
        {
            domainValueText.text = string.IsNullOrWhiteSpace(selectedEntry.officialDomain) ? "-" : selectedEntry.officialDomain;
        }

        if (senderValueText != null)
        {
            senderValueText.text = string.IsNullOrWhiteSpace(selectedEntry.officialEmailOrHandle) ? "-" : selectedEntry.officialEmailOrHandle;
        }

        if (categoryValueText != null)
        {
            categoryValueText.text = selectedEntry.category.ToString();
        }
    }
}