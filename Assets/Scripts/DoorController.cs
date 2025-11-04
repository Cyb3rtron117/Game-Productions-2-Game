using UnityEngine;
using UnityEngine.Audio;

public class DoorController : MonoBehaviour
{
    
    public Animator doorAnimator;
    private bool unlocked = false;

    [Header("Sound")]
    public AudioSource DoorSound;

    void Start()
    {
        UpdateDoorAnimation();
    }

    public void UnlockDoor()
    {
        unlocked = true;
        UpdateDoorAnimation();
        if (DoorSound != null)
        {
            //AudioManager.Instance.PlaySFX(AudioManager.Instance.doorUnlockClip);
        }
    }

    public void LockDoor()
    {
        unlocked = false;
        UpdateDoorAnimation();
        if (DoorSound != null)
        {
            //AudioManager.Instance.PlaySFX(AudioManager.Instance.doorUnlockClip);
        }
    }


    void UpdateDoorAnimation()
    {
        if (doorAnimator != null)
        {
                doorAnimator.SetBool("Unlocked", unlocked);
            
        }


    }

    public void PlayUnlockSound()
    {
        DoorSound.volume = Random.Range(0.2f, 0.7f);
        DoorSound.Play();
    }

    public void PlayLockSound()
    {
        DoorSound.volume = Random.Range(0.2f, 0.7f);
        DoorSound.Play();
    }
}
