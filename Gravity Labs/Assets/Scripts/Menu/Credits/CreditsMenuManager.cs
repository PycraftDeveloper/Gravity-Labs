using UnityEngine;

public class CreditsMenuManager : LocalizedTextApplier
{
    [Header("Misc")]
    public Canvas MenuCanvas;

    private void Start()
    {
        MenuCanvas.sortingOrder = 2; // Ensure the settings menu is rendered above the main menu
        MenuCanvas.worldCamera = Camera.main;
    }

    protected override void Update()
    {
        base.Update();
    }

    public void OnBackButtonClick()
    {
        Destroy(gameObject);
        RegistryInstance.AudioManagerInstance.PlayClickSound();
    }
}