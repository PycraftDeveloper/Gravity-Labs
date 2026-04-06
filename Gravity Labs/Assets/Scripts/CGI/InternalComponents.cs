using System;
using TMPro;
using UnityEngine;

[Serializable]
public struct TranslatedText
{
    [TextArea]
    public string EnglishText;

    [TextArea]
    public string PolishText;

    public TMP_Text TextObject;
}