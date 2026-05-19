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
    public int Price = 2500;

    [Header("SFX")]
    public OneShotSetup MoneyJangleSound;

    public void Update()
    {
        if (RegistryInstance.PurchasedItems.Contains(TrailID))
        {
            PriceDisplay.color = Color.black;
            if (RegistryInstance.SelectedTrail == TrailID)
            {
                if (RegistryInstance.Language == Constants.LANGUAGE_ENGLISH)
                {
                    PriceDisplay.text = "Selected";
                }
                else
                {
                    PriceDisplay.text = "Wybrany";
                }
            }
            else
            {
                if (RegistryInstance.Language == Constants.LANGUAGE_ENGLISH)
                {
                    PriceDisplay.text = "Purchased";
                }
                else
                {
                    PriceDisplay.text = "Kupiony";
                }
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
            if (RegistryInstance.Money >= Price)
            {
                RegistryInstance.Money -= Price;
                RegistryInstance.SelectedTrail = TrailID;
                RegistryInstance.PurchasedItems.Add(TrailID);

                RegistryInstance.AudioManagerInstance.PlayExtendedOneShot(MoneyJangleSound);
            }
        }
    }
}