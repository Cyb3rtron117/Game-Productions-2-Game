using UnityEngine;

public class CardPickUp : MonoBehaviour
{
    public int cardIndex = 0;
    public string cardName;
    public GameObject interactText;

    private bool playerInRange;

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
            
            Inventory inv = FindFirstObjectByType<Inventory>();
            if (inv != null)
            {
                inv.AddCard(cardIndex, cardName);
            }

            if (interactText != null)
            {
                interactText.SetActive(false);
                gameObject.SetActive(false);
            }
        }
    }
}
