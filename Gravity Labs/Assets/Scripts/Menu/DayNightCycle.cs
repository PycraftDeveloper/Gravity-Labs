using UnityEngine;

[ExecuteAlways]
public class DayNightCycle : MonoBehaviour
{
    public Material StarsMaterialVariant;

    public float DateTimeOffset;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        DateTimeOffset = Random.Range(0.0f, 360.0f);
    }

    // Update is called once per frame
    private void Update()
    {
        float sunHeight = Vector3.Dot(transform.forward, Vector3.down);
        float night = Mathf.Clamp01(sunHeight);
        float alpha = Mathf.Pow(night, 0.6f);

        StarsMaterialVariant.SetFloat("_Alpha", 1 - alpha);

        // Rotate sky
        transform.rotation = Quaternion.Euler(new Vector3(Time.time + DateTimeOffset, 90, 0));
    }
}