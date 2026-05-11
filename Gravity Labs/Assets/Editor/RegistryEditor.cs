using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Registry))]
public class RegistryEditor : Editor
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
            if (iterator.name == "Language") continue; // skip language field
            EditorGUILayout.PropertyField(iterator, true);
        }

        EditorGUILayout.Space(10);

        // Draw custom language buttons
        var registry = (Registry)target;

        EditorGUILayout.LabelField("Unmodifiable", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("MaxDistance: " + registry.MaxDistance);

        DrawUILine(Color.black);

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

        DrawUILine(Color.black);

        EditorGUILayout.LabelField("Obstacle Override", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Spikes"))
        {
            registry.ObstacleMode = Constants.OBSTACLE_SPIKES;
            EditorUtility.SetDirty(registry);
        }

        if (GUILayout.Button("Blocks"))
        {
            registry.ObstacleMode = Constants.OBSTACLE_BLOCKS;
            EditorUtility.SetDirty(registry);
        }

        if (GUILayout.Button("Clock"))
        {
            registry.ObstacleMode = Constants.OBSTACLE_CLOCKS;
            EditorUtility.SetDirty(registry);
        }

        EditorGUILayout.EndHorizontal();
        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Saws"))
        {
            registry.ObstacleMode = Constants.OBSTACLE_SAWS;
            EditorUtility.SetDirty(registry);
        }

        if (GUILayout.Button("Lasers"))
        {
            registry.ObstacleMode = Constants.OBSTACLE_LASERS;
            EditorUtility.SetDirty(registry);
        }

        EditorGUILayout.EndHorizontal();

        if (GUILayout.Button("Default"))
        {
            registry.ObstacleMode = Constants.NO_OVERRIDE;
            EditorUtility.SetDirty(registry);
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Current:", registry.ObstacleMode);

        EditorGUILayout.Space();
        EditorGUILayout.Space();
        EditorGUILayout.Space();
        DrawUILine(Color.black);
        GUIStyle style = new GUIStyle(GUI.skin.button);
        style.normal.textColor = Color.red;
        if (GUILayout.Button("Reset", style))
        {
            Debug.Log("Resetting to defaults!");
            RegistryInstance.Language = Constants.LANGUAGE_ENGLISH;
            RegistryInstance.PhotosensitivityMode = true;
            RegistryInstance.Money = 0;
            RegistryInstance.MoneyEarned = 0;
            RegistryInstance.DidPayToRemoveAds = false;
            RegistryInstance.LoadedSave = false;
            RegistryInstance.Music_Volume = 0.75f;
            RegistryInstance.SFX_Volume = 0.75f;
            RegistryInstance.HighScore = 0;
            RegistryInstance.CachedLeaderboardData = new List<LeaderboardElement>();
            RegistryInstance.PlayerName = null;
            RegistryInstance.PlayerManagerInstance = null;
            RegistryInstance.NoticeShownToUsers = false;
            RegistryInstance.MaxDistance = 0;
            RegistryInstance.ObstacleMode = Constants.NO_OVERRIDE;
            RegistryInstance.PurchasedItems = new List<string>() { Constants.SHOP_RED_SKIN };
            RegistryInstance.SelectedTrail = Constants.SHOP_NO_TRAIL;
            RegistryInstance.SelectedSkin = Constants.SHOP_RED_SKIN;
        }

        serializedObject.ApplyModifiedProperties();
    }
}