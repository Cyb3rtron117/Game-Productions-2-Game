using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines.Interpolators;

public class CardPickUp : MonoBehaviour
{
    public int cardIndex = 0;
    public string cardName;
    public GameObject interactText;

    private bool playerInRange;

    public Transform playerHand;
    public Transform cardLocation;
    bool isMovingToPlayer = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (interactText != null)
            {
                interactText.SetActive(true);
            }
        }

        if(other.CompareTag("Card") && isMovingToPlayer)
        {
            Debug.Log("drop other card");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (interactText != null)
            {
                interactText.SetActive(false);
            }
        }
    }

    void Update()
    {
        if (playerInRange && FirstPersonController.IsInteracting)
        {
            isMovingToPlayer = true;

            this.gameObject.transform.SetParent(cardLocation, true);





            /*Inventory inv = FindFirstObjectByType<Inventory>();
            if (inv != null)
            {
                //inv.AddCard(cardIndex, cardName);
                inv.AddCardToInv(cardName);
            }

            if (interactText != null)
            {
                interactText.SetActive(false);
                gameObject.SetActive(false);
            }*/
        }
        if (isMovingToPlayer)
        {
            transform.position = Vector3.Lerp(transform.position, playerHand.position, Time.time);
            transform.rotation = Quaternion.Lerp(transform.rotation, playerHand.rotation, Time.time);
            
        }
    }
}
