using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class LevelGenerator : MonoBehaviour
{
    public GameObject TunnelSectionPrefab;
    private List<GameObject> TunnelSections;

    public Transform Player;
    private Vector3 PreviousPlayerPosition;
    private float PlayerOffset = 0;

    private float TunnelLength = 7.9f;
    private float CurrentTunnelLength = -24;

    private float AngleOffset = -1.0f;
    private float CurrentAngleOffset = 22.5f;

    private void AddTunnelSection(bool Prepare = false)
    {
        GameObject TunnelInstance = Instantiate(TunnelSectionPrefab, transform);
        TunnelInstance.transform.localPosition = new Vector3(0, 0, CurrentTunnelLength);
        TunnelInstance.transform.localRotation *= Quaternion.Euler(0, CurrentAngleOffset, 0);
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
        TunnelSections = new List<GameObject>();

        for (int i = 0; i < 30; i++)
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