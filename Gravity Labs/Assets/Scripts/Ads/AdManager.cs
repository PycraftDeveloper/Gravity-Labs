using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class AdManager : MonoBehaviour
{
    [Header("Setup")]
    public Registry RegistryInstance;

    [Header("Skip Function")]
    public bool IsSkippable = true;

    public GameObject SkipButton;

    [Header("Video Clips")]
    public VideoClip[] English_ADs;

    public VideoClip[] Polish_ADs;
    private int AdIndex = 0;

    [Header("Video Player")]
    public VideoPlayer VideoPlayerInstance;

    [Header("Misc")]
    public Canvas MenuCanvas;

    private float VideoLength = 77; // Seconds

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

        AdIndex = Random.Range(0, 2);

        if (RegistryInstance.Language == Constants.LANGUAGE_ENGLISH)
        {
            VideoPlayerInstance.clip = English_ADs[AdIndex];
        }
        else
        {
            VideoPlayerInstance.clip = Polish_ADs[AdIndex];
        }

        VideoLength = (float)VideoPlayerInstance.clip.length;

        if (IsSkippable)
        {
            StartCoroutine(WaitToShowSkipButton());
        }

        SkipButton.SetActive(false);
    }

    private IEnumerator WaitToShowSkipButton()
    {
        yield return new WaitForSeconds(3.0f);
        SkipButton.SetActive(true);
    }

    public void OnSkipButtonClicked()
    {
        OnVideoFinished();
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
        if (AdIndex == 0)
        {
            Application.OpenURL("https://jebbbo.itch.io/");
        }
        else
        {
            Application.OpenURL("https://play.google.com/store/apps/details?id=com.flattjadestudios.com.GourmetHeaven");
        }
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