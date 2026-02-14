using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        transform.rotation = Quaternion.Euler(90, 0, 0);

        Color TunnelInstanceColor = new Color(1.0f, 1.0f, 1.0f);
        var mpb = new MaterialPropertyBlock();
        mpb.SetColor("_BaseColor", TunnelInstanceColor);

        GetComponent<Renderer>().SetPropertyBlock(mpb);
    }

    // Update is called once per frame
    private void Update()
    {
    }
}