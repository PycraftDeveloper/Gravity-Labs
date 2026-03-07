using UnityEngine;

[CreateAssetMenu(fileName = "Registry", menuName = "Scriptable Objects/Registry")]
public class Registry : ScriptableObject
{
    public MenuManager MenuManagerInstance;
    public string Language = Constants.LANGUAGE_ENGLISH;
}