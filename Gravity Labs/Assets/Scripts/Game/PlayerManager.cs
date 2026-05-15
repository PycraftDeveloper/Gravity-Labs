using System.Collections;
using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public struct TrailsDictionaryElement
{
    public string Key;
    public GameObject Value;
}

[System.Serializable]
public struct TexturesDictionaryElement
{
    public string Key;
    public Texture Value;
}

public class PlayerManager : MonoBehaviour
{
    [Header("Setup")]
    public Registry RegistryInstance;

    [Header("GameOverScreen")]
    public GameObject GameOverMenuPrefab;

    [Header("Movement")]
    public float GravityMultiplier = 10.0f;

    public float MinSpeed = 30.0f;
    public float MaxSpeed = 60.0f;

    [Header("Cameras")]
    public Camera AdCamera;

    public Camera MainCamera;

    [Header("Death Effect")]
    public Renderer BallDissolve;

    [Header("Shop")]
    [Header("Trails")]
    public List<TrailsDictionaryElement> TrailShopItems;

    [Header("Power Ups")]
    private int CurrentPowerUp = Constants.POWER_UP_NONE;

    [Header("Power Up Effects")]
    public float MinEffectDuration = 5;

    public float MaxEffectDuration = 20;

    [Header("Power Up - Camera Shake")]
    public float MinCameraShakeMagnitude = 0.25f;

    public float MaxCameraShakeMagnitude = 0.5f;

    [Header("Power Up - Shield")]
    public Material ShieldMaterial;

    [HideInInspector] public int ShieldHealth = 0;
    [HideInInspector] public int MaxShieldHealth = 0;

    [Header("Power Up - Speed Change")]
    public float MinSpeedIncreaseModifier = 0.5f;

    public float MaxSpeedIncreaseModifier = 1.5f;
    private float PowerUpSpeedModifier = 1.0f;
    private Coroutine SpeedCoroutine;

    [Header("Power Up - Change Face")]
    private float FaceAngleDelta = 0;

    [Header("Jump Limiter")]
    [HideInInspector] public int AvailableJumps = 0;

    private float GroundedTimer = 0;

    [Header("SFX")]
    public OneShotSetup PowerUpCollectedSound;
    public OneShotSetup DeathSound;

    [Header("Shop")]
    public List<TexturesDictionaryElement> ShopTextures;

    [Header("Misc")]
    public float NumberOfRespawns = 5;
    public float AdFreeRespawns = 3;
    private Rigidbody rb;

    // +1 = one face, -1 = opposite face
    private float dir = 1.0f;

    private float FallTime = 0;
    private bool Grounded = false;
    private float PlayerRadius = 0.0f;
    private float PhysicsPlayerRadius = 0.0f;
    private float PlayerRadiusLastFrame = 0.0f;
    private float Gravity;
    [HideInInspector] public bool Dead = false;
    [HideInInspector] public bool DoShake = false;
    [HideInInspector] public bool DoSlow = false;
    [HideInInspector] public bool DoSpeed = false;
    [HideInInspector] public float SpeedUpScale = 1.0f;

    public float PlayerObjectSize;
    private bool FlippedGravity = false;
    private MaterialPropertyBlock mpb;

