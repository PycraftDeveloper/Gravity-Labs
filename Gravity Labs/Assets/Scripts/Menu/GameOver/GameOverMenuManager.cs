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

    public float HorizontalOffset = 0;

    [Header("Ads")]
    public GameObject AdsPannelInstance;

    [HideInInspector] public Camera AdCamera;
    [HideInInspector] public Camera MainCamera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        MenuCanvas.sortingOrder = 2; // Ensure the settings menu is rendered above the main menu
        MenuCanvas.worldCamera = Camera.main;
        MenuCanvas.planeDistance = 1;
    }

    private IEnumerator ReviveButtonCoroutine(AdManager AdManagerInstance)
    {
        yield return null;
        yield return null;

        yield return new WaitForSeconds((float)AdManagerInstance.VideoPlayerInstance.clip.length);

        Destroy(gameObject);

        // Revive here
        RegistryInstance.PlayerManagerInstance.Dead = false;
        RegistryInstance.PlayerManagerInstance.MaxShieldHealth += 3;
        RegistryInstance.PlayerManagerInstance.ShieldHealth += 3;
        RegistryInstance.PlayerManagerInstance.UpdateShieldColor();
    }

    private IEnumerator BackButtonCoroutine(AdManager AdManagerInstance)
    {
        yield return null;
        yield return null;

        yield return new WaitForSeconds((float)AdManagerInstance.VideoPlayerInstance.clip.length);

        SceneManager.LoadScene("Menu");
    }

    private IEnumerator ReplayButtonCoroutine(AdManager AdManagerInstance)
    {
        yield return null;
        yield return null;

        yield return new WaitForSeconds((float)AdManagerInstance.VideoPlayerInstance.clip.length);

        SceneManager.LoadScene("Game");
    }

    public void OnReviveButtonClicked()
    {
        if (RegistryInstance.DidPayToRemoveAds)
        {
            Destroy(gameObject);

            // More revival logic here...
            RegistryInstance.PlayerManagerInstance.Dead = false;
            RegistryInstance.PlayerManagerInstance.MaxShieldHealth += 3;
            RegistryInstance.PlayerManagerInstance.ShieldHealth += 3;
            RegistryInstance.PlayerManagerInstance.UpdateShieldColor();
        }
        else
        {
            // Show AD
            AdManager AdManagerInstance = Instantiate(AdsPannelInstance).GetComponent<AdManager>();
            AdManagerInstance.AdCamera = AdCamera;
            AdManagerInstance.MainCamera = MainCamera;
            AdManagerInstance.IsSkippable = false;

            StartCoroutine(ReviveButtonCoroutine(AdManagerInstance));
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
            AdManager AdManagerInstance = Instantiate(AdsPannelInstance).GetComponent<AdManager>();
            AdManagerInstance.AdCamera = AdCamera;
            AdManagerInstance.MainCamera = MainCamera;

            StartCoroutine(BackButtonCoroutine(AdManagerInstance));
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
            AdManager AdManagerInstance = Instantiate(AdsPannelInstance).GetComponent<AdManager>();
            AdManagerInstance.AdCamera = AdCamera;
            AdManagerInstance.MainCamera = MainCamera;

            StartCoroutine(ReplayButtonCoroutine(AdManagerInstance));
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