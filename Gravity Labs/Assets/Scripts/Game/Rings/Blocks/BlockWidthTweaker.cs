using UnityEngine;

public class BlockWidthTweaker : MonoBehaviour
{
    [Header("Blocks")]
    public GameObject BlockOne;

    public GameObject BlockTwo;

    public float MaxWidth = 4.46f;
    public float MinWidth = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        float TargetWidth = Random.Range(MinWidth, MaxWidth);
        BlockOne.transform.localScale = new Vector3(
            BlockOne.transform.localScale.x,
            BlockOne.transform.localScale.y, TargetWidth);

        BlockTwo.transform.localScale = new Vector3(
            BlockTwo.transform.localScale.x,
            BlockTwo.transform.localScale.y, TargetWidth);
    }
}