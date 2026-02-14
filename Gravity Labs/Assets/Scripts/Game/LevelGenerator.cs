using UnityEngine;
using System.Collections.Generic;

public class LevelGenerator : MonoBehaviour
{
    [Header("Generic Tunnel Segment")]
    public GameObject TunnelSectionPrefab;

    [Header("PowerUp Tunnel Segment")]
    public GameObject PowerUpTunnelSectionPrefab;

    [Range(0.0f, 1.0f)] public float PowerUpChance = 0.05f;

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

    private void AddTunnelSection(bool Prepare = false)
    {
        GameObject TunnelInstance;
        if (!Prepare && Random.Range(0.0f, 1.0f) <= PowerUpChance)
        {
            TunnelInstance = Instantiate(PowerUpTunnelSectionPrefab, transform);
        }
        else
        {
            TunnelInstance = Instantiate(TunnelSectionPrefab, transform);
        }

        TunnelInstance.transform.localPosition = new Vector3(0, 0, CurrentTunnelLength);
        TunnelInstance.transform.localRotation = Quaternion.Euler(0, 0, CurrentAngleOffset);
        TunnelInstance.transform.localScale = new Vector3(1, 1, 2); // 16 units per 8 degrees

        float red = Random.Range(0.0f, 1.0f);
        float green = Random.Range(0.0f, 1.0f);
        float blue = Random.Range(0.0f, 1.0f);
        float ColorOffset = 1.0f - Mathf.Max(red, green, blue);
        red += ColorOffset;
        green += ColorOffset;
        blue += ColorOffset;

        Color TunnelInstanceColor = new Color(red, green, blue);
        var mpb = new MaterialPropertyBlock();
        mpb.SetColor("_BaseColor", TunnelInstanceColor);

        foreach (Transform child in TunnelInstance.transform)
        {
            Renderer TunnelChildRenderer = child.gameObject.GetComponent<Renderer>();
            if (TunnelChildRenderer != null)
            {
                TunnelChildRenderer.SetPropertyBlock(mpb);
                //TunnelChildRenderer.material.color = TunnelInstanceColor;
            }
        }

        TunnelSections.Add(TunnelInstance);

        CurrentTunnelLength += TunnelLength;
        CurrentAngleOffset += AngleOffset;

        if (!Prepare)
        {
            Destroy(TunnelSections[0]);
            TunnelSections.RemoveAt(0);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        CurrentTunnelLength = -TunnelLength * 3;

        TunnelSections = new List<GameObject>();

        for (int i = 0; i < 100; i++)
        {
            AddTunnelSection(true);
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