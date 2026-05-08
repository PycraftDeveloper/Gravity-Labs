using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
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
    public string Mode;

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

        if (VideoPlayerInstance.clip != null)
        {
            VideoLength = (float)VideoPlayerInstance.clip.length;
        }
        else
        {
            VideoLength = 60.0f;
        }

        SkipButton.SetActive(false);

        RegistryInstance.AdsDisplaying = true;
    }

    public void Setup()
    {
        if (IsSkippable)
        {
            StartCoroutine(WaitToShowSkipButton());
        }
    }

    public void SetupForBack()
    {
        if (IsSkippable)
        {
            StartCoroutine(WaitToShowSkipButton());
        }
    }

    public void SetupForReplay()
    {
        if (IsSkippable)
        {
            StartCoroutine(WaitToShowSkipButton());
        }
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
            Application.OpenURL("https://play.google.com/store/apps/details?id=com.FlattJadeStudios.com.GourmetHeaven");
        }
    }

    public void OnVideoFinished()
    {
        RegistryInstance.AdsDisplaying = false;

        AdCamera.cullingMask = 0; // render ad 0
        AdCamera.depth = -2; // render ad
        MainCamera.backgroundColor = Color.white;
        MainCamera.cullingMask = ~0; // render everything

        if (Mode == Constants.AD_REPLAY)
        {
            SceneManager.LoadScene("Game");
        }
        else if (Mode == Constants.AD_REVIVE)
        {
            // Revive here
            RegistryInstance.PlayerManagerInstance.Respawn();
        }
        else
        {
            SceneManager.LoadScene("Menu");
        }

        Destroy(gameObject);
    }
}