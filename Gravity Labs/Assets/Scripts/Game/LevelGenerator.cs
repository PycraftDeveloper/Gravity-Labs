using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct RingData
{
    public List<GameObject> RingPrefabs; // allows variance
    [Range(0.0f, 1.0f)] public float MinProbability;
    [Range(0.0f, 1.0f)] public float MaxProbability;
}

public class LevelGenerator : MonoBehaviour
{
    [Header("Setup")]
    public Registry RegistryInstance;

    [Header("Generic Tunnel Segment")]
    public GameObject TunnelSectionPrefab;

    [Header("PowerUp Tunnel Segment")]
    public GameObject PowerUpTunnelSectionPrefab_EN;

    public GameObject PowerUpTunnelSectionPrefab_PL;

    [Range(0.0f, 1.0f)] public float PowerUpChance = 0.05f;

    [Header("Zones")]
    public int MinZoneLength = 10;

    public int MaxZoneLength = 25;
    private int CurrentZoneLength = 0;
    private string CurrentZone;

    private List<string> Zones = new List<string>() {
        Constants.OBSTACLE_SPIKES, Constants.OBSTACLE_BLOCKS,
        Constants.OBSTACLE_CLOCKS, Constants.OBSTACLE_SAWS,
        Constants.OBSTACLE_LASERS};

    private List<string> TutorialZones = new List<string>() {
        Constants.OBSTACLE_SPIKES, Constants.OBSTACLE_BLOCKS,
        Constants.OBSTACLE_CLOCKS, Constants.OBSTACLE_SAWS,
        Constants.OBSTACLE_LASERS};

    [Header("Spikes Zone")]
    public List<RingData> SpikeZoneRings; // Probs MUST total to 1

    [Header("Blocks Zone")]
    public List<RingData> BlockZoneRings; // Probs MUST total to 1

    [Header("Clock Zone")]
    public List<RingData> ClockZoneRings; // Probs MUST total to 1

    [Header("Saw Zone")]
    public List<RingData> SawZoneRings;

    [Header("Lasers Zone")]
    public List<RingData> LaserZoneRings; // Probs MUST total to 1

    [Header("Tutorial Zone")]
    public List<GameObject> TutorialZoneRings; // Probs MUST total to 1

    [Header("Misc")]
    public Transform Player;

    // Internal
    private List<GameObject> TunnelSections;

    private float TunnelLength = 16.0f;
    private float CurrentTunnelLength;

    private float AngleOffset = -8.0f;
    private float CurrentAngleOffset = 22.5f;
    private int TutorialIndex = 0;
    private string PreviousZone = "";

