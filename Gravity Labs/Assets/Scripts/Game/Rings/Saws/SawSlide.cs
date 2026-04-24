using UnityEngine;

public class SawSlide : MonoBehaviour
{
    [Header("Setup")]
    public Registry RegistryInstance;

    private float SpinSpeed;
    private float OscillationSpeed;

    public Transform Outer;
    public Transform Inner;

    private float DistanceToEdges = 9.0f;
    private float Angle;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        int AngleDelta = Random.Range(0, 8);
        Angle = 22.28f + (45 * AngleDelta);

        SpinSpeed = Random.Range(25.0f, 175.0f);
        OscillationSpeed = Random.Range(-5.0f, 5.0f);
    }

    // Update is called once per frame
    private void Update()
    {
        if (transform.position.z - RegistryInstance.PlayerManagerInstance.transform.position.z > 100)
        {
            float Magnitude = Mathf.Sin(Time.time * OscillationSpeed) * DistanceToEdges;

            if (Outer != null)
            {
                Outer.localPosition = new Vector3(Magnitude * Mathf.Sin(Angle), Magnitude * Mathf.Cos(Angle), 3.699773f);
            }

            if (Inner != null)
            {
                Inner.Rotate(new Vector3(0.0f, 0.0f, Time.deltaTime * SpinSpeed));
            }
        }
    }
}