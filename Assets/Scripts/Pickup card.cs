using UnityEngine;

public class Pickupcard : MonoBehaviour
{
    public int CardNumber = 0;
    public string CardName;

    public GameObject InteractText;

    void Start()
    {
        if(CardName == null)
        {
            print("No Card Name Assigned");
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if((other.tag == "Player") && FirstPersonController.IsInteracting)
        {
            other.gameObject.GetComponent<Inventory>().AddCard(CardNumber, CardName);
            print("Picked up");
            InteractText.SetActive(false);
            gameObject.SetActive(false);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            InteractText.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            InteractText.SetActive(false);
        }
    }
}
