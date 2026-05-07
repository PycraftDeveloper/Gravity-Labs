using UnityEngine;

[System.Serializable]
public class AudioManager : MonoBehaviour
{
    [Header("Setup")]
    public Registry RegistryInstance;
    public OneShotSetup ButtonClickSound;

    [Header("Misc")]
    public AudioSource SFXSource;

    private void Awake()
    {
        if (RegistryInstance.AudioManagerInstance == null)
        {
            DontDestroyOnLoad(gameObject);
            RegistryInstance.AudioManagerInstance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayClickSound()
    {
        PlayExtendedOneShot(ButtonClickSound);
    }

    public GameObject PlayExtendedOneShot(OneShotSetup Setup)
    {
        GameObject NewAudioSource = new GameObject("SFX_ExtendedOneShot");
        AudioSource ExtendedAudioSourceComponent = NewAudioSource.AddComponent<AudioSource>();
        ExtendedOneShot ExtendedOneShotComponent = NewAudioSource.AddComponent<ExtendedOneShot>();
        ExtendedAudioSourceComponent.clip = Setup._AudioClip;
        ExtendedAudioSourceComponent.volume = RegistryInstance.SFX_Volume * Setup.Volume;
        ExtendedAudioSourceComponent.panStereo = Setup.StereoPan;
        ExtendedAudioSourceComponent.pitch = Random.Range(1.0f - Setup.PitchRange, 1.0f + Setup.PitchRange);
        ExtendedAudioSourceComponent.Play();
        ExtendedOneShotComponent.Lifetime = Setup._AudioClip.length;
        NewAudioSource.transform.parent = SFXSource.transform;
        return NewAudioSource;
    }
}

[System.Serializable]
public class OneShotSetup
{
    public AudioClip _AudioClip;
    [Range(0.0f, 1.0f)] public float Volume = 1.0f;
    [Range(-1.0f, 1.0f)] public float StereoPan = 0.0f;
    [Range(0.0f, 0.15f)] public float PitchRange = 0.15f;
}