using UnityEditor;
using UnityEngine;

public class AutoConvexColliderImporter : AssetPostprocessor
{
    private void OnPostprocessModel(GameObject g)
    {
        if (g.name == "Saw")
        {
            var collider = g.GetComponent<MeshCollider>();
            collider.convex = true;
        }
    }
}