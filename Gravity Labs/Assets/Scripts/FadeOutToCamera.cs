using UnityEngine;

public class FadeOutToCamera : MonoBehaviour
{
    public float FadeOutDistance = 15.0f;

    // Update is called once per frame
    private void Update()
    {
        Vector3 CameraPos = Camera.main.transform.position;
        Vector3 ObjectPos = transform.position;
        float Distance = (CameraPos - ObjectPos).magnitude;

        if (Distance <= FadeOutDistance)
        {
            Color TunnelInstanceColor;
            var mpb = new MaterialPropertyBlock();
            TunnelInstanceColor = mpb.GetColor("_BaseColor");
            TunnelInstanceColor.a = Distance / FadeOutDistance;
            mpb.SetColor("_BaseColor", TunnelInstanceColor);

            GetComponent<Renderer>().SetPropertyBlock(mpb);
        }
    }
}