using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WebsiteChecker : MonoBehaviour
{
    [Header("Input Controls")]
    public TMP_InputField urlInput;
    public Button checkButton;

    [Header("Results Table UI")]
    public GameObject resultsTable;
    public Image identityBadgeImage;
    public TextMeshProUGUI identityBadgeText;
    public TextMeshProUGUI claimedCompanyLabel;
    public TextMeshProUGUI registeredDomainLabel;
    public TextMeshProUGUI officialDomainLabel;

    [Header("Bottom Verdict Pill")]
    public Image verdictPillImage;
    public TextMeshProUGUI verdictText;

    [Header("Reference Data")]
    public List<CompanyEntry> companyDirectory = new List<CompanyEntry>();

    [Header("Status Colors")]
    public Color safeBgColor = new Color(0.45f, 0.85f, 0.55f);
    public Color dangerBgColor = new Color(0.95f, 0.48f, 0.48f);
    public Color neutralBgColor = new Color(0.85f, 0.85f, 0.85f);

    private void Awake()
    {
        if (checkButton != null)
            checkButton.onClick.AddListener(CheckUrl);

        if (urlInput != null)
            urlInput.onSubmit.AddListener(_ => CheckUrl());

        HideResults();
    }

    public void CheckUrl()
    {
        string raw = urlInput != null ? urlInput.text.Trim() : string.Empty;
        if (string.IsNullOrEmpty(raw))
        {
            HideResults();
            return;
        }

        ShowResults();

        FindAnyObjectByType<TutorialManager>()?.NotifyLinkChecked();

        string domain = ExtractDomain(raw);
        if (registeredDomainLabel != null)
            registeredDomainLabel.text = domain;

        CompanyEntry matched = MatchCompany(raw, domain);
        if (matched == null)
        {
            Debug.Log($"[WebsiteChecker] No match found for URL: {raw} | Domain: {domain}");
            if (claimedCompanyLabel != null) claimedCompanyLabel.text = "Tidak diketahui";
            if (officialDomainLabel != null) officialDomainLabel.text = "Tidak terdaftar";
            ApplyVerdict(false, "Unverified", "Unregistered Domain");
            return;
        }

        if (claimedCompanyLabel != null)
            claimedCompanyLabel.text = matched.entityName;

        string cleanOfficial = ExtractDomain(matched.officialDomain);
        if (officialDomainLabel != null)
            officialDomainLabel.text = cleanOfficial;

        bool isOfficial = string.Equals(domain, cleanOfficial, StringComparison.OrdinalIgnoreCase)
                          || domain.EndsWith("." + cleanOfficial, StringComparison.OrdinalIgnoreCase);

        Debug.Log(($"[WebChecker] Match: {matched.entityName} | InputDomain: '{domain}' vs Official: '{cleanOfficial}' -> Safe: {isOfficial}"));

        if (isOfficial)
            ApplyVerdict(true, "Verified", "Verified Safe");
        else
            ApplyVerdict(false, "Unverified", "Domain Mismatch");
    }

    private string ExtractDomain(string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return string.Empty;

        string clean = url.Trim().ToLowerInvariant();

        Match mdMatch = Regex.Match(clean, @"\[.*?\]\((.*?)\)");
        if (mdMatch.Success)
        {
            clean = mdMatch.Groups[1].Value.Trim();
        }

        int atIndex = clean.LastIndexOf('@');
        if (atIndex >= 0 && atIndex < clean.Length - 1)
        {
            clean = clean.Substring(atIndex + 1);
        }

        clean = Regex.Replace(clean, @"^https?://", "", RegexOptions.IgnoreCase);
        clean = Regex.Replace(clean, @"^www\.", "", RegexOptions.IgnoreCase);

        int slashIndex = clean.IndexOf('/');
        if (slashIndex >= 0) clean = clean.Substring(0, slashIndex);

        int queryIndex = clean.IndexOf('?');
        if (queryIndex >= 0) clean = clean.Substring(0, queryIndex);

        int portIndex = clean.IndexOf(':');
        if (portIndex >= 0) clean = clean.Substring(0, portIndex);

        clean = clean.Trim().TrimEnd('.', ',', ')', ']', '>', '"', '\'');

        return clean;
    }

    private CompanyEntry MatchCompany(string rawUrl, string domain)
    {
        // 1. Prioritaskan kecocokan langsung dengan domain resmi terlebih dahulu
        foreach (var entry in companyDirectory)
        {
            if (entry == null || string.IsNullOrEmpty(entry.officialDomain)) continue;
            string official = ExtractDomain(entry.officialDomain);
            if (domain == official || domain.EndsWith("." + official))
                return entry;
        }

        // 2. Cek indikasi typosquatting / kemiripan nama entitas di URL atau domain
        string haystack = (rawUrl + " " + domain).ToLowerInvariant();
        foreach (var entry in companyDirectory)
        {
            if (entry == null) continue;

            if (!string.IsNullOrEmpty(entry.officialDomain))
            {
                string domainRoot = ExtractDomain(entry.officialDomain).Split('.')[0];
                if (domainRoot.Length >= 3 && haystack.Contains(domainRoot))
                    return entry;
            }

            if (!string.IsNullOrEmpty(entry.entityName))
            {
                string cleanEntity = Regex.Replace(entry.entityName.ToLowerInvariant(), @"^(pt\.?|cv\.?|bank)\s+", "").Trim();
                string token = cleanEntity.Split(' ')[0];
                if (token.Length >= 4 && haystack.Contains(token))
                    return entry;
            }
        }

        return null;
    }

    private void ApplyVerdict(bool isSafe, string badgeLabel, string verdictLabel)
    {
        Color targetColor = isSafe ? safeBgColor : dangerBgColor;

        if (identityBadgeImage != null) identityBadgeImage.color = targetColor;
        if (identityBadgeText != null) identityBadgeText.text = badgeLabel;

        if (verdictPillImage != null) verdictPillImage.color = targetColor;
        if (verdictText != null) verdictText.text = verdictLabel;
    }

    private void ShowResults()
    {
        if (resultsTable != null) resultsTable.SetActive(true);
        if (verdictPillImage != null) verdictPillImage.gameObject.SetActive(true);
    }

    private void HideResults()
    {
        if (resultsTable != null) resultsTable.SetActive(false);
        if (verdictPillImage != null) verdictPillImage.gameObject.SetActive(false);
    }
}