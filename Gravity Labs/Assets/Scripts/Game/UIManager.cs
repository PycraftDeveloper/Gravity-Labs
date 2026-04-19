using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("Setup")]
    public Registry RegistryInstance;

    [Header("UI Elements")]
    public TMP_Text DistanceText;

    public TMP_Text JumpLimiterText;
    public GameObject BackgroundImage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
    }

    // Update is called once per frame
    private void Update()
    {
        if (RegistryInstance != null && RegistryInstance.PlayerManagerInstance != null)
        {
            DistanceText.gameObject.SetActive(!RegistryInstance.PlayerManagerInstance.Dead);
            JumpLimiterText.gameObject.SetActive(!RegistryInstance.PlayerManagerInstance.Dead);
            BackgroundImage.SetActive(!RegistryInstance.PlayerManagerInstance.Dead);

            DistanceText.text = "" + (Mathf.Round(RegistryInstance.PlayerManagerInstance.transform.position.z * 10) / 30.0f).ToString("N1") + " m";

            if (RegistryInstance.Language == Constants.LANGUAGE_ENGLISH)
            {
                JumpLimiterText.text = "Available Jumps: " + RegistryInstance.PlayerManagerInstance.AvailableJumps + "/10";
            }
            else
            {
                JumpLimiterText.text = "Dostępne Skoki: " + RegistryInstance.PlayerManagerInstance.AvailableJumps + "/10";
            }
        }
    }
}