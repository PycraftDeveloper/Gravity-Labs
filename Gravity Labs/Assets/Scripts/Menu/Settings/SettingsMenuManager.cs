using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsMenuManager : LocalizedTextApplier
{
    [Header("Language Settings")]
    public Image SelectedLanguageButton;

    public Vector3[] LanguageButtonPositions;

    [Header("Photosensitivity Settings")]
    public TMP_Text PhotosensitivityOnText;

    public TMP_Text PhotosensitivityOffText;

    [Header("Music Volume")]
    public TMP_Text Music_PercentageText;

    public Slider Music_Slider;

    [Header("SFX Volume")]
    public TMP_Text SFX_PercentageText;

    public Slider SFX_Slider;

    [Header("Version Details")]
    public TMP_Text VersionDetails;

    [Header("Misc")]
    public Canvas MenuCanvas;

    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "Game")
        {
            MenuCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            MenuCanvas.sortingOrder = 32767;
        }
        else
        {
            MenuCanvas.sortingOrder = 2; // Ensure the settings menu is rendered above the main menu
            MenuCanvas.worldCamera = Camera.main;
        }

        if (RegistryInstance.Language == Constants.LANGUAGE_ENGLISH)
        {
            SelectedLanguageButton.transform.localPosition = LanguageButtonPositions[0];
        }
        else
        {
            SelectedLanguageButton.transform.localPosition = LanguageButtonPositions[1];
        }

        Music_Slider.value = RegistryInstance.Music_Volume;
        SFX_Slider.value = RegistryInstance.SFX_Volume;

#if UNITY_EDITOR
        VersionDetails.text = "Version: EDITOR";
#elif UNITY_ANDROID
        VersionDetails.text = "Version: " + Application.version;
#endif
    }

    private new void Update()
    {
        base.Update();

        float red = Mathf.PerlinNoise1D(Time.time * 0.75f);
        float green = Mathf.PerlinNoise1D((Time.time * 0.75f) + 100);
        float blue = Mathf.PerlinNoise1D((Time.time * 0.75f) + 200);

        float ColorOffset = Mathf.Min(red, green, blue) * 0.5f;
        red -= ColorOffset;
        green -= ColorOffset;
        blue -= ColorOffset;

        Color SelectionColor = new Color(
            red,
            green,
            blue,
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

        RegistryInstance.Music_Volume = Music_Slider.value;
        Music_PercentageText.text = ((int)(RegistryInstance.Music_Volume * 100)).ToString() + " %";

        RegistryInstance.SFX_Volume = SFX_Slider.value;
        SFX_PercentageText.text = ((int)(RegistryInstance.SFX_Volume * 100)).ToString() + " %";
    }

    public void OnBackButtonClicked()
    {
        Destroy(gameObject);
        RegistryInstance.AudioManagerInstance.PlayClickSound();
    }

    public void OnResetButtonClicked()
    {
        RegistryInstance.Language = Constants.LANGUAGE_ENGLISH;
        RegistryInstance.PhotosensitivityMode = true;
        RegistryInstance.Money = 0;
        RegistryInstance.MoneyEarned = 0;
        RegistryInstance.DidPayToRemoveAds = false;
        RegistryInstance.LoadedSave = false;
        RegistryInstance.Music_Volume = 0.5f;
        RegistryInstance.SFX_Volume = 0.75f;
        RegistryInstance.HighScore = 0;
        RegistryInstance.CachedLeaderboardData = new List<LeaderboardElement>();
        RegistryInstance.PlayerName = null;
        RegistryInstance.PlayerManagerInstance = null;
        RegistryInstance.NoticeShownToUsers = false;
        RegistryInstance.MaxDistance = 0;
        RegistryInstance.ObstacleMode = Constants.NO_OVERRIDE;
        RegistryInstance.PurchasedItems = new List<string>() { Constants.SHOP_RED_SKIN };
        RegistryInstance.SelectedTrail = Constants.SHOP_NO_TRAIL;
        RegistryInstance.SelectedSkin = Constants.SHOP_RED_SKIN;
        RegistryInstance.AudioManagerInstance.PlayClickSound();

        Music_Slider.value = RegistryInstance.Music_Volume;
        SFX_Slider.value = RegistryInstance.SFX_Volume;
    }

    public void OnPhotosensitivitySwapButtonClicked()
    {
        RegistryInstance.PhotosensitivityMode = !RegistryInstance.PhotosensitivityMode;
        RegistryInstance.AudioManagerInstance.PlayClickSound();
    }

    public void On_UK_LanguageButtonClicked()
    {
        SelectedLanguageButton.transform.localPosition = LanguageButtonPositions[0];
        RegistryInstance.Language = Constants.LANGUAGE_ENGLISH;
        RegistryInstance.AudioManagerInstance.PlayClickSound();
    }

    public void On_PL_LanguageButtonClicked()
    {
        SelectedLanguageButton.transform.localPosition = LanguageButtonPositions[1];
        RegistryInstance.Language = Constants.LANGUAGE_POLISH;
        RegistryInstance.AudioManagerInstance.PlayClickSound();
    }
}