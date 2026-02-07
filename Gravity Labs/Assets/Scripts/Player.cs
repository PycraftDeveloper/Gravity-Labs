using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody rb;

    // +1 = one face, -1 = opposite face
    private float dir = 1.0f;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
    }

    private void FixedUpdate()
    {
        float PlatformAngle = rb.position.z * 0.5f; // 4 degrees every unit
        Quaternion PlatformRotation = Quaternion.Euler(0.0f, 0.0f, (-PlatformAngle) + (22.5f));
        Vector3 Platform = PlatformRotation * new Vector3(0, -8, 0) * dir; // This is the direction of gravity to fall
        Debug.DrawRay(rb.position, Platform);

        Vector3 NewPosition = new Vector3(0.0f, 0.0f, rb.position.z + 50.0f * Time.fixedDeltaTime);
        //rb.MovePosition(NewPosition);
    }

    public void OnFlipGravity()
    {
        dir *= -1;
    }
}