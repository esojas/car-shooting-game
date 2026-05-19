using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    [SerializeField] private AudioSource soundFXObject;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public void PlaySoundFXClip(AudioClip audioClip, Transform spawnTransform, float volume)
    {
        AudioSource audioSource = Instantiate(soundFXObject, spawnTransform.position, Quaternion.identity);

        audioSource.clip = audioClip;

        audioSource.volume = volume;   

        audioSource.Play();

        float length = audioSource.clip.length;

        Destroy(audioSource.gameObject, length);

    }

    public void PlaySoundFXClipWithRandomPitch(AudioClip audioClip, Transform spawnTransform, float volume, float minPitch = 0.9f, float maxPitch = 1.1f)
    {
        AudioSource audioSource = Instantiate(soundFXObject, spawnTransform.position, Quaternion.identity);
        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.pitch = Random.Range(minPitch, maxPitch); // Random pitch
        audioSource.Play();

        float length = audioSource.clip.length;
        Destroy(audioSource.gameObject, length);
    }

    public AudioSource PlayLoopingSoundFX(AudioClip audioClip, Transform parentTransform, float volume, bool is3D = true)
    {
        AudioSource audioSource = Instantiate(soundFXObject, parentTransform.position, Quaternion.identity, parentTransform);
        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.loop = true;

        // Enable 3D spatial audio
        if (is3D)
        {
            audioSource.spatialBlend = 1f; // 0 = 2D, 1 = 3D
            audioSource.rolloffMode = AudioRolloffMode.Linear; // or Logarithmic
            audioSource.minDistance = 20f; // Full volume within this distance
            audioSource.maxDistance = 150f; // Sound completely fades at this distance
        }

        audioSource.Play();
        return audioSource;
    }

    public void PlaySoundFX3DWithPitch(AudioClip audioClip, Transform parentTransform, float volume, float minDistance, float maxDistance, bool randomizePitch = true, float minPitch = 0.9f, float maxPitch = 1.1f)
    {
        AudioSource audioSource = Instantiate(soundFXObject, parentTransform.position, Quaternion.identity, parentTransform);
        audioSource.clip = audioClip;
        audioSource.volume = volume;

        // 3D audio settings
        audioSource.spatialBlend = 1f;
        audioSource.rolloffMode = AudioRolloffMode.Linear;
        audioSource.minDistance = minDistance;
        audioSource.maxDistance = maxDistance;
        audioSource.dopplerLevel = 1f;

        // Pitch randomization
        if (randomizePitch)
        {
            audioSource.pitch = Random.Range(minPitch, maxPitch);
        }

        audioSource.Play();

        float length = audioSource.clip.length;
        Destroy(audioSource.gameObject, length);
    }

    public AudioSource PlayLoopingSoundFX3DWithPitch(AudioClip audioClip, Transform parentTransform, float volume, float minDistance, float maxDistance, bool randomizePitch = true, float minPitch = 0.9f, float maxPitch = 1.1f)
    {
        AudioSource audioSource = Instantiate(soundFXObject, parentTransform.position, Quaternion.identity, parentTransform);
        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.loop = true;

        // 3D audio settings
        audioSource.spatialBlend = 1f;
        audioSource.rolloffMode = AudioRolloffMode.Linear;
        audioSource.minDistance = minDistance;
        audioSource.maxDistance = maxDistance;
        audioSource.dopplerLevel = 0f;

        // Pitch randomization
        if (randomizePitch)
        {
            audioSource.pitch = Random.Range(minPitch, maxPitch);
        }

        audioSource.Play();
        return audioSource;
    }

    public AudioSource CreateLoopingAudioSource3D(AudioClip audioClip, Transform parentTransform, float volume, float minDistance = 1f, float maxDistance = 20f, bool autoPlay = true)
    {
        AudioSource audioSource = Instantiate(soundFXObject, parentTransform.position, Quaternion.identity, parentTransform);
        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.loop = true;
        audioSource.spatialBlend = 1f;
        audioSource.rolloffMode = AudioRolloffMode.Linear;
        audioSource.minDistance = minDistance;
        audioSource.maxDistance = maxDistance;
        audioSource.dopplerLevel = 0f;
        audioSource.playOnAwake = false;

        if (autoPlay)
        {
            audioSource.Play();
        }

        return audioSource;
    }

    public AudioSource PlayLoopingMusic(AudioClip audioClip, float volume)
    {
        AudioSource audioSource = Instantiate(soundFXObject, transform.position, Quaternion.identity);
        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.loop = true;
        audioSource.spatialBlend = 0f; // 2D audio (no 3D positioning)
        audioSource.Play();

        return audioSource;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
