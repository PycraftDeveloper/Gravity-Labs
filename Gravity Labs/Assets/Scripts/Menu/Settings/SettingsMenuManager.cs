using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenuManager : MonoBehaviour
{
    [Header("Setup")]
    public Registry RegistryInstance;

    [Header("Language Settings")]
    public Image SelectedLanguageButton;

    public Vector3[] LanguageButtonPositions;

    [Header("Misc")]
    public Canvas MenuCanvas;

    [Header("Translation")]
    public TMP_Text TitleText;

    public TMP_Text LanguageSubtitleText;

    private void Start()
    {
        UpdateLanguage();
        MenuCanvas.sortingOrder = 1; // Ensure the settings menu is rendered above the main menu
        MenuCanvas.worldCamera = Camera.main;
    }

    // Update is called once per frame
    private void Update()
    {
    }

    private void LateUpdate()
    {
        if (RegistryInstance.ChangeLanguage)
        {
            RegistryInstance.ChangeLanguage = false;
        }
    }

    private void UpdateLanguage()
    {
        if (RegistryInstance.Language == Constants.LANGUAGE_ENGLISH)
        {
            TitleText.text = "Settings";
            LanguageSubtitleText.text = "Language";
        }
        else if (RegistryInstance.Language == Constants.LANGUAGE_POLISH)
        {
            TitleText.text = "Ustawienia";
            LanguageSubtitleText.text = "Język";
        }
    }

    public void On_UK_LanguageButtonClicked()
    {
        SelectedLanguageButton.transform.localPosition = LanguageButtonPositions[0];
        RegistryInstance.Language = Constants.LANGUAGE_ENGLISH;
        RegistryInstance.ChangeLanguage = true;
        UpdateLanguage();
    }

    public void On_PL_LanguageButtonClicked()
    {
        SelectedLanguageButton.transform.localPosition = LanguageButtonPositions[1];
        RegistryInstance.Language = Constants.LANGUAGE_POLISH;
        RegistryInstance.ChangeLanguage = true;
        UpdateLanguage();
    }
}