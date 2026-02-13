using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [Header("Movement")]
    public float GravityMultiplier = 10.0f;

    public float MaxHorizontalOffset = 10.0f; // degrees

    // Internal
    private Rigidbody rb;

    // +1 = one face, -1 = opposite face
    private float dir = 1.0f;

    private float FallTime = 0;
    private bool Grounded = false;
    private float PlayerRadius = 0.0f;
    private float PreviousPlayerRadius = 0.0f;
    private float Gravity;
    private float HorizontalOffset = 0.0f;

    private void Awake()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        QualitySettings.vSyncCount = 0;     // Disable VSync on mobile
        Application.targetFrameRate = 60;   // Lock to 60 FPS
#else
        Application.targetFrameRate = -1;   // Use platform default
        QualitySettings.vSyncCount = 1;     // Enable VSync on PC
#endif
    }

    private void Start()
    {
        Gravity = 9.81f * GravityMultiplier;
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        float NewDepth = rb.position.z + 50.0f * Time.fixedDeltaTime;

        float PlatformAngle = NewDepth * 0.5f; // 4 degrees every unit
        float Offset = 0;
        if (dir == -1)
        {
            Offset = 180.0f;
        }

        Quaternion PlatformRotation = Quaternion.Euler(0.0f, 0.0f, (-PlatformAngle) + (22.5f) + Offset + HorizontalOffset);
        Debug.DrawLine(new Vector3(0, 0, rb.position.z), rb.position + PlatformRotation * Vector3.right * 50, Color.white);

        float HelicoidalRadius = 0;
        if (Physics.Raycast(new Vector3(0, 0, rb.position.z), PlatformRotation * Vector3.right, out RaycastHit hit))
        {
            HelicoidalRadius = hit.distance;
        }

        Vector3 end = PlatformRotation * Vector3.right * HelicoidalRadius;
        end.z = rb.position.z;
        Debug.DrawLine(new Vector3(0, 0, rb.position.z), end, Color.green);

        if (!Grounded)
        {
            FallTime += Time.fixedDeltaTime;

            float OffsetRadius = 0.5f * (Gravity) * Mathf.Pow(FallTime, 2);
            PlayerRadius = PreviousPlayerRadius + OffsetRadius; // SUVAT for gravity displacement s = 0.5g(t ** 2)

            if (PlayerRadius > HelicoidalRadius)
            {
                Grounded = true;
            }
        }
        else
        {
            PlayerRadius = HelicoidalRadius;
        }

        Vector3 NewPosition = PlatformRotation * Vector3.right * PlayerRadius;
        NewPosition.z = NewDepth;

        rb.MovePosition(NewPosition);

        //print(HorizontalOffset);
    }

    public void OnFlipGravity()
    {
        dir *= -1;
        FallTime = 0;
        Grounded = false;
        PreviousPlayerRadius = -PlayerRadius;
    }

    public void OnMoveLeft()
    {
        HorizontalOffset += -MaxHorizontalOffset;
        HorizontalOffset = Mathf.Clamp(HorizontalOffset, -MaxHorizontalOffset, MaxHorizontalOffset);
    }

    public void OnMoveRight()
    {
        HorizontalOffset += MaxHorizontalOffset;
        HorizontalOffset = Mathf.Clamp(HorizontalOffset, -MaxHorizontalOffset, MaxHorizontalOffset);
    }
}