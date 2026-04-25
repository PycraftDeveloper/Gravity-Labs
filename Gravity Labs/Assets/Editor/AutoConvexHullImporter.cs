using UnityEngine;
using UnityEditor;

public class AutoConvexColliderImporter : AssetPostprocessor
{
    private void Handle_UCX_Meshes(GameObject g)
    {
        Debug.Log($"Processing {g.name} for UCX colliders.");

        Transform model = g.transform.Find("Model");
        Transform ucx = g.transform.Find("UCX");

        if (model == null)
        {
            Debug.LogError("Model not found in the imported asset.");
            return;
        }

        if (ucx == null)
        {
            Debug.LogError("Collision mesh 'UCX' not found in the imported asset.");
            return;
        }

        // Remove any existing colliders
        foreach (var mc in g.GetComponentsInChildren<MeshCollider>())
            Object.DestroyImmediate(mc, true);

        // Get the collision mesh
        Mesh collisionMesh = ucx.GetComponent<MeshFilter>().sharedMesh;

        // Add MeshCollider to the main Saw object
        var collider = model.gameObject.AddComponent<MeshCollider>();
        collider.sharedMesh = collisionMesh;
        collider.convex = true;

        // Remove the UCX mesh from rendering
        Object.DestroyImmediate(ucx.GetComponent<MeshRenderer>(), true);
    }

    private void OnPostprocessModel(GameObject g)
    {
        if (g.name == "Saw")
        {
            // Remove MeshCollider if it exists
            var meshCol = g.GetComponent<MeshCollider>();
            if (meshCol != null)
            {
                meshCol.convex = true;
            }
        }
        else if (g.name == "Gear_1")
        {
            Handle_UCX_Meshes(g);
        }
        else if (g.name == "Gear_2")
        {
            Handle_UCX_Meshes(g);
        }
        else if (g.name == "Gear_3")
        {
            Handle_UCX_Meshes(g);
        }
        else if (g.name == "Gear_4")
        {
            Handle_UCX_Meshes(g);
        }
        else if (g.name == "Gear_5")
        {
            Handle_UCX_Meshes(g);
        }
        else if (g.name == "Gear_6")
        {
            Handle_UCX_Meshes(g);
        }
        else if (g.name == "Gear_7")
        {
            Handle_UCX_Meshes(g);
        }
        else if (g.name == "Gear_8")
        {
            Handle_UCX_Meshes(g);
        }
        else if (g.name == "Gear_9")
        {
            Handle_UCX_Meshes(g);
        }
        else if (g.name == "Gear_10")
        {
            Handle_UCX_Meshes(g);
        }
        else if (g.name == "Gear_11")
        {
            Handle_UCX_Meshes(g);
        }
    }
}