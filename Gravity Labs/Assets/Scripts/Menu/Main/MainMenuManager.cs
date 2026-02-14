using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    private void Awake()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        QualitySettings.vSyncCount = 0;     // Disable VSync on mobile
        Application.targetFrameRate = 60;   // Lock to 60 FPS
#else
        Application.targetFrameRate = -1;   // Use platform default
        QualitySettings.vSyncCount = 1;     // Enable VSync on PC
#endif
    }

    public void OnPlayButtonClick()
    {
        SceneManager.LoadScene("Game");
    }

    public void OnQuitButtonClick()
    {
        Application.Quit();
    }
}