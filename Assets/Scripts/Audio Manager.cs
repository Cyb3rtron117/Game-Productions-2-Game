using UnityEngine;


public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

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
    }

    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip, volume);
        }
    }
}
