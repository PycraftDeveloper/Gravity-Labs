using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(EasyClocks))]
public class EasyClocksEditor : Editor
{
    [Header("Setup")]
    public Registry RegistryInstance;

    public static void DrawUILine(Color color, int thickness = 2, int padding = 10)
    {
        Rect r = EditorGUILayout.GetControlRect(GUILayout.Height(padding + thickness));

        r.height = thickness;

        EditorGUI.DrawRect(r, color);
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        // Draw all fields EXCEPT the Language string
        SerializedProperty iterator = serializedObject.GetIterator();
        iterator.NextVisible(true); // skip script reference

        while (iterator.NextVisible(false))
        {
            EditorGUILayout.PropertyField(iterator, true);
        }

        EditorGUILayout.Space(10);

        // Draw custom language buttons
        var easycogs = (EasyClocks)target;

        DrawUILine(Color.black);

        EditorGUILayout.LabelField("Spawner", EditorStyles.boldLabel);

        if (GUILayout.Button("Spawn Cogs"))
        {
            easycogs.SpawnCogs();
            EditorUtility.SetDirty(easycogs);
        }

        serializedObject.ApplyModifiedProperties();
    }
}