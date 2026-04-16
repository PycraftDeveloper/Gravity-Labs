using UnityEngine;

[System.Serializable]
public struct ObjectModels
{
    public GameObject Model;
    public float Scale;
    public Vector3 LocalPosition;
}

public class EasyClocks : MonoBehaviour
{
    public ObjectModels[] CogModels;
    public Transform[] Parents;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        foreach (Transform parent in Parents)
        {
            if (parent != null)
            {
                int index = Random.Range(0, CogModels.Length);
                GameObject Model = Instantiate(CogModels[index].Model, parent);
                Model.transform.localPosition = CogModels[index].LocalPosition;
                Model.transform.localScale = Vector3.one * CogModels[index].Scale;
            }
        }
    }

    // Update is called once per frame
    private void Update()
    {
    }
}