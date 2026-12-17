using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Game";
    [SerializeField] private float loadDelay = 0.3f;
    [SerializeField] private SettingsPanel settingsPanel;

    public void Play()
    {
        Invoke(nameof(LoadGame), loadDelay);
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.Open();
        }
        else
        {
            Debug.Log("Settings panel is not assigned.");
        }
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void LoadGame()
    {
        if (Application.CanStreamedLevelBeLoaded(gameSceneName))
        {
            SceneManager.LoadScene(gameSceneName);
        }
        else
        {
            Debug.Log("Game scene is not in the build settings.");
        }
    }
}
