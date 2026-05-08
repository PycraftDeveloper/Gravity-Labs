using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.Rendering.UI;

public class Laser : MonoBehaviour
{
    [Header("Setup")]
    public Registry RegistryInstance;

    [Header("Laser Prefabs")]
    public GameObject LaserBase;

    public GameObject LaserParticles;

    [Header("Collider")]
    public GameObject RingCollider;

    [Header("Spark Particles")]
    public ParticleSystem OneSparks;

    public ParticleSystem TwoSparks;

    [Header("SFX")]
    public AudioClip LaserSound;
    public AudioSource LaserAudioSource;

    [Header("Misc")]
    private float OneAngle, TwoAngle;

    private Vector3 OnePoint, TwoPoint;

    private List<ParticleSystem> LaserParticleSystems = new List<ParticleSystem>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        int LaserSourceOne = Random.Range(0, 8);
        int LaserSourceTwo = Random.Range(0, 8);
        while (LaserSourceTwo == LaserSourceOne)
        {
            LaserSourceTwo = Random.Range(0, 8);
        }

        float StartAngle = 382.2f + transform.rotation.eulerAngles.z;

        OneAngle = StartAngle + LaserSourceOne * (1.0f / 8.0f) * 360.0f;
        TwoAngle = StartAngle + LaserSourceTwo * (1.0f / 8.0f) * 360.0f;

        Vector3 Origin = new Vector3(0, 0, 3.7f);
        Vector3 OneTarget = Quaternion.Euler(0, 0, OneAngle) * Vector3.right * 10;
        OneTarget.z = 3.7f;
        Vector3 TwoTarget = Quaternion.Euler(0, 0, TwoAngle) * Vector3.right * 10;
        TwoTarget.z = 3.7f;

        RaycastHit OneHit;
        gameObject.scene.GetPhysicsScene().Raycast(Origin, OneTarget, out OneHit, Mathf.Infinity);
        OnePoint = OneHit.point;
        OnePoint.z = transform.position.z + 3.7f;

        RaycastHit TwoHit;
        gameObject.scene.GetPhysicsScene().Raycast(Origin, TwoTarget, out TwoHit, Mathf.Infinity);
        TwoPoint = TwoHit.point;
        TwoPoint.z = transform.position.z + 3.7f;

        GameObject OneLaserBase = Instantiate(LaserBase, transform);
        OneLaserBase.transform.position = OnePoint;
        OneLaserBase.transform.rotation = Quaternion.LookRotation(OneHit.normal, Vector3.up);
        OneSparks.transform.position = OnePoint;
        OneSparks.transform.rotation = Quaternion.LookRotation(OneHit.normal, Vector3.up);

        GameObject TwoLaserBase = Instantiate(LaserBase, transform);
        TwoLaserBase.transform.position = TwoPoint;
        TwoLaserBase.transform.rotation = Quaternion.LookRotation(TwoHit.normal, Vector3.up);
        TwoSparks.transform.position = TwoPoint;
        TwoSparks.transform.rotation = Quaternion.LookRotation(TwoHit.normal, Vector3.up);

        GameObject OneLaserParticles = Instantiate(LaserParticles, transform);
        OneLaserParticles.transform.position = OnePoint;
        OneLaserParticles.transform.rotation = Quaternion.LookRotation(OneHit.normal, Vector3.up);
        OneLaserParticles.transform.position += OneLaserParticles.transform.forward * 0.5f;
        OneLaserParticles.transform.LookAt(TwoPoint);
        foreach (Transform child in OneLaserParticles.transform)
        {
            ParticleSystem ps = child.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                LaserParticleSystems.Add(ps);
            }
        }

        GameObject TwoLaserParticles = Instantiate(LaserParticles, transform);
        TwoLaserParticles.transform.position = TwoPoint;
        TwoLaserParticles.transform.rotation = Quaternion.LookRotation(TwoHit.normal, Vector3.up);
        TwoLaserParticles.transform.position += TwoLaserParticles.transform.forward * 0.5f;
        TwoLaserParticles.transform.LookAt(OnePoint);
        foreach (Transform child in TwoLaserParticles.transform)
        {
            ParticleSystem ps = child.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                LaserParticleSystems.Add(ps);
            }
        }

        RingCollider.transform.parent.rotation = new Quaternion(0, 0, 0.707106829f, 0.707106829f);

        RingCollider.transform.position = (OnePoint + TwoPoint) / 2.0f;
        RingCollider.transform.localRotation = Quaternion.LookRotation(OnePoint - TwoPoint, Vector3.up);

        if (LaserAudioSource != null)
        {
            LaserAudioSource.clip = LaserSound;
            LaserAudioSource.volume = RegistryInstance.SFX_Volume;
            LaserAudioSource.loop = true;
        }

        StartCoroutine(ManageBehaviour());
    }

    private void Update()
    {
        if (RegistryInstance.AdsDisplaying)
        {
            LaserAudioSource.volume = 0;
        }
        else
        {
            LaserAudioSource.volume = RegistryInstance.SFX_Volume;
        }
    }

    private IEnumerator ManageBehaviour()
    {
        if (transform.position.z - RegistryInstance.PlayerManagerInstance.transform.position.z > 100)
        {
            yield return null;
            StartCoroutine(ManageBehaviour());
        }
        else
        {
            if (OneSparks != null)
                OneSparks.Play();
            if (TwoSparks != null)
                TwoSparks.Play();

            yield return new WaitForSeconds(Random.Range(0.1f, 2f));

            if (OneSparks != null)
                OneSparks.Stop(true, ParticleSystemStopBehavior.StopEmitting);

            if (TwoSparks != null)
                TwoSparks.Stop(true, ParticleSystemStopBehavior.StopEmitting);

            foreach (ParticleSystem ps in LaserParticleSystems)
            {
                ps.Play();
            }

            if (LaserAudioSource != null)
            {
                LaserAudioSource.Play();
            }

            if (RingCollider != null)
                RingCollider.SetActive(true);

            yield return new WaitForSeconds(Random.Range(0.5f, 2f));
            foreach (ParticleSystem ps in LaserParticleSystems)
            {
                ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }

            if (LaserAudioSource != null)
            {
                LaserAudioSource.Stop();
            }

            if (RingCollider != null)
                RingCollider.SetActive(false);

            StartCoroutine(ManageBehaviour());
        }
    }
}