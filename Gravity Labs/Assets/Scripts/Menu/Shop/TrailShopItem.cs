using TMPro;
using UnityEngine;

[ExecuteAlways]
public class TrailShopItem : MonoBehaviour
{
    [Header("Setup")]
    public Registry RegistryInstance;

    [Header("Shop Item Configuration")]
    public string TrailID;

    public TMP_Text PriceDisplay;

    [Header("SFX")]
    public OneShotSetup MoneyJangleSound;

    public void Update()
    {
        if (RegistryInstance.PurchasedItems.Contains(TrailID))
        {
            if (RegistryInstance.SelectedTrail == TrailID)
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
        if (RegistryInstance.PurchasedItems.Contains(TrailID))
        {
            if (RegistryInstance.SelectedTrail == TrailID)
            {
                RegistryInstance.SelectedTrail = Constants.SHOP_NO_TRAIL;
            }
            else
            {
                RegistryInstance.SelectedTrail = TrailID;
            }
        }
        else
        {
            if (RegistryInstance.Money >= 2500)
            {
                RegistryInstance.Money -= 2500;
                RegistryInstance.SelectedTrail = TrailID;
                RegistryInstance.PurchasedItems.Add(TrailID);

                RegistryInstance.AudioManagerInstance.PlayExtendedOneShot(MoneyJangleSound);
            }
        }
    }
}