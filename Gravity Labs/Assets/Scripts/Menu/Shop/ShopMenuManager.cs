using TMPro;
using UnityEngine;

public class ShopMenuManager : LocalizedTextApplier
{
    [Header("Monaaaaaaaaaaay")]
    public TMP_Text Money;

    [Header("Remove ADs Prompt")]
    public GameObject RemoveAds;

    [Header("SFX")]
    public OneShotSetup MoneyJangleSound;
    public OneShotSetup CardPaymentSound;

    [Header("Misc")]
    public Canvas MenuCanvas;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        MenuCanvas.sortingOrder = 2; // Ensure the settings menu is rendered above the main menu
        MenuCanvas.worldCamera = Camera.main;
    }

    // Update is called once per frame
    private new void Update()
    {
        base.Update();

        Money.text = RegistryInstance.Money.ToString("N0");

        RemoveAds.SetActive(!RegistryInstance.DidPayToRemoveAds);
    }

    public void OnBackButtonClicked()
    {
        Destroy(gameObject);
        RegistryInstance.AudioManagerInstance.PlayClickSound();
    }

    public void AddMoney(int MoneyAmountToAdd)
    {
        RegistryInstance.Money += MoneyAmountToAdd;
        RegistryInstance.AudioManagerInstance.PlayExtendedOneShot(MoneyJangleSound);
        RegistryInstance.AudioManagerInstance.PlayExtendedOneShot(CardPaymentSound);
    }

    public void PayToRemoveAds()
    {
        RegistryInstance.DidPayToRemoveAds = true;
        RegistryInstance.AudioManagerInstance.PlayExtendedOneShot(CardPaymentSound);
    }
}