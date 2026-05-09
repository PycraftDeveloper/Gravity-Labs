using UnityEngine;

public class GameMusicPlayer : MonoBehaviour
{
    [Header("Setup")]
    public Registry RegistryInstance;

    [Header("Audio")]
    private AudioSource audioSource;
    public AudioClip[] audioClips;

    [Range(0f, 1f)] public float volume = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = audioClips[Random.Range(0, audioClips.Length)];
        audioSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        if (RegistryInstance.AdsDisplaying)
        {
            audioSource.volume = volume * RegistryInstance.Music_Volume * 0.05f;
        }
        else
        {
            audioSource.volume = volume * RegistryInstance.Music_Volume;
        }

        if (!audioSource.isPlaying)
        {
            AudioClip NewAudioClip = audioClips[Random.Range(0, audioClips.Length)];
            while (NewAudioClip == audioSource.clip)
            {
                NewAudioClip = audioClips[Random.Range(0, audioClips.Length)];
            }
            audioSource.clip = NewAudioClip;
            audioSource.Play();
        }
    }
}
