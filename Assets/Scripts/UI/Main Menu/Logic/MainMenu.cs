using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Main";
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject playerActionPanel;

    [SerializeField] private IrisTransition iris;
    private bool loading;

    public void PlayGame()
    {
        if (loading) return;     // ignore double clicks
        loading = true;

        Time.timeScale = 1f;
        if (iris != null) iris.Close(() => SceneManager.LoadScene(gameSceneName));
        else SceneManager.LoadScene(gameSceneName);
    }
    
    public void OpenSettings()
    {
        playerActionPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void OpenPlayerAction()
    {
        playerActionPanel.SetActive(true);
        settingsPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}