using UnityEngine;

[ExecuteAlways]
public class LocalizedTextApplier : MonoBehaviour
{
    [Header("Setup")]
    public Registry RegistryInstance;

    [Header("Translation")]
    public TranslatedText[] TranslatedTextInstances;

    protected virtual void Update()
    {
        Apply();
    }

    private void Apply()
    {
        if (TranslatedTextInstances == null || RegistryInstance == null)
            return;

        foreach (var entry in TranslatedTextInstances)
        {
            if (entry.TextObject == null)
            {
                continue;
            }

            if (RegistryInstance.Language == Constants.LANGUAGE_ENGLISH)
            {
                entry.TextObject.text = entry.EnglishText;
            }
            else
            {
                entry.TextObject.text = entry.PolishText;
            }
        }
    }
}