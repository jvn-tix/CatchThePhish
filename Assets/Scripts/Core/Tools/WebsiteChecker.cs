using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WebsiteChecker : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField urlInput;
    public TextMeshProUGUI actualUrlLabel;
    public TextMeshProUGUI registeredDomainLabel;
    public TextMeshProUGUI officialDomainLabel;
    public TextMeshProUGUI statusLabel;
    public Image statusBadge;

    [Header("Reference Data")]
    public List<CompanyEntry> companyDirectory = new List<CompanyEntry>();

    public void LoadUrl(string url)
    {
        if (urlInput != null)
        {
            urlInput.text = url ?? string.Empty;
        }
    }

    public void CheckUrl()
    {
        string raw = urlInput != null ? urlInput.text.Trim() : string.Empty;
        if (string.IsNullOrEmpty(raw))
        {
            if (statusLabel != null) statusLabel.text = "Masukkan URL terlebih dahulu";
            return;
        }

        if (actualUrlLabel != null) actualUrlLabel.text = raw;

        string domain = ExtractDomain(raw);
        if (registeredDomainLabel != null) registeredDomainLabel.text = domain;

        CompanyEntry matched = MatchCompany(raw, domain);
        if (matched == null)
        {
            if (officialDomainLabel != null) officialDomainLabel.text = "Tidak diketahui";
            if (statusLabel != null) statusLabel.text = "Unverified Domain";
            SetBadgeColor(false);
            return;
        }

        if (officialDomainLabel != null) officialDomainLabel.text = matched.officialDomain;

        bool isOfficial = string.Equals(domain, matched.officialDomain, StringComparison.OrdinalIgnoreCase);
        if (statusLabel != null)
        {
            statusLabel.text = isOfficial ? "Verified Safe" : "Domain Mismatch";
        }
        SetBadgeColor(isOfficial);
    }

    private string ExtractDomain(string url)
    {
        string noProtocol = Regex.Replace(url, @"^https?://", "", RegexOptions.IgnoreCase);
        int slashIndex = noProtocol.IndexOf('/');
        if (slashIndex >= 0) noProtocol = noProtocol.Substring(0, slashIndex);
        return noProtocol.Trim();
    }

    private CompanyEntry MatchCompany(string rawUrl, string domain)
    {
        string haystack = (rawUrl + " " + domain).ToLowerInvariant();
        foreach (var entry in companyDirectory)
        {
            if (entry == null) continue;

            string firstWord = entry.entityName.Split(' ')[0].ToLowerInvariant();
            if (!string.IsNullOrEmpty(firstWord) && haystack.Contains(firstWord))
            {
                return entry;
            }

            if (!string.IsNullOrEmpty(entry.officialDomain))
            {
                string domainRoot = entry.officialDomain.Split('.')[0].ToLowerInvariant();
                if (!string.IsNullOrEmpty(domainRoot) && haystack.Contains(domainRoot))
                {
                    return entry;
                }
            }
        }
        return null;
    }

    private void SetBadgeColor(bool isSafe)
    {
        if (statusBadge == null) return;
        statusBadge.color = isSafe ? new Color(0.45f, 0.85f, 0.55f) : new Color(0.95f, 0.48f, 0.48f);
    }
}