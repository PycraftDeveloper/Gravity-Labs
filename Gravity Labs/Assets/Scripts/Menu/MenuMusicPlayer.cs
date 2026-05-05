using UnityEngine;

public class MenuMusicPlayer : MonoBehaviour
{
    [Header("Setup")]
    public Registry RegistryInstance;

    [Header("Audio")]
    private AudioSource audioSource;
    public AudioClip menuMusicClip;

    [Range(0f, 1f)] public float volume = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = menuMusicClip;
        audioSource.Play();
        audioSource.loop = true;
    }

    // Update is called once per frame
    void Update()
    {
        audioSource.volume = volume * RegistryInstance.Music_Volume;
    }
}
