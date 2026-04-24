using UnityEngine;

public class SawPendulum : MonoBehaviour
{
    [Header("Setup")]
    public Registry RegistryInstance;

    private float SpinSpeed;
    private float RotationSpeed;

    public Transform Outer;
    public Transform Inner;

    private float DistanceToEdges = 9.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        int AngleDelta = Random.Range(0, 8);
        float Angle = 22.28f + (45 * AngleDelta);
        Outer.transform.localPosition = new Vector3(Mathf.Cos(Angle * Mathf.Deg2Rad) * DistanceToEdges, Mathf.Sin(Angle * Mathf.Deg2Rad) * DistanceToEdges, 3.699773f);

        SpinSpeed = Random.Range(25.0f, 175.0f);
        RotationSpeed = Random.Range(25.0f, 175.0f);
    }

    // Update is called once per frame
    private void Update()
    {
        if (transform.position.z - RegistryInstance.PlayerManagerInstance.transform.position.z > 100)
        {
            if (Outer != null)
            {
                Outer.Rotate(new Vector3(0.0f, 0.0f, Time.deltaTime * RotationSpeed));
            }

            if (Inner != null)
            {
                Inner.Rotate(new Vector3(0.0f, 0.0f, Time.deltaTime * SpinSpeed));
            }
        }
    }
}