    private void Start()
    {
        AvailableJumps = 0;

        RegistryInstance.PlayerManagerInstance = this;

        Gravity = 9.81f * GravityMultiplier;
        rb = GetComponent<Rigidbody>();

        mpb = new MaterialPropertyBlock();
        mpb.SetFloat("_RunTimer", 1.6f);

        Color PlayerSkinColor = Color.white;
        if (RegistryInstance.SelectedSkin == Constants.SHOP_RED_SKIN)
        {
            PlayerSkinColor = new Color(1.0f, 0.0f, 0.0f);
        }
        else if (RegistryInstance.SelectedSkin == Constants.SHOP_ORANGE_SKIN)
        {
            PlayerSkinColor = new Color(1.0f, 0.3352098f, 0.0f);
        }
        else if (RegistryInstance.SelectedSkin == Constants.SHOP_YELLOW_SKIN)
        {
            PlayerSkinColor = new Color(1.0f, 0.8759048f, 0.0f);
        }
        else if (RegistryInstance.SelectedSkin == Constants.SHOP_GREEN_SKIN)
        {
            PlayerSkinColor = new Color(0.0f, 1.0f, 0.2533042f);
        }
        else if (RegistryInstance.SelectedSkin == Constants.SHOP_BLUE_SKIN)
        {
            PlayerSkinColor = new Color(0.0f, 0.7890248f, 1.0f);
        }
        else if (RegistryInstance.SelectedSkin == Constants.SHOP_INDIGO_SKIN)
        {
            PlayerSkinColor = new Color(0.7928543f, 0.0f, 1.0f);
        }
        else if (RegistryInstance.SelectedSkin == Constants.SHOP_VIOLET_SKIN)
        {
            PlayerSkinColor = new Color(1.0f, 0.0f, 0.8135681f);
        }
        else if (RegistryInstance.SelectedSkin == Constants.SHOP_RAINBOW_SKIN)
        {
            StartCoroutine(RandomChangeSkinColor());
        }
        /*else if (RegistryInstance.SelectedSkin == Constants.SHOP_RAINBOW_SKIN)
        {
            Texture SelectedTexture;
            foreach (TexturesDictionaryElement element in ShopTextures)
            {
                if (element.Key == Constants)
            }
            mpb.SetTexture("_Main_Texture", )
        }*/
        mpb.SetColor("_Main_Color", PlayerSkinColor);
        BallDissolve.SetPropertyBlock(mpb);

        ShieldMaterial.color = new Color(0, 146 / 255, 1, 0); // Hide

        if (RegistryInstance.SelectedTrail != Constants.SHOP_NO_TRAIL)
        {
            foreach (TrailsDictionaryElement Element in TrailShopItems)
            {
                if (Element.Key == RegistryInstance.SelectedTrail)
                {
                    Instantiate(Element.Value, transform);
                }
            }
        }
    }

    private IEnumerator RandomChangeSkinColor()
    {
        while (gameObject != null)
        {
            float red = Random.Range(0.0f, 1.0f);
            float green = Random.Range(0.0f, 1.0f);
            float blue = Random.Range(0.0f, 1.0f);

            float ColorOffset = (1.0f - Mathf.Max(red, green, blue)) * 0.5f;
            red += ColorOffset;
            green += ColorOffset;
            blue += ColorOffset;

            Color NewSkinColor = new Color(
                    red,
                    green,
                    blue,
                    1.0f);

            mpb.SetColor("_Main_Color", NewSkinColor);
            BallDissolve.SetPropertyBlock(mpb);

            yield return new WaitForSeconds(1.0f);
        }
    }

