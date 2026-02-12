using UnityEngine;

public class FadeOutToCamera : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
    }

    // Update is called once per frame
    private void Update()
    {
        Vector3 CameraPos = Camera.main.transform.position;
        Vector3 ObjectPos = transform.position;
        float Distance = (CameraPos - ObjectPos).magnitude;

        if (Distance < 15.0f)
        {
            Color TunnelInstanceColor;
            var mpb = new MaterialPropertyBlock();
            TunnelInstanceColor = mpb.GetColor("_BaseColor");
            TunnelInstanceColor.a = Distance / 15.0f;
            mpb.SetColor("_BaseColor", TunnelInstanceColor);

            GetComponent<Renderer>().SetPropertyBlock(mpb);
        }
    }
}