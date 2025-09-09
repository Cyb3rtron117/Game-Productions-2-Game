using System.Linq;
using UnityEngine;

public class Reader : MonoBehaviour
{
    public string RequiredCard;
    public Animator Door_Animator;
    public bool IsLocked = true;

    public GameObject InteractText;
    public Animator CanvasAnim;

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
        if ((other.tag == "Player") && FirstPersonController.IsInteracting && IsLocked)
        {
            if(other.gameObject.GetComponent<Inventory>().playerInv.Contains(RequiredCard))
            {
                print("has card");
                IsLocked = false;
                UpdateDoor();
                InteractText.SetActive(false);
            }
            else
            {
                print("doesnt have card");
                CanvasAnim.SetTrigger("WrongText");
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

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player" && IsLocked)
        {
            InteractText.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player" && IsLocked)
        {
            InteractText.SetActive(false);
        }
    }
}
