using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    private void Update()
    {
    }

    private void FixedUpdate()
    {
        rb.AddForce(new Vector3(0, 0, 10.0f * Time.fixedDeltaTime), ForceMode.Impulse);
    }
}