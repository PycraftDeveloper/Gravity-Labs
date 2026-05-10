using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class RandomColorSkin : MonoBehaviour
{
    public Image SkinImage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(ChooseNewColor());
    }

    private IEnumerator ChooseNewColor()
    {
        while (SkinImage != null)
        {
            float red = Random.Range(0.0f, 1.0f);
            float green = Random.Range(0.0f, 1.0f);
            float blue = Random.Range(0.0f, 1.0f);

            float ColorOffset = (1.0f - Mathf.Max(red, green, blue)) * 0.5f;
            red += ColorOffset;
            green += ColorOffset;
            blue += ColorOffset;

            Color NewSkinColor = new Color(
                    red,
                    green,
                    blue,
                    1.0f);

            SkinImage.color = NewSkinColor;

            yield return new WaitForSeconds(1.0f);
        }
    }
}
