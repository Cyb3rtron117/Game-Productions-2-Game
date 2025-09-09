using System.Linq;
using UnityEngine;

public class Reader : MonoBehaviour
{
    public string RequiredCard;
    public Animator Door_Animator;
    public bool IsLocked = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (RequiredCard == null)
        {
            print("No Card Assigned");
        }
        if(Door_Animator != null)
        {
            LockDoor();
        }
        else
        {
            print("Door Not Assigned");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerStay(Collider other)
    {
        if ((other.tag == "Player") && FirstPersonController.IsInteracting)
        {
            if(other.gameObject.GetComponent<Inventory>().playerInv.Contains(RequiredCard))
            {
                print("has card");
                IsLocked = false;
                UpdateDoor();
            }
            else
            {
                print("doesnt have card");
            }
        }
    }
    public void LockDoor()
    {
        IsLocked = true;
        UpdateDoor();
    }

    void UpdateDoor()
    {
        Door_Animator.SetBool("Locked", IsLocked);
    }
}
