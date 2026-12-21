using System.Collections.Generic;
using UnityEngine;

public class DesktopWindowUI : MonoBehaviour
{
    [Header("Main Views")]
    public GameObject officeViewRoot;
    public GameObject desktopViewRoot;

    [Header("Tutorial Reference")]
    public TutorialManager tutorialManager; // [DITAMBAHKAN]

    [Header("Desktop Launcher & App Windows")]
    public GameObject desktopAppGrid; // Kumpulan ikon aplikasi di layar utama PC
    public List<GameObject> appWindows = new List<GameObject>();

    public void OpenDesktopFromOffice()
    {
        if (officeViewRoot != null) officeViewRoot.SetActive(false);
        if (desktopViewRoot != null) desktopViewRoot.SetActive(true);
        if (desktopAppGrid != null) desktopAppGrid.SetActive(true);

        if (GameFlowController.Instance != null)
        {
            GameFlowController.Instance.StartFromDesktop();
        }

        // [DIPERBAIKI] Pakai huruf 't' kecil (nama variabel, bukan nama class)
        if (tutorialManager != null)
        {
            tutorialManager.NotifyDesktopOpened();
        }
    }

    public void ReturnToOffice()
    {
        if (desktopViewRoot != null) desktopViewRoot.SetActive(false);
        if (officeViewRoot != null) officeViewRoot.SetActive(true);
    }

    /// <summary>
    /// Membuka aplikasi tanpa mematikan ikon desktop maupun menutup window lain,
    /// lalu mengangkatnya ke lapisan paling depan.
    /// </summary>
    public void OpenApp(GameObject targetWindow)
    {
        if (targetWindow == null) return;

        if (desktopAppGrid != null && !desktopAppGrid.activeSelf)
        {
            desktopAppGrid.SetActive(true);
        }

        targetWindow.SetActive(true);
        targetWindow.transform.SetAsLastSibling();

        // [DITAMBAHKAN] Beri tahu TutorialManager aplikasi mana yang dibuka
        if (tutorialManager != null)
        {
            tutorialManager.NotifyAppOpened(targetWindow.name);
        }
    }

    /// <summary>
    /// Dipasang pada tombol 'X' di setiap window: hanya menutup window tersebut.
    /// </summary>
    public void CloseApp(GameObject currentWindow)
    {
        if (currentWindow != null)
        {
            currentWindow.SetActive(false);
        }
    }

    public void CloseAllApps()
    {
        foreach (var window in appWindows)
        {
            if (window != null)
                window.SetActive(false);
        }
    }
}
