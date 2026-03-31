using UnityEngine;

[ExecuteAlways]
public class PlayerSignage : MonoBehaviour
{
    public Transform PlayerTransform;
    public Vector3 Offset;

    private void Update()
    {
        transform.position = new Vector3(0, 0, PlayerTransform.position.z + Offset.z);
    }
}