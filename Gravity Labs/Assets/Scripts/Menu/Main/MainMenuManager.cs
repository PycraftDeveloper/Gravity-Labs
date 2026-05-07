using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.UI;

public class BuildingImage
{
    public Image image;
    public float xPerFrame;

    public BuildingImage(Image img, float xPerFrame)
    {
        this.image = img;
        this.xPerFrame = xPerFrame;
    }

    public void CustomUpdate()
    {
        var pos = image.rectTransform.anchoredPosition;
        pos.x += xPerFrame * Time.deltaTime;
        image.rectTransform.anchoredPosition = pos;

        Vector3 screenPos = RectTransformUtility.WorldToScreenPoint(
            Camera.main,
            image.rectTransform.position
        );

        if (screenPos.x > Screen.width + image.rectTransform.rect.width)
        {
            pos.x = -(image.rectTransform.rect.width + Screen.width * 0.5f);
            image.rectTransform.anchoredPosition = pos;
        }
    }
};

public class MainMenuManager : LocalizedTextApplier
{
    [Header("Menu Prefabs")]
    public GameObject SettingsMenuPrefab;

    public GameObject ShopMenuPrefab;
    public GameObject CreditsMenuPrefab;

    [Header("Background Tracks")]
    public Transform TrackOne;

    public Transform TrackTwo;

    public List<Sprite> Buildings;
    public float MaxSpacing = 50f;
    private List<BuildingImage> buildingImages = new List<BuildingImage>();

    [Header("Notice")]
    public GameObject Notice;

    [Header("Easter Egg")]
    public GameObject ButtonIcon;

    [Header("SFX")]
    public OneShotSetup PlayButtonClick;

    [Header("Misc")]
    public Canvas MenuCanvas;

    public RectTransform MenuRectTransform;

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
        if (!Application.isPlaying)
        {
            return;
        }

        MenuCanvas.worldCamera = Camera.main;

        for (int track_index = 0; track_index < 2; track_index++)
        {
            float x_offset = -960;
            float PreviousWidth = 0;
            bool FirstRun = true;

            while (x_offset < 960)
            {
                GameObject go = new GameObject("Building", typeof(RectTransform));
                Image img = go.AddComponent<Image>();

                int idx = Random.Range(0, Buildings.Count);
                img.sprite = Buildings[idx];
                img.SetNativeSize();

                if (track_index == 0)
                {
                    go.transform.SetParent(TrackOne, false);
                    img.color = new Color(1, 1, 1, 1);
                }
                else
                {
                    go.transform.SetParent(TrackTwo, false);
                    img.color = new Color(1, 1, 1, 0.75f);
                }

                img.rectTransform.localScale = Vector3.one * 3.0f;

                float width = img.rectTransform.rect.width * img.rectTransform.localScale.x;
                float height = img.rectTransform.rect.height * img.rectTransform.localScale.y;

                img.rectTransform.pivot = new Vector2(0.5f, 0.5f);

                if (FirstRun)
                {
                    FirstRun = false;
                    x_offset -= width / 2f;
                }

                img.rectTransform.localPosition = new Vector3(
                    x_offset,
                    -540 + (height / 2),
                    0
                );

                x_offset += (width / 2.0f) + (PreviousWidth / 2.0f) + Random.Range(MaxSpacing / 2.0f, MaxSpacing);
                PreviousWidth = width;

                buildingImages.Add(new BuildingImage(img, track_index == 0 ? 6f : 4.5f));
            }
        }

        if (RegistryInstance.NoticeShownToUsers)
        {
            Notice.SetActive(false);
        }
    }

    protected new void Update()
    {
        base.Update();

        for (int i = buildingImages.Count - 1; i >= 0; i--)
        {
            buildingImages[i].CustomUpdate();
        }

        ButtonIcon.transform.Rotate(0f, 0f, 1.0f * Time.deltaTime);
    }

    public void OnDismissNoticeButtonClicked()
    {
        Notice.SetActive(false);
        RegistryInstance.NoticeShownToUsers = true;
        RegistryInstance.AudioManagerInstance.PlayClickSound();
    }

    public void OnPlayButtonClick()
    {
        SceneManager.LoadScene("Game");
        RegistryInstance.AudioManagerInstance.PlayExtendedOneShot(PlayButtonClick);
    }

    public void OnSettingsButtonClick()
    {
        Instantiate(SettingsMenuPrefab);
        RegistryInstance.AudioManagerInstance.PlayClickSound();
    }

    public void OnShopButtonClick()
    {
        Instantiate(ShopMenuPrefab);
        RegistryInstance.AudioManagerInstance.PlayClickSound();
    }

    public void OnCreditsButtonClick()
    {
        Instantiate(CreditsMenuPrefab);
        RegistryInstance.AudioManagerInstance.PlayClickSound();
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