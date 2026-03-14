using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PlacementCompanion))]
public class PlacementUtility : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        PlacementCompanion comp = (PlacementCompanion)target;

        if (GUILayout.Button("Position"))
        {
            comp.ToggleDrawGuide();
        }

        if (comp.Placeable && GUILayout.Button("Place"))
        {
            comp.Place();
        }
    }
}