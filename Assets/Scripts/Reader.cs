using System.Linq;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Reader : MonoBehaviour
{
    [Header("Card / Action")]


    [Tooltip("Name of the card required (matches Inventory.playerInv entry).")]


    public string RequiredCard;            
    public ReaderAction action = ReaderAction.UnlockDoor;

   


    public DoorController doorController;
    public StairReveal stairReveal;
    public ElevatorController elevatorController;
    public BridgeSpawner bridgeSpawner;

    [Header("UI / Feedback")]
    public GameObject InteractText;
    public Animator CanvasAnim;           // for WrongText 
    public Animator Door_Animator;

    [Header("State")]
    public bool IsLocked = true;

    void Start()
    {
        
        if (IsLocked == false)
            IsLocked = true;

        
        if (InteractText != null) InteractText.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsLocked) return;
        if (other.CompareTag("Player"))
        {
            if (InteractText != null) InteractText.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!IsLocked) return;
        if (other.CompareTag("Player"))
        {
            if (InteractText != null) InteractText.SetActive(false);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (!IsLocked) return;
        if (other.CompareTag("Player") && FirstPersonController.IsInteracting)
        {
            var inv = other.GetComponent<Inventory>();
            if (inv == null)
            {
                Debug.LogWarning("Reader: Player has no Inventory component.");
                return;
            }

            
            bool hasCard = inv.playerInv.Contains(RequiredCard);

            
            if (hasCard)
            {
                
                OnCardAccepted();
            }
            else
            {
               
                if (CanvasAnim != null) CanvasAnim.SetTrigger("WrongText");
            }
        }
    }

    void OnCardAccepted()
    {
        IsLocked = false;
        if (InteractText != null) InteractText.SetActive(false);

       
        switch (action)
        {
            case ReaderAction.UnlockDoor:
                if (doorController != null) doorController.UnlockDoor();
                else Debug.LogWarning("Reader UnlockDoor: DoorController not assigned.");
                break;

            case ReaderAction.RevealStairs:
                if (stairReveal != null) stairReveal.Reveal();
                else Debug.LogWarning("Reader RevealStairs: StairReveal not assigned.");
                break;

            case ReaderAction.ControlElevator:
                if (elevatorController != null) elevatorController.ToggleElevator();
                else Debug.LogWarning("Reader ControlElevator: ElevatorController not assigned.");
                break;

            case ReaderAction.SpawnBridge:
                if (bridgeSpawner != null) bridgeSpawner.SpawnBridge();
                else Debug.LogWarning("Reader SpawnBridge: BridgeSpawner not assigned.");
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
        if (InteractText != null) InteractText.SetActive(false);
    }

    void ResetAttachedAction()
    {
        
        if (doorController != null) doorController.LockDoor();
        if (stairReveal != null) stairReveal.ResetReveal();
        if (elevatorController != null) elevatorController.ResetElevator();
        if (bridgeSpawner != null) bridgeSpawner.ResetSpawner();
    }
}
