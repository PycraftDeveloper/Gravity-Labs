using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenuManager : LocalizedTextApplier
{
    [Header("Language Settings")]
    public Image SelectedLanguageButton;

    public Vector3[] LanguageButtonPositions;

    [Header("Misc")]
    public Canvas MenuCanvas;

    private void Start()
    {
        MenuCanvas.sortingOrder = 1; // Ensure the settings menu is rendered above the main menu
        MenuCanvas.worldCamera = Camera.main;

        if (RegistryInstance.Language == Constants.LANGUAGE_ENGLISH)
        {
            SelectedLanguageButton.transform.localPosition = LanguageButtonPositions[0];
        }
        else
        {
            SelectedLanguageButton.transform.localPosition = LanguageButtonPositions[1];
        }
    }

    public void On_UK_LanguageButtonClicked()
    {
        SelectedLanguageButton.transform.localPosition = LanguageButtonPositions[0];
        RegistryInstance.Language = Constants.LANGUAGE_ENGLISH;
    }

    public void On_PL_LanguageButtonClicked()
    {
        SelectedLanguageButton.transform.localPosition = LanguageButtonPositions[1];
        RegistryInstance.Language = Constants.LANGUAGE_POLISH;
    }
}