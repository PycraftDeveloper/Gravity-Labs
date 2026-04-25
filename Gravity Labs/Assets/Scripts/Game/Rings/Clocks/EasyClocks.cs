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
    [Header("Setup")]
    public Registry RegistryInstance;

    public ObjectModels[] CogModels;
    private List<Transform> Parents = new List<Transform>();
    public Material ObjectMaterial;
    private List<float> ParentRotationMultiplier = new List<float>();
    private float DistanceToEdges = 9.0f;

    public void SpawnCogs()
    {
        foreach (Transform parent in Parents)
        {
            if (parent != null)
            {
                DestroyImmediate(parent.gameObject);
            }
        }
        Parents.Clear();

        string SpawnableMask = Dec2Bin();
        float Angle = 22.28f;
        for (int i = 0; i < 8; i++)
        {
            if (SpawnableMask[i] == '1')
            {
                GameObject Parent = new GameObject("Parent");
                Parent.transform.parent = this.transform;
                Parent.transform.localPosition = new Vector3(Mathf.Cos(Angle * Mathf.Deg2Rad) * DistanceToEdges, Mathf.Sin(Angle * Mathf.Deg2Rad) * DistanceToEdges, 3.699773f);
                Parent.transform.localRotation = Quaternion.Euler(-1.861f, 84.261f, -88.066f);
                Parent.transform.localScale = Vector3.one;
                Parents.Add(Parent.transform);
            }
            Angle += 360.0f / 8.0f;
        }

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
                    ModelRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    Model.tag = "Obstacle";
                }
                foreach (Transform child in Model.transform)
                {
                    ModelRenderer = child.gameObject.GetComponent<Renderer>();
                    if (ModelRenderer != null)
                    {
                        ModelRenderer.material = ObjectMaterial;
                        ModelRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                        child.gameObject.tag = "Obstacle";
                    }
                }
            }
        }

        for (int i = 0; i < Parents.Count; i++)
        {
            ParentRotationMultiplier.Add(Random.Range(25.0f, 175.0f));
        }
    }

    private string Dec2Bin()
    {
        int Value = Random.Range(1, 255);
        string output = "";

        while (Value > 0)
        {
            output += Value % 2;
            Value /= 2;
        }

        while (output.Length < 8)
        {
            output += "0";
        }

        return output;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        SpawnCogs();
    }

    // Update is called once per frame
    private void Update()
    {
        if (transform.position.z - RegistryInstance.PlayerManagerInstance.transform.position.z < 100)
        {
            int i = 0;
            foreach (Transform parent in Parents)
            {
                parent.Rotate(new Vector3(0, Time.deltaTime * ParentRotationMultiplier[i], 0));
                i++;
            }
        }
    }
}