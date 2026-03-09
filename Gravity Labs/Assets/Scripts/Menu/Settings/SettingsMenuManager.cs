using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenuManager : LocalizedTextApplier
{
    [Header("Language Settings")]
    public Image SelectedLanguageButton;

    public Vector3[] LanguageButtonPositions;

    [Header("Photosensitivity Settings")]
    public TMP_Text PhotosensitivityOnText;

    public TMP_Text PhotosensitivityOffText;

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
    }

    private new void Update()
    {
        base.Update();

        Color SelectionColor = new Color(
            Mathf.PerlinNoise1D((Time.time * 0.5f)) * 2,
            Mathf.PerlinNoise1D((Time.time * 0.5f) + 100) * 2,
            Mathf.PerlinNoise1D((Time.time * 0.5f) + 200) * 2,
            1.0f);

        SelectedLanguageButton.color = SelectionColor;

        if (RegistryInstance.PhotosensitivityMode)
        {
            PhotosensitivityOnText.color = SelectionColor;
            PhotosensitivityOffText.color = Color.black;
        }
        else
        {
            PhotosensitivityOffText.color = SelectionColor;
            PhotosensitivityOnText.color = Color.black;
        }
    }

    public void OnBackButtonClicked()
    {
        Destroy(gameObject);
    }

    public void OnPhotosensitivitySwapButtonClicked()
    {
        RegistryInstance.PhotosensitivityMode = !RegistryInstance.PhotosensitivityMode;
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