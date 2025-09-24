using UnityEngine;

public class DoorController : MonoBehaviour
{
    [Header("Door")]
    public Animator doorAnimator;
    public bool startLocked = true;

    private bool locked;

    void Start()
    {
        locked = startLocked;
        UpdateDoorAnimation();
    }

    public void UnlockDoor()
    {
        locked = false;
        UpdateDoorAnimation();
    }

    public void LockDoor()
    {
        locked = true;
        UpdateDoorAnimation();
    }

    void UpdateDoorAnimation()
    {
        if (doorAnimator != null)
        {
            doorAnimator.SetBool("Locked", locked);
        }
    }
}
