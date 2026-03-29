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

    public List<Sprite> Buildings;
    public List<int> BuildingsHeightOffset;
    public float MaxSpacing = 50f;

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
        foreach (Transform child in TrackOne)
        {
            Destroy(child.gameObject);
        }

        foreach (Transform child in TrackTwo)
        {
            Destroy(child.gameObject);
        }

        MenuCanvas.worldCamera = Camera.main;

        for (int track = 0; track < 2; track++)
        {
            float x_offset = -960;
            float prevWidth = 0;

            int i = 0;
            while (x_offset < 960)
            {
                GameObject go = new GameObject("Building", typeof(RectTransform));
                Image img = go.AddComponent<Image>();

                int idx = Random.Range(0, Buildings.Count);
                img.sprite = Buildings[idx];
                img.SetNativeSize();

                if (track == 0)
                {
                    go.transform.SetParent(TrackOne, false);
                    img.color = new Color(1, 1, 1, 1.0f);
                }
                else
                {
                    go.transform.SetParent(TrackTwo, false);
                    img.color = new Color(1, 1, 1, 0.66f);
                }

                // Scale the size directly
                img.rectTransform.sizeDelta *= 13;

                // Force UI update so width is correct
                LayoutRebuilder.ForceRebuildLayoutImmediate(img.rectTransform);

                float width = img.rectTransform.sizeDelta.x;

                // Apply half-width spacing
                if (i == 0)
                {
                    // First image: place directly
                    img.rectTransform.localPosition = new Vector3(
                        x_offset,
                        BuildingsHeightOffset[idx],
                        0
                    );
                }
                else
                {
                    // Move by half previous + half current
                    x_offset += (prevWidth / 2f) + (width / 2f);

                    img.rectTransform.localPosition = new Vector3(
                        x_offset,
                        BuildingsHeightOffset[idx],
                        0
                    );
                }

                prevWidth = width + Random.Range(0, MaxSpacing);
                i++;
            }
        }
    }

    public void Update()
    {
        // Scroll the tracks
        TrackOne.localPosition += new Vector3(50.0f * Time.deltaTime, 0, 0);
        TrackTwo.localPosition += new Vector3(40.0f * Time.deltaTime, 0, 0);

        LoopTrack(TrackOne);
        LoopTrack(TrackTwo);
    }

    private void LoopTrack(Transform track)
    {
        const float halfScreen = 960f;   // since x=0 is center
        const float buffer = 150f;        // small safety margin

        foreach (Transform child in track)
        {
            RectTransform rt = (RectTransform)child;
            float width = rt.rect.width;

            // Effective on-screen X
            float effectiveX = track.localPosition.x + rt.localPosition.x;

            // Moving right → wrap from right to left
            if (effectiveX > halfScreen + buffer)
            {
                rt.localPosition -= new Vector3((halfScreen * 2f) + width, 0, 0);
            }

            // Moving left → wrap from left to right
            if (effectiveX < -(halfScreen + width * 0.5f + buffer))
            {
                rt.localPosition += new Vector3((halfScreen * 2f) + width, 0, 0);
            }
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