using System.ComponentModel;
using UnityEditor;
using UnityEngine;

public class PlacementCompanion : MonoBehaviour
{
    public PlacementTemplateBase Configuration;

    private bool DrawGuide = false;
    [HideInInspector] public bool Placeable = false;

    [Header("Results")]
    public Vector3 Position;

    public Quaternion Rotation;

    public void ToggleDrawGuide()
    {
        DrawGuide = !DrawGuide;
    }

    public void Place()
    {
        transform.position = Position;
        transform.rotation = Rotation;
#if UNITY_EDITOR
        EditorUtility.SetDirty(gameObject);
        PrefabUtility.RecordPrefabInstancePropertyModifications(transform);
#endif
    }

    public void OnDrawGizmos()
    {
        if (DrawGuide)
        {
            RaycastHit hit;

            if (gameObject.scene.GetPhysicsScene().Raycast(transform.position, -transform.forward, out hit, Mathf.Infinity))
            {
                Gizmos.color = Color.green;
                Vector3 AdjustedHit = hit.point;
                AdjustedHit.z = 3.7f;
                Gizmos.DrawLine(transform.position, hit.point);

                Vector3 up = Vector3.ProjectOnPlane(-transform.forward, hit.normal).normalized;
                Vector3 forward = hit.normal;

                Rotation = Quaternion.LookRotation(forward, up);
                Position = hit.point + forward;
                Position.z = 3.7f;

                Gizmos.color = new Color(0, 1, 0, 0.5f);
                Gizmos.DrawMesh(Configuration.PlacementPreviewMesh, Position, Rotation);

                Placeable = true;
            }
            else
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(transform.position, transform.position - transform.forward * 10);

                Placeable = false;
            }
        }
    }
}