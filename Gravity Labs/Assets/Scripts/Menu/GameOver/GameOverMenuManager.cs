using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverMenu : LocalizedTextApplier
{
    [Header("Misc")]
    public Canvas MenuCanvas;

    [Header("Results")]
    public TMP_Text MoneyText;

    public TMP_Text MoneyAddedText;

    public Image MoneyIcon;
    public Image MoneyAddedIcon;
    public TMP_Text ScoreText;

    public float HorizontalOffset = 0;

    [Header("Ads")]
    public GameObject AdsPanelInstance;

    [HideInInspector] public Camera AdCamera;
    [HideInInspector] public Camera MainCamera;

    private bool DontDisplayAds;

    [Header("UI")]
    public Button ReviveButton;

    public TMP_Text ReviveButtonText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        DontDisplayAds = RegistryInstance.DidPayToRemoveAds;

        MenuCanvas.sortingOrder = 2; // Ensure the settings menu is rendered above the main menu
        MenuCanvas.worldCamera = Camera.main;
        MenuCanvas.planeDistance = 1;

        RegistryInstance.PlayerManagerInstance.NumberOfRespawns--;
        RegistryInstance.PlayerManagerInstance.AdFreeRespawns--;

        if (RegistryInstance.Language == Constants.LANGUAGE_ENGLISH)
        {
            ScoreText.text = "Score: " + RegistryInstance.CurrentHighScore.ToString("N0");
        }
        else
        {
            ScoreText.text = "Wynik: " + RegistryInstance.CurrentHighScore.ToString("N0");
        }

        if (RegistryInstance.PlayerManagerInstance.NumberOfRespawns < 0)
        {
            ReviveButton.interactable = false;
        }

        if (RegistryInstance.PlayerManagerInstance.AdFreeRespawns >= 0 && RegistryInstance.DidPayToRemoveAds)
        {
            if (RegistryInstance.Language == Constants.LANGUAGE_ENGLISH)
            {
                ReviveButtonText.text = "Revive for free!";
            }
            else if (RegistryInstance.Language == Constants.LANGUAGE_POLISH)
            {
                ReviveButtonText.text = "Ożywiaj za darmo!";
            }
        }
        else
        {
            if (RegistryInstance.PlayerManagerInstance.NumberOfRespawns >= 0)
            {
                DontDisplayAds = false;
                if (RegistryInstance.Language == Constants.LANGUAGE_ENGLISH)
                {
                    ReviveButtonText.text = "Watch AD to revive!";
                }
                else if (RegistryInstance.Language == Constants.LANGUAGE_POLISH)
                {
                    ReviveButtonText.text = "Obejrzyj, jak AD ożywia!";
                }
            }
            else
            {
                if (RegistryInstance.Language == Constants.LANGUAGE_ENGLISH)
                {
                    ReviveButtonText.text = "No more revives left!";
                }
                else if (RegistryInstance.Language == Constants.LANGUAGE_POLISH)
                {
                    ReviveButtonText.text = "Nie ma już więcej ożywień!";
                }
            }
        }
    }

    public void OnReviveButtonClicked()
    {
        RegistryInstance.AudioManagerInstance.PlayClickSound();

        Destroy(gameObject);
        if (DontDisplayAds)
        {
            // More revival logic here...
            RegistryInstance.PlayerManagerInstance.Respawn();
        }
        else
        {
            // Show AD
            AdManager AdManagerInstance = Instantiate(AdsPanelInstance).GetComponent<AdManager>();
            AdManagerInstance.AdCamera = AdCamera;
            AdManagerInstance.MainCamera = MainCamera;
            AdManagerInstance.IsSkippable = false;
            AdManagerInstance.Mode = Constants.AD_REVIVE;

            AdManagerInstance.Setup();
        }
    }

    public void OnBackButtonClicked()
    {
        RegistryInstance.Money += RegistryInstance.MoneyEarned;
        RegistryInstance.AudioManagerInstance.PlayClickSound();

        Destroy(gameObject);
        if (RegistryInstance.DidPayToRemoveAds || Random.Range(0, 2) == 0)
        {
            SceneManager.LoadScene("Menu");
        }
        else
        {
            // Show AD
            AdManager AdManagerInstance = Instantiate(AdsPanelInstance).GetComponent<AdManager>();
            AdManagerInstance.AdCamera = AdCamera;
            AdManagerInstance.MainCamera = MainCamera;
            AdManagerInstance.IsSkippable = true;
            AdManagerInstance.Mode = Constants.AD_BACK;

            AdManagerInstance.Setup();
        }
    }

    public void OnReplayButtonClicked()
    {
        RegistryInstance.Money += RegistryInstance.MoneyEarned;
        RegistryInstance.AudioManagerInstance.PlayClickSound();

        Destroy(gameObject);
        if (RegistryInstance.DidPayToRemoveAds || Random.Range(0, 2) == 0)
        {
            SceneManager.LoadScene("Game");
        }
        else
        {
            // Show AD
            AdManager AdManagerInstance = Instantiate(AdsPanelInstance).GetComponent<AdManager>();
            AdManagerInstance.AdCamera = AdCamera;
            AdManagerInstance.MainCamera = MainCamera;
            AdManagerInstance.IsSkippable = true;
            AdManagerInstance.Mode = Constants.AD_REPLAY;

            AdManagerInstance.Setup();
        }
    }

    // Update is called once per frame
    private new void Update()
    {
        base.Update();

        // Money
        string moneyString = RegistryInstance.Money.ToString("N0");
        MoneyText.text = moneyString;

        float textWidth = MoneyText.GetPreferredValues(moneyString).x;
        float iconWidth = 45.0f;

        float totalWidth = iconWidth + textWidth;
        float halfTotal = totalWidth * 0.5f;

        float x = -halfTotal + HorizontalOffset;

        // Icon (left)
        MoneyIcon.transform.localPosition = new Vector3(
            x,
            MoneyIcon.transform.localPosition.y,
            MoneyIcon.transform.localPosition.z
        );

        x += iconWidth; // Move right by the width of the icon

        // Text (right)
        MoneyText.transform.localPosition = new Vector3(
            x,
            MoneyText.transform.localPosition.y,
            MoneyText.transform.localPosition.z
        );

        // Money Added -------------------------------------------------------

        moneyString = "+ " + RegistryInstance.MoneyEarned.ToString("N0");
        MoneyAddedText.text = moneyString;

        textWidth = MoneyText.GetPreferredValues(moneyString).x;
        iconWidth = 21.0f;

        totalWidth = iconWidth + textWidth;
        halfTotal = totalWidth * 0.5f;

        x = -halfTotal + 50 + HorizontalOffset;

        // Icon (left)
        MoneyAddedIcon.transform.localPosition = new Vector3(
            x,
            MoneyAddedIcon.transform.localPosition.y,
            MoneyAddedIcon.transform.localPosition.z
        );

        x += iconWidth; // Move right by the width of the icon

        // Text (right)
        MoneyAddedText.transform.localPosition = new Vector3(
            x,
            MoneyAddedText.transform.localPosition.y,
            MoneyAddedText.transform.localPosition.z
        );
    }
}