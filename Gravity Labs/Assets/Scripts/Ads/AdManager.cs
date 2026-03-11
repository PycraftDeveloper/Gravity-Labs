using UnityEngine;

public class AdManager : MonoBehaviour
{
    [Header("Misc")]
    public Canvas MenuCanvas;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        MenuCanvas.sortingOrder = 2; // Ensure the settings menu is rendered above the main menu
        MenuCanvas.worldCamera = Camera.main;
        MenuCanvas.planeDistance = 1;
    }

    // Update is called once per frame
    private void Update()
    {
    }

    public void OnClicked()
    {
        print("Clicked!");
    }
}