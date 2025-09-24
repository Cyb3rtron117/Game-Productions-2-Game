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
    }

    public void LockDoor()
    {
        unlocked = false;
        UpdateDoorAnimation();
    }

    void UpdateDoorAnimation()
    {
        if (doorAnimator != null)
        {
            doorAnimator.SetBool("Unlocked", unlocked);
        }
    }
}
