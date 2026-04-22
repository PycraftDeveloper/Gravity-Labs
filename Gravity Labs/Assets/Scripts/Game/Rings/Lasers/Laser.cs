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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        float StartAngle = 22.28f;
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
        Vector3 OneTarget = Quaternion.Euler(OneAngle, 0, 0) * Vector3.forward * 10;
        OneTarget.z = 3.7f;
        Vector3 TwoTarget = Quaternion.Euler(TwoAngle, 0, 0) * Vector3.forward * 10;
        TwoTarget.z = 3.7f;

        RaycastHit OneHit;
        gameObject.scene.GetPhysicsScene().Raycast(Origin, OneTarget, out OneHit, Mathf.Infinity);

        RaycastHit TwoHit;
        gameObject.scene.GetPhysicsScene().Raycast(Origin, TwoTarget, out TwoHit, Mathf.Infinity);

        GameObject OneLaserBase = Instantiate(LaserBase, transform);
        OneLaserBase.transform.position = OneHit.point;
        OneLaserBase.transform.rotation = Quaternion.LookRotation(OneHit.normal, Vector3.up);

        GameObject TwoLaserBase = Instantiate(LaserBase, transform);
        TwoLaserBase.transform.position = TwoHit.point;
        TwoLaserBase.transform.rotation = Quaternion.LookRotation(TwoHit.normal, Vector3.up);
    }

    // Update is called once per frame
    private void Update()
    {
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Vector3 Origin = new Vector3(0, 0, 3.7f);
        Vector3 Target = Quaternion.Euler(OneAngle, 0, 0) * Vector3.forward * 10;
        Target.z = 3.7f;
        Gizmos.DrawLine(Origin, Target);
        //Gizmos.DrawLine(Origin, Origin + Quaternion.Euler(TwoAngle, 0, 0) * Vector3.forward * 10);
    }
}