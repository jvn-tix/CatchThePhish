using System.Collections.Generic;
using UnityEngine;

public class InboxMessageGenerator : MonoBehaviour
{
    [Header("Data Perusahaan (12 Company Entries)")]
    public List<CompanyEntry> directoryEntries = new List<CompanyEntry>();

    [Header("Probabilitas Phishing per Hari (0.5 = 50/50)")]
    [Range(0f, 1f)]
    public float[] phishingProbabilityByDay = { 1f, 1f, 1f, 1f, 1f };

    [Header("Data Pemain untuk Placeholder")]
    public string playerFullName = "Nexora";

    public MessageInstance GenerateMessage(int currentDay, string currentTimeString, string currentDateString = "8 Desember 2026")
    {
        // 1. Kumpulkan perusahaan yang sudah memiliki template email valid
        List<CompanyEntry> validCompanies = new List<CompanyEntry>();
        foreach (var company in directoryEntries)
        {
            if (company != null && company.validEmailTemplates != null && company.validEmailTemplates.Count > 0)
            {
                validCompanies.Add(company);
            }
        }

        if (validCompanies.Count == 0) return null;

        // 2. Pilih 1 company random dari pool perusahaan
        CompanyEntry selectedCompany = validCompanies[Random.Range(0, validCompanies.Count)];

        // 3. Tentukan 50/50 (atau sesuai probabilitas hari) apakah email Real atau Fake
        int dayIndex = Mathf.Clamp(currentDay - 1, 0, phishingProbabilityByDay.Length - 1);
        bool isFake = Random.value < phishingProbabilityByDay[dayIndex];

        // 4. Pilih 1 email random dari 6 valid email milik perusahaan tersebut (filter minDay - maxDay)
        List<MessageData> eligibleTemplates = new List<MessageData>();
        foreach (var tmpl in selectedCompany.validEmailTemplates)
        {
            if (tmpl != null && !tmpl.isScriptedStoryMessage && currentDay >= tmpl.minDay && currentDay <= tmpl.maxDay)
            {
                eligibleTemplates.Add(tmpl);
            }
        }

        if (eligibleTemplates.Count == 0)
        {
            foreach (var tmpl in selectedCompany.validEmailTemplates)
            {
                if (tmpl != null && !tmpl.isScriptedStoryMessage) eligibleTemplates.Add(tmpl);
            }
        }

        if (eligibleTemplates.Count == 0) return null;

        MessageData baseTemplate = eligibleTemplates[Random.Range(0, eligibleTemplates.Count)];
        MessageInstance instance = new MessageInstance(baseTemplate, currentTimeString);

        // Replace placeholder dinamis pada body email
        if (!string.IsNullOrEmpty(instance.bodyText))
        {
            instance.bodyText = instance.bodyText
                .Replace("{PlayerFullName}", playerFullName)
                .Replace("{Date}", currentDateString);
        }

        // Pastikan status awal bersih (Real)
        instance.isPhishing = false;
        instance.redFlags.Clear();

        // 5. Jika email Fake, terapkan mutasi phishing sesuai pool perusahaan
        if (isFake)
        {
            ApplyPhishingMutations(instance, selectedCompany, baseTemplate.tag);
        }

        Debug.Log($"[Gen] {selectedCompany.entityName} | Fake: {instance.isPhishing} | Flags: {string.Join(",", instance.redFlags)} | From: {instance.senderAddressOrNumber} | Link: {instance.displayedLinkText}");

        return instance;
    }

    private void ApplyPhishingMutations(MessageInstance instance, CompanyEntry company, EmailTag emailTag)
    {
        instance.isPhishing = true;

        // Kumpulkan jenis mutasi yang tersedia pada company ini
        List<int> availableMutations = new List<int>();
        if (company.fakeSenderList != null && company.fakeSenderList.Count > 0) availableMutations.Add(0); // FakeSender
        if (company.fakeLinks != null && company.fakeLinks.Count > 0) availableMutations.Add(1);           // FakeLink
        if(company.IncorrectLogos != null && company.IncorrectLogos.Count > 0) availableMutations.Add(3); // IncorrectLogo

        List<FakeBodySnippet> matchingBodies = new List<FakeBodySnippet>();
        if (company.fakeBodies != null)
        {
            foreach (var snippet in company.fakeBodies)
            {
                if (snippet != null && (snippet.fitsTags == null || snippet.fitsTags.Count == 0 || snippet.fitsTags.Contains(emailTag)))
                {
                    matchingBodies.Add(snippet);
                }
            }
        }
        if (matchingBodies.Count > 0) availableMutations.Add(2); // FakeBody (Urgency / Credential / Unusual)

        if (availableMutations.Count == 0) return;

        // Acak jumlah mutasi (minimal 1, maksimal 2 agar tidak terlalu ramai)
        int mutationCount = Mathf.Min(availableMutations.Count, Random.Range(1, 3));

        for (int i = 0; i < mutationCount; i++)
        {
            int pickIdx = Random.Range(0, availableMutations.Count);
            int mutationType = availableMutations[pickIdx];
            availableMutations.RemoveAt(pickIdx);

            if (mutationType == 0)
            {
                instance.senderAddressOrNumber = company.fakeSenderList[Random.Range(0, company.fakeSenderList.Count)];
                if (!instance.redFlags.Contains(RedFlagType.FakeSender))
                    instance.redFlags.Add(RedFlagType.FakeSender);
            }
            else if (mutationType == 1)
            {
                instance.displayedLinkText = company.fakeLinks[Random.Range(0, company.fakeLinks.Count)];
                if (!instance.redFlags.Contains(RedFlagType.FakeLink))
                    instance.redFlags.Add(RedFlagType.FakeLink);
            }
            else if (mutationType == 2)
            {
                FakeBodySnippet chosenSnippet = matchingBodies[Random.Range(0, matchingBodies.Count)];
                instance.bodyText = $"{instance.bodyText}\n\n{chosenSnippet.text}";
                if (chosenSnippet.redFlagType != RedFlagType.None && !instance.redFlags.Contains(chosenSnippet.redFlagType))
                    instance.redFlags.Add(chosenSnippet.redFlagType);
            }
            else if (mutationType == 3)
            {
                instance.senderLogo = company.IncorrectLogos[Random.Range(0, company.IncorrectLogos.Count)];
                if (!instance.redFlags.Contains(RedFlagType.IncorrectBranding))
                    instance.redFlags.Add(RedFlagType.IncorrectBranding);
            }
        }
    }
}