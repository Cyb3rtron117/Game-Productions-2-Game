using System.Linq;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Reader : MonoBehaviour
{
    
    public string RequiredCard;            
    public ReaderAction action = ReaderAction.UnlockDoor;

   
    public GameObject doorController;
    public GameObject elevatorController;
    //public GameObject bridgeSpawner;
    public GameObject bridge;

    [Header("UI / Feedback")]
    public GameObject InteractText;
    public Animator CanvasAnim;           // for WrongText 
    public TextMeshProUGUI wrongText;
    //public Animator Door_Animator;

    [Header("State")]
    public bool IsLocked = true;

    [SerializeField] private bool _interacting = false;

    void Start()
    {

        if (!IsLocked)
        {
            IsLocked = true;
        }


        if (InteractText != null)
        {
            InteractText.SetActive(false);
        }

        if(doorController == null)
        {
            Debug.LogWarning("Reader UnlockDoor: DoorController not assigned.");
        }
        if (elevatorController == null)
        {
            Debug.LogWarning("Reader UnlockDoor: elevatorController not assigned.");
        }
        /*if (bridgeSpawner == null)
        {
            Debug.LogWarning("Reader UnlockDoor: bridgeSpawner not assigned.");
        }*/
        if (bridge == null)
        {
            Debug.LogWarning("Reader UnlockDoor: bridge not assigned.");
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            _interacting = true;
        }

        else if (Input.GetKeyUp(KeyCode.E))
        {
            _interacting = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Player"))
        {
            if (!IsLocked)
            {
                return;
            }

            if (InteractText != null)
            {
                InteractText.SetActive(true);
            }
        }

    }

    private void OnTriggerExit(Collider other)
    {
        
        if (other.CompareTag("Player"))
        {
            if (!IsLocked)
            {
                return;
            }
            if (InteractText != null)
            {
                InteractText.SetActive(false);
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {

        

        if (other.gameObject.CompareTag("Player") && _interacting)
        {
            if(!IsLocked)
            {
                print("unlocked");
            }
           
            var inv = other.gameObject.GetComponent<Inventory>();
            if (inv == null)
            {
                Debug.LogWarning("Reader: Player has no Inventory component.");
                return;
            }

            
            bool hasCard = (inv.playerInv == RequiredCard) ? true : false;

            
            if (hasCard)
            {
                
                OnCardAccepted();
            }
            else
            {

                if (CanvasAnim != null)
                {
                    wrongText.SetText(RequiredCard + " Card Needed");
                    CanvasAnim.SetTrigger("WrongText");
                }
            }
        }
    }

    public void OnCardAccepted()
    {
        
        if (InteractText != null)
        {
            InteractText.SetActive(false);
        }

       
        switch (action)
        {
            case ReaderAction.UnlockDoor:
                //doorController.UnlockDoor();
                IsLocked = false;
                doorController.GetComponent<DoorController>().UnlockDoor();
                break;


            case ReaderAction.ControlElevator:
                //elevatorController.ToggleElevator();
                elevatorController.GetComponent<ElevatorScript>().UpdateAnim();
                break;

            case ReaderAction.ExtendBridge:
                //bridgeSpawner.SpawnBridge();
                IsLocked = false;
                bridge.GetComponent<Bridge>().ExtendBridge();
                break;
        }
    }

    
    public void LockReader()
    {
        IsLocked = true;
        UpdateInteractVisualsOnLock();
       
        ResetAttachedAction();
    }

    void UpdateInteractVisualsOnLock()
    {
        if (InteractText != null)
        {
            InteractText.SetActive(false);
        }
    }

    void ResetAttachedAction()
    {

        if (doorController != null)
        {
            doorController.GetComponent<DoorController>().LockDoor();
        }
        if (elevatorController != null)
        {
            elevatorController.GetComponent<ElevatorScript>().ResetElev();
        }
        if (bridge != null)
        {
            bridge.GetComponent<Bridge>().RetractBridge();
        }
    }
}
