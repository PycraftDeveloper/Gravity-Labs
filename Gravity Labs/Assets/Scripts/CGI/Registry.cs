using UnityEngine;

[CreateAssetMenu(fileName = "Registry", menuName = "Scriptable Objects/Registry")]
public class Registry : ScriptableObject
{
    public MenuManager MenuManagerInstance;
    public char Language = Constants.LANGUAGE_ENGLISH;
    public bool ChangeLanguage = false;
}