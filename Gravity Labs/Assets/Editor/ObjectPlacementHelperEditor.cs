using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ObjectPlacementCompanion))]
public class MyScript2Editor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        ObjectPlacementCompanion comp = (ObjectPlacementCompanion)target;

        if (GUILayout.Button("Position"))
        {
            comp.DoSomething();
        }
    }
}