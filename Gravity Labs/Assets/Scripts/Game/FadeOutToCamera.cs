using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FadeOutToCamera : MonoBehaviour
{
    public List<Renderer> Renderers;

    public float FadeOutDistance = 20.0f;

    // Update is called once per frame
    private void Update()
    {
        float CameraPos = Camera.main.transform.position.z;
        float ObjectPos = transform.position.z;
        float Distance = ObjectPos - CameraPos;

        if (Distance <= FadeOutDistance)
        {
            Color TunnelInstanceColor;

            for (int i = 0; i < Renderers.Count; i++)
            {
                if (Renderers[i] == null)
                {
                    continue;
                }

                MaterialPropertyBlock block = new MaterialPropertyBlock();
                Renderers[i].GetPropertyBlock(block);
                TunnelInstanceColor = block.GetColor("_BaseColor");

                float t = Mathf.Clamp01(Distance / FadeOutDistance);
                TunnelInstanceColor.a = Mathf.SmoothStep(1.0f, 0.0f, 1 - t);

                block.SetColor("_BaseColor", TunnelInstanceColor);
                Renderers[i].SetPropertyBlock(block);
            }
        }
    }
}