using UnityEngine;

public class MenuManager : MonoBehaviour
{
    [Header("Setup")]
    public Registry RegistryInstance;

    [Header("Main Menu Prefab")]
    public GameObject MainMenuPrefab;

    [HideInInspector] public GameObject CurrentMenu;

    private void Awake()
    {
        RegistryInstance.MenuManagerInstance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        CurrentMenu = Instantiate(MainMenuPrefab);

        if (!RegistryInstance.LoadedSave)
        {
            RegistryInstance.LoadedSave = true;
            SavedDataManager SavedDataManagerInstance = new SavedDataManager();
            SavedDataManagerInstance.RegistryInstance = RegistryInstance;
            SavedDataManagerInstance.Load();
            SavedDataManagerInstance = null;
        }

        RegistryInstance.AdsDisplaying = false;
        Time.timeScale = 1.0f;
    }
}