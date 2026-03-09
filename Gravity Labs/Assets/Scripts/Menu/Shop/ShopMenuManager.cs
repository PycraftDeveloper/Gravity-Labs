using TMPro;
using UnityEngine;

public class ShopMenuManager : LocalizedTextApplier
{
    [Header("Monaaaaaaaaaaay")]
    public TMP_Text Money;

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

        Money.text = RegistryInstance.Money.ToString();
    }

    public void OnBackButtonClicked()
    {
        Destroy(gameObject);
    }
}