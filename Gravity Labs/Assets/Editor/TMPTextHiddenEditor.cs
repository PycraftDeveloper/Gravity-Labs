using UnityEditor;
using TMPro;

[CustomEditor(typeof(TextMeshProUGUI), true)]
[CanEditMultipleObjects]
public class TMPTextHiddenEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        var iterator = serializedObject.GetIterator();
        iterator.NextVisible(true); // skip script field

        while (iterator.NextVisible(false))
        {
            if (iterator.name == "m_text") continue; // hide the backing text property
            EditorGUILayout.PropertyField(iterator, true);
        }

        serializedObject.ApplyModifiedProperties();
    }
}