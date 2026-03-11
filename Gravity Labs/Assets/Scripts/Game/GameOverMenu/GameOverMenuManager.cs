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

    public Image MoneyIcon;

    [Header("Ads")]
    public GameObject AdsPannelInstance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        MenuCanvas.sortingOrder = 2; // Ensure the settings menu is rendered above the main menu
        MenuCanvas.worldCamera = Camera.main;
        MenuCanvas.planeDistance = 1;
    }

    public void OnReviveButtonClicked()
    {
        if (RegistryInstance.DidPayToRemoveAds)
        {
            Destroy(gameObject);
            // More revival logic here...
        }
        else
        {
            // Show AD
            Instantiate(AdsPannelInstance);
        }
    }

    public void OnBackButtonClicked()
    {
        if (RegistryInstance.DidPayToRemoveAds)
        {
            SceneManager.LoadScene("Menu");
        }
        else
        {
            // Show AD
            Instantiate(AdsPannelInstance);
        }
    }

    public void OnReplayButtonClicked()
    {
        if (RegistryInstance.DidPayToRemoveAds)
        {
            SceneManager.LoadScene("Game");
        }
        else
        {
            // Show AD
            Instantiate(AdsPannelInstance);
        }
    }

    // Update is called once per frame
    private new void Update()
    {
        base.Update();

        string moneyString = RegistryInstance.MoneyEarned.ToString();
        MoneyText.text = moneyString;

        float textWidth = MoneyText.GetPreferredValues(moneyString).x;
        print(textWidth);
        float iconWidth = 45.0f;

        float totalWidth = iconWidth + textWidth;
        float halfTotal = totalWidth * 0.5f;

        float x = -halfTotal;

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
    }
}