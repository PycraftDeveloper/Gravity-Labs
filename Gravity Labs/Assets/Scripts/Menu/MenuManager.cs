using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public Registry RegistryInstance;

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
    }
}