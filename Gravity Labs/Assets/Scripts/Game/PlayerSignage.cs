using UnityEngine;

[ExecuteAlways]
public class PlayerSignage : MonoBehaviour
{
    public Transform PlayerTransform;
    public Vector3 Offset;

    private void Update()
    {
        Vector3 CameraPos = Camera.main.transform.position;
        transform.position = new Vector3(CameraPos.x, CameraPos.y, PlayerTransform.position.z + Offset.z);
    }
}