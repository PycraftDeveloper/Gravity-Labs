using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Setup")]
    public Registry RegistryInstance;

    [Header("Menu Prefabs")]
    public GameObject SettingsMenuPrefab;

    [Header("Misc")]
    public Canvas MenuCanvas;

    [Header("Translation")]
    public TMP_Text GravityTitleText;

    public TMP_Text LabsTitleText;

    public TMP_Text CreditsTitleText;
    public TMP_Text QuitTitleText;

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

    private void Update()
    {
        if (RegistryInstance.ChangeLanguage)
        {
            UpdateLanguage();
        }
    }

    private void UpdateLanguage()
    {
        if (RegistryInstance.Language == Constants.LANGUAGE_ENGLISH)
        {
            GravityTitleText.text = "Settings";
            LabsTitleText.text = "Language";
            CreditsTitleText.text = "Settings";
            QuitTitleText.text = "Language";
        }
        else if (RegistryInstance.Language == Constants.LANGUAGE_POLISH)
        {
            GravityTitleText.text = "Grawitacja";
            LabsTitleText.text = "Laboratoria";
            CreditsTitleText.text = "Kredyty";
            QuitTitleText.text = "Zakończ";
        }
    }

    public void OnPlayButtonClick()
    {
        SceneManager.LoadScene("Game");
    }

    public void OnSettingsButtonClick()
    {
        GameObject NewMenuInstance = Instantiate(SettingsMenuPrefab);
        //NewMenuInstance.transform.localScale = Vector3.one;
        //NewMenuInstance.transform.SetParent(null);
    }

    public void OnQuitButtonClick()
    {
        Application.Quit();
    }
}