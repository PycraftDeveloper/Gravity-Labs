using UnityEngine;

public class ObjectPlacementCompanion : MonoBehaviour
{
    private bool DrawGuide = false;

    public void DoSomething()
    {
        DrawGuide = true;
    }

    public void OnDrawGizmos()
    {
        if (DrawGuide)
        {
            RaycastHit hit;

            if (gameObject.scene.GetPhysicsScene().Raycast(transform.position, -transform.forward, out hit, Mathf.Infinity))
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(transform.position, hit.point);
            }
            else
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(transform.position, transform.position - transform.forward * 10);
            }
        }
    }
}