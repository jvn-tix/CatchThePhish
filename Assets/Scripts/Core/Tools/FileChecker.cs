using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FileChecker : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI fileNameLabel;
    public TextMeshProUGUI fileTypeLabel;
    public TextMeshProUGUI statusLabel;
    public Image statusBadge;

    [Header("Dangerous Extensions")]
    public List<string> riskyExtensions = new List<string>
    {
        ".exe", ".bat", ".cmd", ".scr", ".js", ".vbs"
    };

    private string stagedFileName;
    private bool stagedIsMalicious;

    public void StageFile(string fileName, bool isMalicious)
    {
        stagedFileName = fileName;
        stagedIsMalicious = isMalicious;

        if (fileNameLabel != null)
        {
            fileNameLabel.text = string.IsNullOrEmpty(fileName) ? "Tidak ada file" : fileName;
        }
    }

    public void CheckFile()
    {
        if (string.IsNullOrEmpty(stagedFileName))
        {
            if (statusLabel != null) statusLabel.text = "Belum ada file yang dipilih";
            return;
        }

        string ext = Path.GetExtension(stagedFileName).ToLowerInvariant();
        bool isRiskyExtension = riskyExtensions.Contains(ext);
        bool detectedMalicious = stagedIsMalicious || isRiskyExtension;

        if (fileTypeLabel != null)
        {
            fileTypeLabel.text = isRiskyExtension ? $"Executable ({ext})" : $"File ({ext})";
        }

        if (statusLabel != null)
        {
            statusLabel.text = detectedMalicious ? "Potential Malware Detected!" : "Safe / Clean";
        }

        if (statusBadge != null)
        {
            statusBadge.color = detectedMalicious
                ? new Color(0.95f, 0.48f, 0.48f)
                : new Color(0.45f, 0.85f, 0.55f);
        }
    }
}