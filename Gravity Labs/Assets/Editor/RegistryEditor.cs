using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using static UnityEngine.LowLevelPhysics2D.PhysicsLayers;

[CustomEditor(typeof(Registry))]
public class RegistryEditor : Editor
{
    [Header("Setup")]
    public Registry RegistryInstance;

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

        if (GUILayout.Button("Reset"))
        {
            Debug.Log("Resetting to defaults!");
            RegistryInstance.Language = Constants.LANGUAGE_ENGLISH;
            RegistryInstance.PhotosensitivityMode = true;
            RegistryInstance.Money = 0;
            RegistryInstance.MoneyEarned = 0; ;
            RegistryInstance.DidPayToRemoveAds = false;
            RegistryInstance.LoadedSave = false;
            RegistryInstance.Music_Volume = 0.75f;
            RegistryInstance.SFX_Volume = 0.75f;
            RegistryInstance.HighScore = 0;
            RegistryInstance.CachedLeaderboardData = new List<LeaderboardElement>();
            RegistryInstance.PlayerName = null;
            RegistryInstance.PlayerManagerInstance = null;
            RegistryInstance.NoticeShownToUsers = false;
        }

        serializedObject.ApplyModifiedProperties();
    }
}