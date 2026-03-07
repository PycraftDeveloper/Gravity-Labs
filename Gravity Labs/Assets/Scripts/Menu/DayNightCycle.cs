using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    private float DateTimeOffset;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        DateTimeOffset = Random.Range(0.0f, 360.0f);
    }

    // Update is called once per frame
    private void Update()
    {
        transform.rotation = Quaternion.Euler(new Vector3(Time.time + DateTimeOffset, 90, 0));
    }
}