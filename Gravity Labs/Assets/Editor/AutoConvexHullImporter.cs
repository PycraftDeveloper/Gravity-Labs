using UnityEngine;
using UnityEditor;

public class AutoConvexColliderImporter : AssetPostprocessor
{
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
        else if (g.name == "Saw")
        {
            // Remove MeshCollider if it exists
            var meshCol = g.GetComponent<MeshCollider>();
            if (meshCol != null)
            {
                Object.DestroyImmediate(meshCol, true);
            }

            // Add a BoxCollider instead
            var boxCol = g.AddComponent<CapsuleCollider>();
            boxCol.isTrigger = false; // or true if needed
        }
    }
}