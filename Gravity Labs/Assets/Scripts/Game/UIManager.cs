using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class UIManager : LocalizedTextApplier
{
    [Header("UI Elements")]
    public TMP_Text DistanceText;

    public TMP_Text JumpLimiterText;

    [Header("UI")]
    public GameObject UI;

    [Header("Pause Menu")]
    public GameObject PauseMenu;

    [Header("Settings Menu")]
    public GameObject SettingsMenu;
    private GameObject SettingsMenuInstance;

    [Header("Ads")]
    public GameObject AdsPanelInstance;

    public Camera AdCamera;
    public Camera MainCamera;

    [Header("Power Up Display")]
    public GameObject ShieldPowerUpIcon;

    public TMP_Text ShieldUsesText;

    public GameObject SpeedUpPowerUpIcon;
    public TMP_Text SpeedUpUsesText;
    public GameObject SpeedDownPowerUpIcon;
    public GameObject ShakePowerUpIcon;

    private List<int> Positions = new List<int>() { -751, -630, -509, -389 };
    private List<GameObject> PowerUpOrder = new List<GameObject>();

    private void Start()
    {
        Time.timeScale = 1;
        PauseMenu.SetActive(false);
    }

    // Update is called once per frame
    private new void Update()
    {
        base.Update();

        if (RegistryInstance != null && RegistryInstance.PlayerManagerInstance != null)
        {
            UI.SetActive(!RegistryInstance.PlayerManagerInstance.Dead);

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

        if (Input.GetKeyDown(KeyCode.Escape) && !RegistryInstance.PlayerManagerInstance.Dead)
        {
            if (Time.timeScale == 1)
            {
                OnPauseButtonClicked();
            }
            else
            {
                OnResumeButtonClicked();
            }
        }

        if (RegistryInstance.PlayerManagerInstance != null)
        {
            if (RegistryInstance.PlayerManagerInstance.ShieldHealth > 0)
            {
                if (!PowerUpOrder.Contains(ShieldPowerUpIcon))
                {
                    PowerUpOrder.Add(ShieldPowerUpIcon);
                    ShieldPowerUpIcon.SetActive(true);
                }
                ShieldUsesText.text = $"x{RegistryInstance.PlayerManagerInstance.ShieldHealth}";
            }

            if (RegistryInstance.PlayerManagerInstance.ShieldHealth <= 0 && PowerUpOrder.Contains(ShieldPowerUpIcon))
            {
                PowerUpOrder.Remove(ShieldPowerUpIcon);
                ShieldPowerUpIcon.SetActive(false);
            }

            if (RegistryInstance.PlayerManagerInstance.DoShake && !PowerUpOrder.Contains(ShakePowerUpIcon))
            {
                PowerUpOrder.Add(ShakePowerUpIcon);
                ShakePowerUpIcon.SetActive(true);
            }

            if (!RegistryInstance.PlayerManagerInstance.DoShake && PowerUpOrder.Contains(ShakePowerUpIcon))
            {
                PowerUpOrder.Remove(ShakePowerUpIcon);
                ShakePowerUpIcon.SetActive(false);
            }

            if (RegistryInstance.PlayerManagerInstance.DoSlow && !PowerUpOrder.Contains(SpeedDownPowerUpIcon))
            {
                PowerUpOrder.Add(SpeedDownPowerUpIcon);
                SpeedDownPowerUpIcon.SetActive(true);
            }

            if (!RegistryInstance.PlayerManagerInstance.DoSlow && PowerUpOrder.Contains(SpeedDownPowerUpIcon))
            {
                PowerUpOrder.Remove(SpeedDownPowerUpIcon);
                SpeedDownPowerUpIcon.SetActive(false);
            }

            if (RegistryInstance.PlayerManagerInstance.DoSpeed)
            {
                if (!PowerUpOrder.Contains(SpeedUpPowerUpIcon))
                {
                    PowerUpOrder.Add(SpeedUpPowerUpIcon);
                    SpeedUpPowerUpIcon.SetActive(true);
                }

                SpeedUpUsesText.text = $"x{RegistryInstance.PlayerManagerInstance.SpeedUpScale.ToString("N1")}";
            }

            if (!RegistryInstance.PlayerManagerInstance.DoSpeed && PowerUpOrder.Contains(SpeedUpPowerUpIcon))
            {
                PowerUpOrder.Remove(SpeedUpPowerUpIcon);
                SpeedUpPowerUpIcon.SetActive(false);
            }
        }

        int index = 0;
        foreach (GameObject PowerUpIcon in PowerUpOrder)
        {
            if (PowerUpIcon != null)
            {
                PowerUpIcon.GetComponent<RectTransform>().anchoredPosition = new Vector2(Positions[index], 452);
                index++;
            }
        }
    }

    private void OnApplicationFocus(bool focus)
    {
        if (!focus && RegistryInstance.PlayerManagerInstance != null && !RegistryInstance.PlayerManagerInstance.Dead)
        {
            OnPauseButtonClicked();
        }
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause && RegistryInstance.PlayerManagerInstance != null && !RegistryInstance.PlayerManagerInstance.Dead)
        {
            OnPauseButtonClicked();
        }
    }

    public void OnPauseButtonClicked()
    {
        UI.SetActive(false);
        PauseMenu.SetActive(true);
        Time.timeScale = 0;
        RegistryInstance.AudioManagerInstance.PlayClickSound();
        if (SettingsMenuInstance != null)
        {
            Destroy(SettingsMenuInstance);
        }
    }

    public void OnResumeButtonClicked()
    {
        UI.SetActive(true);
        PauseMenu.SetActive(false);
        Time.timeScale = 1;
        RegistryInstance.AudioManagerInstance.PlayClickSound();

        if (SettingsMenuInstance != null)
        {
            Destroy(SettingsMenuInstance);
        }
    }

    public void OnSettingsButtonClicked()
    {
        if (SettingsMenuInstance != null)
        {
            Destroy(SettingsMenuInstance);
        }

        SettingsMenuInstance = Instantiate(SettingsMenu);
        RegistryInstance.AudioManagerInstance.PlayClickSound();
    }

    public void OnMainMenuButtonClicked()
    {
        Time.timeScale = 1;

        if (RegistryInstance.DidPayToRemoveAds && Random.Range(0, 3) == 0)
        {
            AdManager AdManagerInstance = Instantiate(AdsPanelInstance).GetComponent<AdManager>();
            AdManagerInstance.AdCamera = AdCamera;
            AdManagerInstance.MainCamera = MainCamera;
            AdManagerInstance.IsSkippable = true;
            AdManagerInstance.Mode = Constants.AD_BACK;

            AdManagerInstance.Setup();

            Destroy(this.gameObject);
        }
        else
        {
            SceneManager.LoadScene("Menu");
        }
        RegistryInstance.AudioManagerInstance.PlayClickSound();
    }
}