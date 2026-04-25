using UnityEngine;

public class HardClocks : MonoBehaviour
{
    [Header("Setup")]
    public Registry RegistryInstance;

    public Transform HourHand;
    public Transform MinuteHand;

    private float HourHandAngleDelta;
    private float MinuteHandAngleDelta;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        HourHandAngleDelta = Random.Range(-60.0f, 60.0f);
        MinuteHandAngleDelta = Random.Range(-90.0f, 90.0f);

        HourHand.Rotate(new Vector3(0.0f, 0.0f, Random.Range(0.0f, 360.0f)));
        MinuteHand.Rotate(new Vector3(0.0f, 0.0f, Random.Range(0.0f, 360.0f)));
    }

    // Update is called once per frame
    private void Update()
    {
        if (transform.position.z - RegistryInstance.PlayerManagerInstance.transform.position.z < 100)
        {
            HourHand.Rotate(new Vector3(0, 0, Time.deltaTime * HourHandAngleDelta));
            MinuteHand.Rotate(new Vector3(0, 0, Time.deltaTime * MinuteHandAngleDelta));
        }
    }
}