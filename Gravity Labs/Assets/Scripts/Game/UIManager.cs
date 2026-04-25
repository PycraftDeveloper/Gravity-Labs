using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : LocalizedTextApplier
{
    [Header("UI Elements")]
    public TMP_Text DistanceText;

    public TMP_Text JumpLimiterText;

    [Header("UI")]
    public GameObject UI;

    [Header("Pause Menu")]
    public GameObject PauseMenu;

    [Header("Ads")]
    public GameObject AdsPanelInstance;

    public Camera AdCamera;
    public Camera MainCamera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
    }

    private void OnApplicationFocus(bool focus)
    {
        if (!focus && !RegistryInstance.PlayerManagerInstance.Dead)
        {
            OnPauseButtonClicked();
        }
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause && !RegistryInstance.PlayerManagerInstance.Dead)
        {
            OnPauseButtonClicked();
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

        if (Random.Range(0, 3) == 0)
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
    }
}