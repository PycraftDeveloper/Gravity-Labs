using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : LocalizedTextApplier
{
    [Header("Menu Prefabs")]
    public GameObject SettingsMenuPrefab;

    public GameObject ShopMenuPrefab;

    [Header("Misc")]
    public Canvas MenuCanvas;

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

    private void Start()
    {
        MenuCanvas.worldCamera = Camera.main;
    }

    public void OnPlayButtonClick()
    {
        SceneManager.LoadScene("Game");
    }

    public void OnSettingsButtonClick()
    {
        GameObject NewMenuInstance = Instantiate(SettingsMenuPrefab);
    }

    public void OnShopButtonClick()
    {
        GameObject NewMenuInstance = Instantiate(ShopMenuPrefab);
    }

    public void OnQuitButtonClick()
    {
        SavedDataManager SavedDataManagerInstance = new SavedDataManager();
        SavedDataManagerInstance.RegistryInstance = RegistryInstance;
        SavedDataManagerInstance.Save();
        SavedDataManagerInstance = null;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}