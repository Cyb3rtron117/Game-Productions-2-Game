using UnityEngine;


public class AudioManager : MonoBehaviour
{   
    // Music References
    public static AudioManager Instance;
    public AudioClip backgroundMusic;
    public AudioSource musicSource;
    [Range(0f, 1f)] public float musicVolume = 0.5f;
    [Range(0f, 1f)]
    public float sfxVolume = 0.8f;



    //Card References

    public AudioClip cardPickUpClip;
    public AudioClip cardDropClip;

    // Door References

    public AudioClip doorUnlockClip;
    public AudioClip doorLockClip;
    public AudioClip doorOpenClip;
    public AudioClip doorCloseClip;
    private AudioSource sfxSource;
    

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;
        }
        else
        {
            Destroy(gameObject);
        }
        if (backgroundMusic != null)
        {
            PlayMusic(backgroundMusic);
        }

    }
    public void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;
        musicSource.clip = clip;
        musicSource.volume = musicVolume;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip, volume);
        }
    }
}
