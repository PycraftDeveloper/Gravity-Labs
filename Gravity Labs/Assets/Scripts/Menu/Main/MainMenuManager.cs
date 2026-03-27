using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.UI;

public class MainMenuManager : LocalizedTextApplier
{
    [Header("Menu Prefabs")]
    public GameObject SettingsMenuPrefab;

    public GameObject ShopMenuPrefab;

    [Header("Background Tracks")]
    public Transform TrackOne;

    public Transform TrackTwo;
    public Transform TrackThree;

    public List<Sprite> Buildings;
    public List<int> BuildingsHeightOffset;

    [Header("Misc")]
    public Canvas MenuCanvas;

    private void Awake()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        QualitySettings.vSyncCount = 0;     // Disable VSync on mobile
        Application.targetFrameRate = 60;   // Lock to 60 FPS
#else
        Application.targetFrameRate = -1;   // Use platform default
        QualitySettings.vSyncCount = 1;     // Enable VSync on PC
#endif
    }

    private void Start()
    {
        MenuCanvas.worldCamera = Camera.main;

        for (int i = 0; i < 1; i++)
        {
            GameObject Building = new GameObject("Building", typeof(RectTransform));
            Image BuildingImage = Building.AddComponent<Image>();
            int BuildingIndex = Random.Range(0, Buildings.Count);
            BuildingImage.sprite = Buildings[BuildingIndex];
            BuildingImage.SetNativeSize();
            Building.transform.SetParent(TrackOne, false);
            Building.transform.localScale = Vector3.one * 13;
            Building.transform.localPosition = new Vector3(0, BuildingsHeightOffset[BuildingIndex], 0);
            //Building.transform.localRotation = Quaternion.identity;
            Debug.Log(BuildingIndex);
        }
    }

    public void OnPlayButtonClick()
    {
        SceneManager.LoadScene("Game");
    }

    public void OnSettingsButtonClick()
    {
        GameObject NewMenuInstance = Instantiate(SettingsMenuPrefab);
    }

    public void OnShopButtonClick()
    {
        GameObject NewMenuInstance = Instantiate(ShopMenuPrefab);
    }

    public void OnQuitButtonClick()
    {
        SavedDataManager SavedDataManagerInstance = new SavedDataManager();
        SavedDataManagerInstance.RegistryInstance = RegistryInstance;
        SavedDataManagerInstance.Save();
        SavedDataManagerInstance = null;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}