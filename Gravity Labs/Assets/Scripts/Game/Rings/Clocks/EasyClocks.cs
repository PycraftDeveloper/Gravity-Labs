using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public struct ObjectModels
{
    public GameObject Model;
    public float LocalScale;
    public Quaternion LocalRotation;
}

public class EasyClocks : MonoBehaviour
{
    public ObjectModels[] CogModels;
    public Transform[] Parents;
    public Material ObjectMaterial;
    private List<float> ParentRotationMultiplier = new List<float>();

    public void SpawnCogs()
    {
        foreach (Transform parent in Parents)
        {
            if (parent != null)
            {
                while (parent.childCount > 0)
                {
                    DestroyImmediate(parent.GetChild(0).gameObject);
                }

                int index = Random.Range(0, CogModels.Length);
                GameObject Model = Instantiate(CogModels[index].Model, parent);
                Model.transform.localPosition = Vector3.zero;
                Model.transform.localScale = Vector3.one * CogModels[index].LocalScale;
                Model.transform.localRotation = CogModels[index].LocalRotation;

                Renderer ModelRenderer = Model.GetComponent<Renderer>();
                if (ModelRenderer != null)
                {
                    ModelRenderer.material = ObjectMaterial;
                }
                foreach (Transform child in Model.transform)
                {
                    ModelRenderer = child.gameObject.GetComponent<Renderer>();
                    if (ModelRenderer != null)
                    {
                        ModelRenderer.material = ObjectMaterial;
                    }
                }
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        SpawnCogs();

        for (int i = 0; i < Parents.Length; i++)
        {
            ParentRotationMultiplier.Add(Random.Range(25.0f, 175.0f));
        }
    }

    // Update is called once per frame
    private void Update()
    {
        int i = 0;
        foreach (Transform parent in Parents)
        {
            parent.Rotate(new Vector3(0, Time.deltaTime * ParentRotationMultiplier[i], 0));
            i++;
        }
    }
}