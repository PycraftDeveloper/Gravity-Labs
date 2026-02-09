using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    private Rigidbody rb;

    // +1 = one face, -1 = opposite face
    private float dir = 1.0f;

    private float FallTime = 0;
    private bool Grounded = false;
    private float PlayerRadius = 0.0f;
    private float PreviousPlayerRadius = 0.0f;
    private float Gravity = 9.81f * 1;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        float NewDepth = rb.position.z + 50.0f * Time.fixedDeltaTime;

        float PlatformAngle = NewDepth * 0.5f; // 4 degrees every unit
        Quaternion PlatformRotation = Quaternion.Euler(0.0f, 0.0f, (-PlatformAngle) + (22.5f));
        Debug.DrawLine(rb.position, rb.position + PlatformRotation * new Vector3(1, 1, 0) * 50, Color.white);

        float HelicoidalRadius = 0;
        if (Physics.Raycast(new Vector3(0, 0, rb.position.z), PlatformRotation * Vector3.right, out RaycastHit hit))
        {
            HelicoidalRadius = hit.distance;
        }

        Vector3 end = PlatformRotation * Vector3.right * HelicoidalRadius * dir;
        end.z = rb.position.z;
        Debug.DrawLine(new Vector3(0, 0, rb.position.z), end, Color.green);

        if (!Grounded)
        {
            FallTime += Time.fixedDeltaTime;

            float OffsetRadius = 0.5f * (dir * Gravity) * Mathf.Pow(FallTime, 2);
            PlayerRadius = PreviousPlayerRadius + OffsetRadius; // SUVAT for gravity displacement s = 0.5g(t ** 2)

            if (dir > 0) // stop falling when at target radius (will need to expand with rangletri math later.
            {
                if (PlayerRadius > HelicoidalRadius)
                {
                    Grounded = true;
                }
            }
            else
            {
                if (PlayerRadius < -HelicoidalRadius)
                {
                    Grounded = true;
                }
            }
        }
        else
        {
            PlayerRadius = dir * HelicoidalRadius;
        }

        Vector3 NewPosition = PlatformRotation * Vector3.right * PlayerRadius;
        NewPosition.z = NewDepth;

        rb.MovePosition(NewPosition);
    }

    public void OnFlipGravity()
    {
        dir *= -1;
        FallTime = 0;
        Grounded = false;
        PreviousPlayerRadius = PlayerRadius;
    }
}