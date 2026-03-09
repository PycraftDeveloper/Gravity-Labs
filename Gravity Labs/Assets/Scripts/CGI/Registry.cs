using UnityEngine;

[CreateAssetMenu(fileName = "Registry", menuName = "Scriptable Objects/Registry")]
public class Registry : ScriptableObject
{
    public MenuManager MenuManagerInstance;
    public string Language = Constants.LANGUAGE_ENGLISH;
    public bool PhotosensitivityMode = true;
    public int Money = 0;
    public int MoneyEarned = 0;
    public bool DidPayToRemoveAds = false;
}