using UnityEngine;

public class DoorController : MonoBehaviour
{
    
    public Animator doorAnimator;
    private bool unlocked = false;

    void Start()
    {
        UpdateDoorAnimation();
    }

    public void UnlockDoor()
    {
        unlocked = true;
        UpdateDoorAnimation();
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.doorUnlockClip);
    }

    public void LockDoor()
    {
        unlocked = false;
        UpdateDoorAnimation();
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.doorUnlockClip);
    }

    public void PlayDoorOpenSound()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.doorOpenClip);
    }

    public void PlayDoorCloseSound()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.doorCloseClip);
    }

    void UpdateDoorAnimation()
    {
        if (doorAnimator != null)
        {
            doorAnimator.SetBool("Unlocked", unlocked);
        }


    }
}
