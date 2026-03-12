using UnityEngine;

public class AdManager : MonoBehaviour
{
    [Header("Video Properties")]
    public float VideoLength = 77; // Seconds

    [Header("Misc")]
    public Canvas MenuCanvas;

    [HideInInspector] public Camera AdCamera;
    [HideInInspector] public Camera MainCamera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        MenuCanvas.sortingOrder = 2; // Ensure the settings menu is rendered above the main menu
        MenuCanvas.worldCamera = AdCamera;
        MenuCanvas.planeDistance = 1;

        MainCamera.backgroundColor = Color.black;
        MainCamera.cullingMask = 0; // render nothing
        AdCamera.cullingMask = ~0; // render ad
        AdCamera.depth = 0; // render ad
    }

    // Update is called once per frame
    private void Update()
    {
        VideoLength -= Time.deltaTime;
        if (VideoLength < 0)
        {
            OnVideoFinished();
        }
    }

    public void OnClicked()
    {
        print("Clicked!");
    }

    public void OnVideoFinished()
    {
        AdCamera.cullingMask = 0; // render ad
        AdCamera.depth = -2; // render ad
        MainCamera.backgroundColor = Color.white;
        MainCamera.cullingMask = ~0; // render everything
        Destroy(gameObject);
    }
}