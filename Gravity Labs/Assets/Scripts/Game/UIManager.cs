using TMPro;
using UnityEngine;

public class UIManager : LocalizedTextApplier
{
    public TMP_Text DistanceText;
    public TMP_Text JumpLimiterText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    protected override void Update()
    {
        if (RegistryInstance != null && RegistryInstance.PlayerManagerInstance != null)
        {
            DistanceText.gameObject.SetActive(!RegistryInstance.PlayerManagerInstance.Dead);
            JumpLimiterText.gameObject.SetActive(!RegistryInstance.PlayerManagerInstance.Dead);

            DistanceText.text = "" + (Mathf.Round(RegistryInstance.PlayerManagerInstance.transform.position.z * 10) / 30.0f).ToString("N1") + " m";
            JumpLimiterText.text = " Available Jumps: " + RegistryInstance.PlayerManagerInstance.AvailableJumps + "/10";
        }
    }
}
