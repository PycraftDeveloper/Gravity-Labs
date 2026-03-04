using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
    }

    // Update is called once per frame
    private void Update()
    {
        transform.rotation = Quaternion.Euler(new Vector3(Time.time, 90, 0));
    }
}