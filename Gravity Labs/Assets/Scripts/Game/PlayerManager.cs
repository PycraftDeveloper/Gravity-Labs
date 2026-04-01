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

    [Header("Player Signage")]
    public PlayerSignage PlayerSignageInstance;

    [Header("Power Ups")]
    private int CurrentPowerUp = Constants.POWER_UP_NONE;

    [Header("Power Up Effects")]
    [Header("Power Up - Camera Shake")]
    public float MinCameraShakeDuration = 0;

    public float MaxCameraShakeDuration = 0;
    public float MinCameraShakeMagnitude = 0;
    public float MaxCameraShakeMagnitude = 0;

    [Header("Power Up - Shield")]
    public Material ShieldMaterial;

    public int ShieldHealth = 0;
    public int MaxShieldHealth = 0;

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
    public bool Dead = false;

    public float PlayerObjectSize;

    private void Start()
    {
        RegistryInstance.PlayerManagerInstance = this;

        Gravity = 9.81f * GravityMultiplier;
        rb = GetComponent<Rigidbody>();

        var mpb = new MaterialPropertyBlock();
        mpb.SetFloat("_RunTimer", 1.6f);
        BallDissolve.SetPropertyBlock(mpb);

        ShieldMaterial.color = new Color(0, 146 / 255, 1, 0); // Hide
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

        float HelicoidalRadius = 0;
        int mask = ~LayerMask.GetMask("Ignore Raycast");
        if (Physics.Raycast(new Vector3(0, 0, rb.position.z), PlatformRotation * Vector3.right, out RaycastHit hit, 100.0f, mask))
        {
            HelicoidalRadius = hit.distance - PlayerObjectSize;
        }

        Vector3 end = PlatformRotation * Vector3.right * HelicoidalRadius;
        end.z = rb.position.z;

        if (!Grounded)
        {
            FallTime += Time.fixedDeltaTime;

            float OffsetRadius = 0.5f * (Gravity) * Mathf.Pow(FallTime, 2);
            PlayerRadius = PhysicsPlayerRadius + OffsetRadius; // SUVAT for gravity displacement s = 0.5g(t ** 2)

            if (PlayerRadius > HelicoidalRadius)
            {
                Grounded = true;
                PlayerRadius = HelicoidalRadius;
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

    public void UpdateShieldColor()
    {
        ShieldMaterial.color = new Color(
            0, 146 / 255,
            1, 0.66f * Mathf.Lerp(0.5f, 1.0f, ShieldHealth / MaxShieldHealth));
    }

    private IEnumerator ShieldFlash()
    {
        Color ShieldColor = new Color(0, 146 / 255, 1, 0.66f * Mathf.Lerp(0.5f, 1.0f, ShieldHealth / MaxShieldHealth));
        Color WhiteColor = new Color(1, 1, 1, 1);
        float Duration = 0;
        while (Duration < 0.1f)
        {
            Duration += Time.deltaTime;
            ShieldMaterial.color = Color.Lerp(ShieldColor, WhiteColor, Duration / 0.1f);
            yield return null;
        }

        while (Duration > 0)
        {
            Duration -= Time.deltaTime;
            ShieldMaterial.color = Color.Lerp(ShieldColor, WhiteColor, Duration / 0.1f);
            yield return null;
        }

        ShieldMaterial.color = ShieldColor;

        if (ShieldHealth == 0)
        {
            ShieldMaterial.color = new Color(0, 146 / 255, 1, 0); // Hide
        }

        MaxShieldHealth = ShieldHealth;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            if (ShieldHealth > 0)
            {
                ShieldHealth--;
                UpdateShieldColor();

                StartCoroutine(ShieldFlash());
                return;
            }

            collision.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");

            //Dead = true;
            //StartCoroutine(DeathEffect());
            //Handheld.Vibrate();
        }

        if (collision.gameObject.CompareTag("PowerUp"))
        {
            CurrentPowerUp = Constants.POWER_UP_LIST[Random.Range(0, Constants.POWER_UP_LIST.Length)];

            if (CurrentPowerUp == Constants.POWER_UP_CAMERA_SHAKE)
            {
                float Magnitude = Random.Range(MinCameraShakeMagnitude, MaxCameraShakeMagnitude);
                if (RegistryInstance.PhotosensitivityMode)
                {
                    Magnitude *= 0.3333f;
                }

                float Duration = Random.Range(MinCameraShakeDuration, MaxCameraShakeDuration);
                StartCoroutine(CameraShake(Duration * Magnitude, Magnitude));
            }
            else if (CurrentPowerUp == Constants.POWER_UP_SHIELD)
            {
                MaxShieldHealth += 3;
                ShieldHealth += 3;
                UpdateShieldColor();
            }
        }
    }

    private IEnumerator CameraShake(float Duration, float ShakeStrength)
    {
        float Timer = Duration;
        Vector3 OriginalPosition;

        while (Timer > 0)
        {
            Timer -= Time.deltaTime;
            OriginalPosition = MainCamera.transform.position;
            MainCamera.transform.position = OriginalPosition + Random.insideUnitSphere * ShakeStrength;
            yield return null;
        }

        OriginalPosition = MainCamera.transform.position;
        MainCamera.transform.position = OriginalPosition;
    }

    private IEnumerator DeathEffect()
    {
        float Timer = 1.6f;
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
        RegistryInstance.HighScore = Mathf.Max((int)transform.position.z - 320, RegistryInstance.HighScore);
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