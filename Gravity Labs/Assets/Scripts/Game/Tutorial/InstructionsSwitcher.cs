using TMPro;
using UnityEngine;

public class InstructionsSwitcher : MonoBehaviour
{
    public GameObject PC_Instructions;
    public GameObject Mobile_Instructions;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        if (Input.touchSupported)
        {
            PC_Instructions.SetActive(false);
        }
        else
        {
            Mobile_Instructions.SetActive(false);
        }
    }
}