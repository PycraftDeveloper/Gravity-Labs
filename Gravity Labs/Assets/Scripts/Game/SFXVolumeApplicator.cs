using UnityEngine;

public class SFXVolumeApplicator : MonoBehaviour
{
    [Header("Setup")]
    public Registry RegistryInstance;

    private AudioSource source;
    [Range(0.0f, 1.0f)] public float Volume = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        source = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    private void Update()
    {
        source.volume = Volume * RegistryInstance.SFX_Volume;
    }
}