    private void FixedUpdate()
    {
        float NewDepth = rb.position.z;

        if (!(rb.position.z > 97 && !FlippedGravity))
        {
            NewDepth = rb.position.z + Mathf.Lerp(MinSpeed, MaxSpeed, rb.position.z / 600.0f) * PowerUpSpeedModifier * Time.fixedDeltaTime;
        }

        float PlatformAngle = NewDepth * 0.5f; // 4 degrees every unit
        float Offset = 0;
        if (dir == -1)
        {
            Offset = 180.0f;
        }

        Quaternion PlatformRotation = Quaternion.Euler(0.0f, 0.0f, (-PlatformAngle) + 22.5f + Offset + FaceAngleDelta);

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
                AvailableJumps++;
            }
        }
        else
        {
            PlayerRadius = HelicoidalRadius;
            GroundedTimer += Time.deltaTime;
            if (GroundedTimer > 0.1f)
            {
                AvailableJumps = Mathf.Clamp(++AvailableJumps, 0, 10);
                GroundedTimer = 0;
            }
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

    public void Respawn()
    {
        float Timer = 1.6f;
        mpb.SetFloat("_RunTimer", Timer);
        BallDissolve.SetPropertyBlock(mpb);

        Dead = false;
        MaxShieldHealth += 3;
        ShieldHealth += 3;

        UpdateShieldColor();
    }

    private void HandlePowerUps()
    {
        RegistryInstance.AudioManagerInstance.PlayExtendedOneShot(PowerUpCollectedSound);
        CurrentPowerUp = Constants.POWER_UP_LIST[Random.Range(0, Constants.POWER_UP_LIST.Length)];

        if (CurrentPowerUp == Constants.POWER_UP_CAMERA_SHAKE)
        {
            float Magnitude = Random.Range(MinCameraShakeMagnitude, MaxCameraShakeMagnitude);
            if (RegistryInstance.PhotosensitivityMode)
            {
                Magnitude *= 0.3333f;
            }

            float Duration = Random.Range(MinEffectDuration, MaxEffectDuration);
            StartCoroutine(CameraShake(Duration * Magnitude, Magnitude));
        }
        else if (CurrentPowerUp == Constants.POWER_UP_SHIELD)
        {
            if (ShieldHealth > 0)
            {
                HandlePowerUps(); // Re-evaluate if player already is shielded
                return;
            }
            MaxShieldHealth = Mathf.Min(3, MaxShieldHealth + 3);
            ShieldHealth = Mathf.Min(3, ShieldHealth + 3);
            UpdateShieldColor();
        }
        else if (CurrentPowerUp == Constants.POWER_UP_SPEED_CHANGE)
        {
            if (SpeedCoroutine != null)
            {
                StopCoroutine(SpeedCoroutine);
            }

            float SpeedChange = Random.Range(MinSpeedIncreaseModifier, MaxSpeedIncreaseModifier);
            if (SpeedChange > 0)
            {
                MaxSpeed *= SpeedChange;
                SpeedUpScale *= SpeedChange;
                DoSpeed = true;
            }
            else
            {
                SpeedCoroutine = StartCoroutine(ChangeSpeed(
                    Random.Range(MinEffectDuration, MaxEffectDuration),
                    SpeedChange));
            }
        }
        else if (CurrentPowerUp == Constants.POWER_UP_FACE_CHANGE)
        {
            FaceAngleDelta += (360.0f / 8.0f) * Random.Range(-8, 9);
        }
        else if (CurrentPowerUp == Constants.POWER_UP_FLIP_GRAVITY)
        {
            OnFlipGravity();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle") && !Dead)
        {
            if (ShieldHealth > 0)
            {
                Destroy(collision.gameObject);

                ShieldHealth--;
                UpdateShieldColor();

                StartCoroutine(ShieldFlash());
                return;
            }

            RegistryInstance.AudioManagerInstance.PlayExtendedOneShot(DeathSound);

            Dead = true;
            StartCoroutine(DeathEffect());
            RegistryInstance.MaxDistance = Mathf.Max(RegistryInstance.MaxDistance, rb.position.z);

#if PLATFORM_ANDROID && !UNITY_EDITOR
                                    Handheld.Vibrate();
#endif
        }

        if (collision.gameObject.CompareTag("PowerUp"))
        {
            HandlePowerUps();
        }
    }

    private IEnumerator ChangeSpeed(float Duration, float SpeedUpMultiplier)
    {
        DoSlow = true;
        float Timer = Duration;

        while (Timer > 0)
        {
            PowerUpSpeedModifier = SpeedUpMultiplier;
            yield return null;
        }

        PowerUpSpeedModifier = 1.0f;
        DoSlow = false;
    }

    private IEnumerator CameraShake(float Duration, float ShakeStrength)
    {
        DoShake = true;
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
        DoShake = false;
    }

    private IEnumerator DeathEffect()
    {
        float Timer = 1.6f;
        mpb.SetFloat("_RunTimer", Timer);
        BallDissolve.SetPropertyBlock(mpb);

        while (Timer > -0.74f)
        {
            Timer -= Time.deltaTime * 7;

            mpb.SetFloat("_RunTimer", Timer);
            BallDissolve.SetPropertyBlock(mpb);

            yield return null;
        }

        RegistryInstance.MoneyEarned = (int)((float)Mathf.Max(0, (int)transform.position.z - 640) / 5.0f); // start making money as soon as tutorial finishes!
        RegistryInstance.HighScore = Mathf.Max((int)transform.position.z - 320, RegistryInstance.HighScore);
        RegistryInstance.CurrentHighScore = (int)transform.position.z - 320;
        GameOverMenu GameOverMenuInstance = Instantiate(GameOverMenuPrefab).GetComponent<GameOverMenu>();
        GameOverMenuInstance.AdCamera = AdCamera;
        GameOverMenuInstance.MainCamera = MainCamera;
    }

    public void OnFlipGravity()
    {
        if (AvailableJumps > 0)
        {
            FlippedGravity = true;

            AvailableJumps--;
            dir *= -1;
            FallTime = 0;
            Grounded = false;
            PhysicsPlayerRadius = -PlayerRadius;
        }
    }
}