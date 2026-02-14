using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject MainMenuPrefab;

    [HideInInspector] public GameObject CurrentMenu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        CurrentMenu = Instantiate(MainMenuPrefab);
    }
}