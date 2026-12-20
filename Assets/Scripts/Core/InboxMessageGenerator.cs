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

    private string InsertAfterFirstParagraph(string originalBody, string snippet)
    {
        if (string.IsNullOrEmpty(originalBody)) return snippet; // cek kosong atau ga, klo kosong langsung return

        string cleanSnippet = (snippet ?? "").Trim();
        string normalized = originalBody.Replace("\r\n", "\n"); // nyamain bentuk enter, di windows kadang \r\n, di mac/unity kadang \n, jadi disamain dulu

        string[] doubleBlocks = normalized.Split(new[] { "\n\n" }, System.StringSplitOptions.None); // gunting setiap ketemu double enter, lalu disimpan di double block
        if (doubleBlocks.Length >= 3)
        {
            doubleBlocks[1] = $"{doubleBlocks[1].TrimEnd()}\n\n{cleanSnippet}"; // tempel fake body di blok kedua (setelah paragraf pertama)
            return string.Join("\n\n", doubleBlocks); // tempel lagi semua blok yang sudah digunting, jadi gabungin lagi
        }

        string[] lines = normalized.Split('\n'); // sama kek diatas cuman gunting setiap ketemu single enter, lalu disimpan di lines
        if (lines.Length >= 3)
        {
            lines[1] = $"{lines[1].TrimEnd()}\n{cleanSnippet}";
            return string.Join("\n", lines);
        }

        return $"{normalized}\n\n{snippet}";
    }

    private void ApplyPhishingMutations(MessageInstance instance, CompanyEntry company, EmailTag emailTag)
    {
        instance.isPhishing = true;

        // 1. Kumpulkan aset yang BEBAS TAG (FakeSender, FakeLink, IncorrectLogos)
        List<string> validFakeSenders = new List<string>();
        if (company.fakeSenderList != null)
        {
            foreach (var s in company.fakeSenderList)
                if (!string.IsNullOrWhiteSpace(s)) validFakeSenders.Add(s);
        }

        List<string> validFakeLinks = new List<string>();
        if (company.fakeLinks != null)
        {
            foreach (var l in company.fakeLinks)
                if (!string.IsNullOrWhiteSpace(l)) validFakeLinks.Add(l);
        }

        List<Sprite> validIncorrectLogos = new List<Sprite>();
        if (company.IncorrectLogos != null)
        {
            foreach (var logo in company.IncorrectLogos)
                if (logo != null) validIncorrectLogos.Add(logo);
        }

        // 2. Kumpulkan FakeBody yang BERDASARKAN TAG (SenseOfUrgency, CredentialRequest, UnusualRequest)
        List<FakeBodySnippet> matchingBodies = new List<FakeBodySnippet>();
        if (company.fakeBodies != null)
        {
            foreach (var snippet in company.fakeBodies)
            {
                if (snippet == null || string.IsNullOrWhiteSpace(snippet.text)) continue;

                // Hanya filter tag untuk kategori isi pesan
                bool isTagBasedFlag = (snippet.redFlagType == RedFlagType.SenseOfUrgency ||
                                       snippet.redFlagType == RedFlagType.CredentialRequest ||
                                       snippet.redFlagType == RedFlagType.UnusualRequest);

                if (!isTagBasedFlag || (snippet.fitsTags != null && snippet.fitsTags.Contains(emailTag)))
                {
                    matchingBodies.Add(snippet);
                }
            }
        }

        // 3. Daftarkan tipe mutasi yang tersedia
        List<int> availableMutations = new List<int>();
        if (validFakeSenders.Count > 0) availableMutations.Add(0);    // FakeSender (bebas tag)
        if (validFakeLinks.Count > 0) availableMutations.Add(1);      // FakeLink (bebas tag)
        if (matchingBodies.Count > 0) availableMutations.Add(2);      // FakeBody (sesuai tag)
        if (validIncorrectLogos.Count > 0) availableMutations.Add(3); // IncorrectBranding (bebas tag)

        if (availableMutations.Count == 0) return;

        int mutationCount = Mathf.Min(availableMutations.Count, Random.Range(1, 3));

        for (int i = 0; i < mutationCount; i++)
        {
            int pickIdx = Random.Range(0, availableMutations.Count);
            int mutationType = availableMutations[pickIdx];
            availableMutations.RemoveAt(pickIdx);

            if (mutationType == 0)
            {
                instance.senderAddressOrNumber = validFakeSenders[Random.Range(0, validFakeSenders.Count)];
                if (!instance.redFlags.Contains(RedFlagType.FakeSender))
                    instance.redFlags.Add(RedFlagType.FakeSender);
            }
            else if (mutationType == 1)
            {
                instance.displayedLinkText = validFakeLinks[Random.Range(0, validFakeLinks.Count)];
                if (!instance.redFlags.Contains(RedFlagType.FakeLink))
                    instance.redFlags.Add(RedFlagType.FakeLink);
            }
            else if (mutationType == 2)
            {
                FakeBodySnippet chosenSnippet = matchingBodies[Random.Range(0, matchingBodies.Count)];
                instance.bodyText = InsertAfterFirstParagraph(instance.bodyText, chosenSnippet.text);

                if (chosenSnippet.redFlagType != RedFlagType.None && !instance.redFlags.Contains(chosenSnippet.redFlagType))
                    instance.redFlags.Add(chosenSnippet.redFlagType);
            }
            else if (mutationType == 3)
            {
                instance.senderLogo = validIncorrectLogos[Random.Range(0, validIncorrectLogos.Count)];
                if (!instance.redFlags.Contains(RedFlagType.IncorrectBranding))
                    instance.redFlags.Add(RedFlagType.IncorrectBranding);
            }
        }
    }

    public MessageInstance GenerateTutorialMessage(MessageData data, string currentTimeString, string companyName = "Best Central Bank")
    {
        if (data == null) return null;

        MessageInstance instance = new MessageInstance(data, currentTimeString);

        // Ganti placeholder jika ada
        if (!string.IsNullOrEmpty(instance.bodyText))
        {
            instance.bodyText = instance.bodyText
                .Replace("{PlayerFullName}", playerFullName)
                .Replace("{Date}", "8 Desember 2026");
        }

        // Jika email tutorial adalah phishing, ambil logo salah dari CompanyEntry
        if (data.isPhishing)
        {
            CompanyEntry targetCompany = directoryEntries.Find(c => c != null && c.entityName == companyName);
            if (targetCompany != null && targetCompany.IncorrectLogos != null && targetCompany.IncorrectLogos.Count > 0)
            {
                Sprite wrongLogo = targetCompany.IncorrectLogos[Random.Range(0, targetCompany.IncorrectLogos.Count)];
                if (wrongLogo != null)
                {
                    instance.senderLogo = wrongLogo;
                    if (!instance.redFlags.Contains(RedFlagType.IncorrectBranding))
                    {
                        instance.redFlags.Add(RedFlagType.IncorrectBranding);
                    }
                }
            }
        }

        return instance;
    }

}