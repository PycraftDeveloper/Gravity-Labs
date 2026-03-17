using System.Collections;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [Header("Setup")]
    public Registry RegistryInstance;

    [Header("GameOverScreen")]
    public GameObject GameOverMenuPrefab;

    [Header("Movement")]
    public float GravityMultiplier = 10.0f;

    public float MaxHorizontalOffset = 10.0f; // degrees

    [Header("Cameras")]
    public Camera AdCamera;

    public Camera MainCamera;

    [Header("Death Effect")]
    public Renderer BallDissolve;

    [Header("Misc")]
    private Rigidbody rb;

    // +1 = one face, -1 = opposite face
    private float dir = 1.0f;

    private float FallTime = 0;
    private bool Grounded = false;
    private float PlayerRadius = 0.0f;
    private float PhysicsPlayerRadius = 0.0f;
    private float PlayerRadiusLastFrame = 0.0f;
    private float Gravity;
    private float HorizontalOffset = 0.0f;
    private bool Dead = false;

    public float PlayerObjectSize;

    private void Start()
    {
        Gravity = 9.81f * GravityMultiplier;
        rb = GetComponent<Rigidbody>();

        var mpb = new MaterialPropertyBlock();
        mpb.SetFloat("_RunTimer", 0.94f);
        BallDissolve.SetPropertyBlock(mpb);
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
        int mask = ~LayerMask.GetMask("Ignore Raycast");
        if (Physics.Raycast(new Vector3(0, 0, rb.position.z), PlatformRotation * Vector3.right, out RaycastHit hit, 100.0f, mask))
        {
            HelicoidalRadius = hit.distance - PlayerObjectSize;
        }

        Vector3 end = PlatformRotation * Vector3.right * HelicoidalRadius;
        end.z = rb.position.z;
        Debug.DrawLine(new Vector3(0, 0, rb.position.z), end, Color.green);

        if (!Grounded)
        {
            FallTime += Time.fixedDeltaTime;

            float OffsetRadius = 0.5f * (Gravity) * Mathf.Pow(FallTime, 2);
            PlayerRadius = PhysicsPlayerRadius + OffsetRadius; // SUVAT for gravity displacement s = 0.5g(t ** 2)

            if (PlayerRadius > HelicoidalRadius)
            {
                Grounded = true;
            }
        }
        else
        {
            PlayerRadius = HelicoidalRadius;
        }

        if (PlayerRadius == 0)
        {
            PlayerRadius = PlayerRadiusLastFrame;
        }
        else
        {
            PlayerRadiusLastFrame = PlayerRadius;
        }

        Vector3 NewPosition = PlatformRotation * Vector3.right * PlayerRadius;
        NewPosition.z = NewDepth;

        if (!Dead)
        {
            rb.MovePosition(NewPosition);
        }

        //print(HorizontalOffset);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Dead = true;
            StartCoroutine(DeathEffect());
        }
    }

    private IEnumerator DeathEffect()
    {
        float Timer = 0.94f;
        var mpb = new MaterialPropertyBlock();
        mpb.SetFloat("_RunTimer", Timer);
        BallDissolve.SetPropertyBlock(mpb);

        while (Timer > -0.74f)
        {
            Timer -= Time.deltaTime * 7;

            mpb.SetFloat("_RunTimer", Timer);
            BallDissolve.SetPropertyBlock(mpb);

            yield return null;
        }

        RegistryInstance.MoneyEarned = (int)transform.position.z - 640; // start making money as soon as tutorial finishes!
        RegistryInstance.Money += RegistryInstance.MoneyEarned;
        GameOverMenu GameOverMenuInstance = Instantiate(GameOverMenuPrefab).GetComponent<GameOverMenu>();
        GameOverMenuInstance.AdCamera = AdCamera;
        GameOverMenuInstance.MainCamera = MainCamera;
    }

    public void OnFlipGravity()
    {
        dir *= -1;
        FallTime = 0;
        Grounded = false;
        PhysicsPlayerRadius = -PlayerRadius;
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