using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Registry))]
public class RegistryEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        // Draw all fields EXCEPT the Language string
        SerializedProperty iterator = serializedObject.GetIterator();
        iterator.NextVisible(true); // skip script reference

        while (iterator.NextVisible(false))
        {
            if (iterator.name == "Language") continue; // skip language field
            EditorGUILayout.PropertyField(iterator, true);
        }

        EditorGUILayout.Space(10);

        // Draw custom language buttons
        var registry = (Registry)target;

        EditorGUILayout.LabelField("Language", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("English"))
        {
            registry.Language = Constants.LANGUAGE_ENGLISH;
            EditorUtility.SetDirty(registry);
        }

        if (GUILayout.Button("Polish"))
        {
            registry.Language = Constants.LANGUAGE_POLISH;
            EditorUtility.SetDirty(registry);
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Current:", registry.Language);

        serializedObject.ApplyModifiedProperties();
    }
}