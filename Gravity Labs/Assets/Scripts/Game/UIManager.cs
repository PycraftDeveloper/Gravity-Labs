using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : LocalizedTextApplier
{
    [Header("UI Elements")]
    public TMP_Text DistanceText;

    public TMP_Text JumpLimiterText;
    public GameObject BackgroundImage;

    [Header("UI")]
    public GameObject UI;

    [Header("Pause Menu")]
    public GameObject PauseMenu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
    }

    // Update is called once per frame
    private new void Update()
    {
        base.Update();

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

    public void OnPauseButtonClicked()
    {
        UI.SetActive(false);
        PauseMenu.SetActive(true);
        Time.timeScale = 0;
    }

    public void OnResumeButtonClicked()
    {
        UI.SetActive(true);
        PauseMenu.SetActive(false);
        Time.timeScale = 1;
    }

    public void OnMainMenuButtonClicked()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Menu");
    }
}