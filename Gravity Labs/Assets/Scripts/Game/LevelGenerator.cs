using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public struct RingData
{
    public List<GameObject> RingPrefabs; // allows variance
    [Range(0.0f, 1.0f)] public float Probability;
}

public class LevelGenerator : MonoBehaviour
{
    internal struct Constants
    {
        public static readonly string SPIKES = "spikes";
        public static readonly string BLOCKS = "blocks";
    }

    [Header("Setup")]
    public Registry RegistryInstance;

    [Header("Generic Tunnel Segment")]
    public GameObject TunnelSectionPrefab;

    [Header("PowerUp Tunnel Segment")]
    public GameObject PowerUpTunnelSectionPrefab;

    [Range(0.0f, 1.0f)] public float PowerUpChance = 0.05f;

    [Header("Zones")]
    public int MinZoneLength = 10;

    public int MaxZoneLength = 25;
    private int CurrentZoneLength = 0;
    private string CurrentZone;

    private List<string> Zones = new List<string>() { Constants.SPIKES, Constants.BLOCKS };

    [Header("Spikes Zone")]
    public List<RingData> SpikeZoneRings; // Probs MUST total to 1

    [Header("Blocks Zone")]
    public List<RingData> BlockZoneRings; // Probs MUST total to 1

    [Header("Tutorial Zone")]
    public List<GameObject> TutorialZoneRings; // Probs MUST total to 1

    [Header("Misc")]
    public Transform Player;

    // Internal
    private List<GameObject> TunnelSections;

    private Vector3 PreviousPlayerPosition;
    private float PlayerOffset = 0;

    private float TunnelLength = 16.0f;
    private float CurrentTunnelLength;

    private float AngleOffset = -8.0f;
    private float CurrentAngleOffset = 22.5f;
    private int TutorialIndex = 0;

    private void AddTunnelSection(bool Prepare = false)
    {
        GameObject TunnelInstance = null;

        if (!Prepare && Random.Range(0.0f, 1.0f) <= PowerUpChance)
        {
            TunnelInstance = Instantiate(PowerUpTunnelSectionPrefab, transform);
        }
        else
        {
            if (Prepare)
            {
                TunnelInstance = Instantiate(TutorialZoneRings[TutorialIndex], transform);
                TutorialIndex++;
            }
            else
            {
                if (CurrentZoneLength <= 0)
                {
                    CurrentZoneLength = Random.Range(MinZoneLength, MaxZoneLength);
                    CurrentZone = Zones[Random.Range(0, Zones.Count)];
                    print(CurrentZone);
                }

                if (CurrentZone == Constants.SPIKES)
                {
                    float Probability = Random.Range(0.0f, 1.0f);
                    float CumulativeProbability = 0;
                    foreach (RingData Zone in SpikeZoneRings)
                    {
                        if (CumulativeProbability + Zone.Probability > Probability)
                        {
                            TunnelInstance = Instantiate(Zone.RingPrefabs[Random.Range(0, Zone.RingPrefabs.Count)], transform);
                            break;
                        }
                        CumulativeProbability += Zone.Probability;
                    }
                }
                else if (CurrentZone == Constants.BLOCKS)
                {
                    float Probability = Random.Range(0.0f, 1.0f);
                    float CumulativeProbability = 0;
                    foreach (RingData Zone in BlockZoneRings)
                    {
                        if (CumulativeProbability + Zone.Probability > Probability)
                        {
                            TunnelInstance = Instantiate(Zone.RingPrefabs[Random.Range(0, Zone.RingPrefabs.Count)], transform);
                            break;
                        }
                        CumulativeProbability += Zone.Probability;
                    }
                }
            }
        }

        if (TunnelInstance == null)
        {
            Debug.LogError("TunnelRing Generation Broken!");
        }

        TunnelInstance.transform.localPosition = new Vector3(0, 0, CurrentTunnelLength);
        TunnelInstance.transform.localRotation = Quaternion.Euler(0, 0, CurrentAngleOffset);
        TunnelInstance.transform.localScale = new Vector3(1, 1, 2); // 16 units per 8 degrees

        Color TunnelInstanceColor;
        if (!RegistryInstance.PhotosensitivityMode)
        {
            float red = Random.Range(0.0f, 1.0f);
            float green = Random.Range(0.0f, 1.0f);
            float blue = Random.Range(0.0f, 1.0f);
            float ColorOffset = 1.0f - Mathf.Max(red, green, blue);
            red += ColorOffset;
            green += ColorOffset;
            blue += ColorOffset;

            TunnelInstanceColor = new Color(red, green, blue);
        }
        else
        {
            float red = Mathf.PerlinNoise1D((CurrentTunnelLength) / 500.0f);
            float green = Mathf.PerlinNoise1D((CurrentTunnelLength + 1000) / 500.0f);
            float blue = Mathf.PerlinNoise1D((CurrentTunnelLength + 2000) / 500.0f);
            float ColorOffset = 1.0f - Mathf.Max(red, green, blue);
            red += ColorOffset;
            green += ColorOffset;
            blue += ColorOffset;

            TunnelInstanceColor = new Color(
                red,
                green,
                blue,
                1.0f);
        }

        foreach (Transform child in TunnelInstance.transform)
        {
            Renderer TunnelChildRenderer = child.gameObject.GetComponent<Renderer>();
            if (TunnelChildRenderer != null)
            {
                var mpb = new MaterialPropertyBlock();
                TunnelChildRenderer.GetPropertyBlock(mpb);
                mpb.SetColor("_BaseColor", TunnelInstanceColor);
                TunnelChildRenderer.SetPropertyBlock(mpb);
                //TunnelChildRenderer.material.color = TunnelInstanceColor;
            }
        }

        TunnelSections.Add(TunnelInstance);

        CurrentTunnelLength += TunnelLength;
        CurrentAngleOffset += AngleOffset;

        if (!Prepare)
        {
            if (TunnelSections.Count > 100)
            {
                Destroy(TunnelSections[0]);
                TunnelSections.RemoveAt(0);
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        CurrentTunnelLength = -TunnelLength * 3;

        TunnelSections = new List<GameObject>();

        for (int i = 0; i < 100; i++)
        {
            if (TutorialIndex < TutorialZoneRings.Count)
            {
                AddTunnelSection(true);
            }
            else
            {
                AddTunnelSection(false);
            }
        }
    }

    // Update is called once per frame
    private void Update()
    {
        Vector3 CurrentPLayerPosition = Player.transform.position;
        PlayerOffset += (CurrentPLayerPosition.z - PreviousPlayerPosition.z);
        PreviousPlayerPosition = CurrentPLayerPosition;

        if (PlayerOffset >= TunnelLength)
        {
            AddTunnelSection();
            PlayerOffset = 0;
        }
    }
}