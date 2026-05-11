using TMPro;
using UnityEngine;

[ExecuteAlways]
public class SkinShopItem : MonoBehaviour
{
    [Header("Setup")]
    public Registry RegistryInstance;

    [Header("Shop Item Configuration")]
    public string SkinID;

    public TMP_Text PriceDisplay;
    public int Price = 2500;

    [Header("SFX")]
    public OneShotSetup MoneyJangleSound;

    public void Update()
    {
        if (RegistryInstance.PurchasedItems.Contains(SkinID))
        {
            if (RegistryInstance.SelectedSkin == SkinID)
            {
                PriceDisplay.text = "Selected";
            }
            else
            {
                PriceDisplay.text = "Purchased";
            }
        }
        else
        {
            PriceDisplay.text = Price.ToString("N0");

            if (RegistryInstance.Money < Price)
            {
                PriceDisplay.color = Color.red;
            }
            else
            {
                PriceDisplay.color = Color.black;
            }
        }
    }

    public void OnClick()
    {
        if (RegistryInstance.PurchasedItems.Contains(SkinID))
        {
            RegistryInstance.SelectedSkin = SkinID;
        }
        else
        {
            if (RegistryInstance.Money >= Price)
            {
                RegistryInstance.Money -= Price;
                RegistryInstance.SelectedSkin = SkinID;
                RegistryInstance.PurchasedItems.Add(SkinID);

                RegistryInstance.AudioManagerInstance.PlayExtendedOneShot(MoneyJangleSound);
            }
        }
    }
}