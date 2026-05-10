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
            PriceDisplay.text = "2500";
        }
    }

    public void OnClick()
    {
        if (RegistryInstance.PurchasedItems.Contains(SkinID))
        {
            if (RegistryInstance.SelectedSkin == SkinID)
            {
                RegistryInstance.SelectedSkin = Constants.SHOP_NO_TRAIL;
            }
            else
            {
                RegistryInstance.SelectedSkin = SkinID;
            }
        }
        else
        {
            if (RegistryInstance.Money >= 2500)
            {
                RegistryInstance.Money -= 2500;
                RegistryInstance.SelectedSkin = SkinID;
                RegistryInstance.PurchasedItems.Add(SkinID);

                RegistryInstance.AudioManagerInstance.PlayExtendedOneShot(MoneyJangleSound);
            }
        }
    }
}