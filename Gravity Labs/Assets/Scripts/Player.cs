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
        Vector3 GravityDir = PlatformRotation * new Vector3(0, -8, 0) * dir;
        GravityDir.Normalize();
        Debug.DrawRay(rb.position, GravityDir);

        float fallSpeed = 0.0f;// 16f;
        float moveDist = fallSpeed * Time.fixedDeltaTime;

        float skin = 0.05f; // small buffer to prevent touching

        Vector3 newPos;

        // Sweep test using the rigidbody’s collider shape
        if (rb.SweepTest(GravityDir, out RaycastHit hit, moveDist + skin))
        {
            // Stop flush against the wall
            float safeDist = Mathf.Max(hit.distance - skin, 0f);
            newPos = rb.position + GravityDir * safeDist;
        }
        else
        {
            // No hit → move normally
            newPos = rb.position + GravityDir * moveDist;
        }

        newPos.z += 5.0f * Time.fixedDeltaTime;

        rb.MovePosition(newPos);
    }

    public void OnFlipGravity()
    {
        dir *= -1;
    }
}