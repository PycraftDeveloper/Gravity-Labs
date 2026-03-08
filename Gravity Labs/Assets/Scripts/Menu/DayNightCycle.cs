using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    public Material StarsMaterialVariant;

    private float DateTimeOffset;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        DateTimeOffset = Random.Range(0.0f, 360.0f);
    }

    // Update is called once per frame
    private void Update()
    {
        StarsMaterialVariant.SetFloat("_Alpha", Mathf.Clamp01((Mathf.Sin((Time.time + DateTimeOffset) * 0.1f) + 1) * 0.5f));
        transform.rotation = Quaternion.Euler(new Vector3(Time.time + DateTimeOffset, 90, 0));
    }
}