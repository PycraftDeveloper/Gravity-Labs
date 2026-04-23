using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.UIElements;

public class Laser : MonoBehaviour
{
    [Header("Laser Prefabs")]
    public GameObject LaserBase;

    public GameObject SparkParticle;
    public GameObject LaserParticles;

    [Header("tmp")]
    private float OneAngle, TwoAngle;

    private Vector3 OnePoint, TwoPoint;
    public float StartAngle = 22.28f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        int LaserSourceOne = Random.Range(0, 8);
        int LaserSourceTwo = Random.Range(0, 8);
        while (LaserSourceTwo == LaserSourceOne)
        {
            LaserSourceTwo = Random.Range(0, 8);
        }

        OneAngle = StartAngle + LaserSourceOne * (1.0f / 8.0f) * 360.0f;
        TwoAngle = StartAngle + LaserSourceTwo * (1.0f / 8.0f) * 360.0f;

        Debug.Log("Laser angles: " + OneAngle + ", " + TwoAngle);

        Vector3 Origin = new Vector3(0, 0, 3.7f);
        Vector3 OneTarget = Quaternion.Euler(0, 0, OneAngle) * Vector3.right * 10;
        OneTarget.z = 3.7f;
        Vector3 TwoTarget = Quaternion.Euler(0, 0, TwoAngle) * Vector3.right * 10;
        TwoTarget.z = 3.7f;

        RaycastHit OneHit;
        gameObject.scene.GetPhysicsScene().Raycast(Origin, OneTarget, out OneHit, Mathf.Infinity);
        OnePoint = OneHit.point;
        OnePoint.z = 3.7f;

        RaycastHit TwoHit;
        gameObject.scene.GetPhysicsScene().Raycast(Origin, TwoTarget, out TwoHit, Mathf.Infinity);
        TwoPoint = TwoHit.point;
        TwoPoint.z = 3.7f;

        GameObject OneLaserBase = Instantiate(LaserBase, transform);
        OneLaserBase.transform.position = OnePoint;
        OneLaserBase.transform.rotation = Quaternion.LookRotation(OneHit.normal, Vector3.up);

        GameObject TwoLaserBase = Instantiate(LaserBase, transform);
        TwoLaserBase.transform.position = TwoPoint;
        TwoLaserBase.transform.rotation = Quaternion.LookRotation(TwoHit.normal, Vector3.up);

        GameObject OneLaserParticles = Instantiate(LaserParticles, transform);
        OneLaserParticles.transform.position = OnePoint;
        OneLaserParticles.transform.rotation = Quaternion.LookRotation(OneHit.normal, Vector3.up);
        OneLaserParticles.transform.position += OneLaserParticles.transform.forward * 0.5f;

        GameObject TwoLaserParticles = Instantiate(LaserParticles, transform);
        TwoLaserParticles.transform.position = TwoPoint;
        TwoLaserParticles.transform.rotation = Quaternion.LookRotation(TwoHit.normal, Vector3.up);
        TwoLaserParticles.transform.position += TwoLaserParticles.transform.forward * 0.5f;
    }

    // Update is called once per frame
    private void Update()
    {
    }
}