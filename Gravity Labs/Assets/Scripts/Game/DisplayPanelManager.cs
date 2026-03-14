using UnityEngine;

public class DisplayPanelManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        Canvas PanelCanvas = GetComponent<Canvas>();
        if (PanelCanvas)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else
        {
            transform.rotation = Quaternion.Euler(90, 0, 0);
        }

        Color TunnelInstanceColor = new Color(1.0f, 1.0f, 1.0f);
        var mpb = new MaterialPropertyBlock();
        mpb.SetColor("_BaseColor", TunnelInstanceColor);

        Renderer PanelRenderer = GetComponent<Renderer>();

        if (PanelRenderer)
        {
            PanelRenderer.SetPropertyBlock(mpb);
        }
    }

    // Update is called once per frame
    private void Update()
    {
    }
}