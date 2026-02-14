using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public Transform PlayerTransform;
    public Vector3 CameraOffset;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
    }

    // Update is called once per frame
    private void Update()
    {
        transform.position = new Vector3(0, 0, PlayerTransform.position.z) + CameraOffset;
    }
}