    private void AddTunnelSection(bool Prepare = false)
    {
        GameObject TunnelInstance = null;

        if (!Prepare && Random.Range(0.0f, 1.0f) <= PowerUpChance)
        {
            if (RegistryInstance.Language == Constants.LANGUAGE_ENGLISH)
            {
                TunnelInstance = Instantiate(PowerUpTunnelSectionPrefab_EN, transform);
            }
            else
            {
                TunnelInstance = Instantiate(PowerUpTunnelSectionPrefab_PL, transform);
            }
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
                    if (TutorialZones.Count > 0)
                    {
                        CurrentZone = TutorialZones[0];
                        TutorialZones.RemoveAt(0);
                    }
                    else
                    {
                        CurrentZone = Zones[Random.Range(0, Zones.Count)];
                    }
                    CurrentZoneLength = Random.Range(MinZoneLength, MaxZoneLength);
                }

                if (RegistryInstance.ObstacleMode != Constants.NO_OVERRIDE)
                {
                    CurrentZone = RegistryInstance.ObstacleMode;
                }

                CurrentZoneLength--;

                if (CurrentZone != PreviousZone)
                {
                    PreviousZone = CurrentZone;

                    print(CurrentZone);
                }

                float Difficulty = Mathf.Clamp(1.0f - (RegistryInstance.MaxDistance + 1000) / (Player.position.z), 0.0f, 1.0f);

                if (CurrentZone == Constants.OBSTACLE_SPIKES)
                {
                    float Probability = Random.Range(0.0f, 1.0f);
                    float CumulativeProbability = 0;
                    foreach (RingData Zone in SpikeZoneRings)
                    {
                        float ZoneProbability = Mathf.Lerp(Zone.MinProbability, Zone.MaxProbability, Difficulty);
                        if (CumulativeProbability + ZoneProbability > Probability)
                        {
                            TunnelInstance = Instantiate(Zone.RingPrefabs[Random.Range(0, Zone.RingPrefabs.Count)], transform);
                            break;
                        }
                        CumulativeProbability += ZoneProbability;
                    }
                }
                else if (CurrentZone == Constants.OBSTACLE_BLOCKS)
                {
                    float Probability = Random.Range(0.0f, 1.0f);
                    float CumulativeProbability = 0;
                    foreach (RingData Zone in BlockZoneRings)
                    {
                        float ZoneProbability = Mathf.Lerp(Zone.MinProbability, Zone.MaxProbability, Difficulty);
                        if (CumulativeProbability + ZoneProbability > Probability)
                        {
                            TunnelInstance = Instantiate(Zone.RingPrefabs[Random.Range(0, Zone.RingPrefabs.Count)], transform);
                            break;
                        }
                        CumulativeProbability += ZoneProbability;
                    }
                }
                else if (CurrentZone == Constants.OBSTACLE_CLOCKS)
                {
                    float Probability = Random.Range(0.0f, 1.0f);
                    float CumulativeProbability = 0;
                    foreach (RingData Zone in ClockZoneRings)
                    {
                        float ZoneProbability = Mathf.Lerp(Zone.MinProbability, Zone.MaxProbability, Difficulty);
                        if (CumulativeProbability + ZoneProbability > Probability)
                        {
                            TunnelInstance = Instantiate(Zone.RingPrefabs[Random.Range(0, Zone.RingPrefabs.Count)], transform);
                            break;
                        }
                        CumulativeProbability += ZoneProbability;
                    }
                }
                else if (CurrentZone == Constants.OBSTACLE_SAWS)
                {
                    float Probability = Random.Range(0.0f, 1.0f);
                    float CumulativeProbability = 0;
                    foreach (RingData Zone in SawZoneRings)
                    {
                        float ZoneProbability = Mathf.Lerp(Zone.MinProbability, Zone.MaxProbability, Difficulty);
                        if (CumulativeProbability + ZoneProbability > Probability)
                        {
                            TunnelInstance = Instantiate(Zone.RingPrefabs[Random.Range(0, Zone.RingPrefabs.Count)], transform);
                            break;
                        }
                        CumulativeProbability += ZoneProbability;
                    }
                }
                else if (CurrentZone == Constants.OBSTACLE_LASERS)
                {
                    float Probability = Random.Range(0.0f, 1.0f);
                    float CumulativeProbability = 0;
                    foreach (RingData Zone in LaserZoneRings)
                    {
                        float ZoneProbability = Mathf.Lerp(Zone.MinProbability, Zone.MaxProbability, Difficulty);
                        if (CumulativeProbability + ZoneProbability > Probability)
                        {
                            TunnelInstance = Instantiate(Zone.RingPrefabs[Random.Range(0, Zone.RingPrefabs.Count)], transform);
                            break;
                        }
                        CumulativeProbability += ZoneProbability;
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

        float red, green, blue;
        if (!RegistryInstance.PhotosensitivityMode)
        {
            red = Random.Range(0.0f, 1.0f);
            green = Random.Range(0.0f, 1.0f);
            blue = Random.Range(0.0f, 1.0f);
        }
        else
        {
            red = Mathf.PerlinNoise1D((CurrentTunnelLength) / 500.0f);
            green = Mathf.PerlinNoise1D((CurrentTunnelLength + 1000) / 500.0f);
            blue = Mathf.PerlinNoise1D((CurrentTunnelLength + 2000) / 500.0f);
        }

        float ColorOffset = (1.0f - Mathf.Max(red, green, blue)) * 0.5f;
        red += ColorOffset;
        green += ColorOffset;
        blue += ColorOffset;

        Color TunnelInstanceColor = new Color(
                red,
                green,
                blue,
                1.0f);

        TunnelInstanceColor = new Color(red, green, blue);

        foreach (Transform child in TunnelInstance.transform)
        {
            Renderer TunnelChildRenderer = child.gameObject.GetComponent<Renderer>();
            if (TunnelChildRenderer != null && child.tag != "Obstacle")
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
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        RegistryInstance.AdsDisplaying = false;
        Time.timeScale = 1.0f;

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

        StartCoroutine(CleanupTunnel());
    }

    private IEnumerator CleanupTunnel()
    {
        while (true)
        {
            for (int i = TunnelSections.Count - 1; i >= 0; i--)
            {
                GameObject section = TunnelSections[i];
                if (section.transform.position.z < Player.transform.position.z - 100)
                {
                    Destroy(section);
                    TunnelSections.RemoveAt(i);
                    yield return null; // spread work over frames
                }
            }

            yield return new WaitForSeconds(0.1f);
        }
    }

    // Update is called once per frame
    private void Update()
    {
        Vector3 CurrentPLayerPosition = Player.transform.position;

        while (CurrentTunnelLength - Player.transform.position.z < 750)
        {
            AddTunnelSection();
        }
    }
}