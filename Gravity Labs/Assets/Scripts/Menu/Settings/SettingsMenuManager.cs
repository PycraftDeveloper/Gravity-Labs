using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenuManager : LocalizedTextApplier
{
    [Header("Language Settings")]
    public Image SelectedLanguageButton;

    public Vector3[] LanguageButtonPositions;

    [Header("Photosensitivity Settings")]
    public TMP_Text PhotosensitivitySelectorText;

    [Header("Misc")]
    public Canvas MenuCanvas;

    private void Start()
    {
        MenuCanvas.sortingOrder = 2; // Ensure the settings menu is rendered above the main menu
        MenuCanvas.worldCamera = Camera.main;

        if (RegistryInstance.Language == Constants.LANGUAGE_ENGLISH)
        {
            SelectedLanguageButton.transform.localPosition = LanguageButtonPositions[0];
        }
        else
        {
            SelectedLanguageButton.transform.localPosition = LanguageButtonPositions[1];
        }

        if (RegistryInstance.PhotosensitivityMode)
        {
            PhotosensitivitySelectorText.transform.position = Vector3.one;
        }
        else
        {
            PhotosensitivitySelectorText.transform.position = Vector3.one;
        }
    }

    private void Update()
    {
        base.Update();

        Color SelectionColor = new Color(
            Mathf.PerlinNoise1D(Time.time) * 2,
            Mathf.PerlinNoise1D(Time.time + 100) * 2,
            Mathf.PerlinNoise1D(Time.time + 200) * 2,
            1.0f);

        SelectedLanguageButton.color = SelectionColor;
    }

    public void OnBackButtonClicked()
    {
        Destroy(gameObject);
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