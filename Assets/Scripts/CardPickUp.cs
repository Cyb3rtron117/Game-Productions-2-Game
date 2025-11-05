using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines.Interpolators;
using System.Collections;

public class CardPickUp : MonoBehaviour
{
    public int cardIndex = 0;
    public string cardName;
    public GameObject interactText;

    private bool playerInRange;

    public Transform playerHand;
    public Transform cardLocation;
    bool isMovingToPlayer = false;


    public Rigidbody rb;

    public float lerpDuration = 1f;

    public float timeElapsed = 0f;

    public bool isHeld = false;

    public GameObject Player;

    private bool otherCard = false;

    [Header("Sounds")]
    public AudioSource PickupSound;
    public AudioSource DropSound;

    public float cardUppies = 0.5f;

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

        if (other.CompareTag("Card"))
        {
            otherCard = true;
            if (isMovingToPlayer && isHeld)
            {
                other.gameObject.GetComponent<CardPickUp>().DropCard();

                //Debug.Log("drop other card");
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
        if (other.CompareTag("Card"))
        {
            otherCard = false;
            if (!isHeld)
            {
                timeElapsed = 0f;
            }
        }
    }



    void Start()
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody>();
        }
    }
    void Update()
    {
        if (isMovingToPlayer && isHeld)
        {
            if (timeElapsed < lerpDuration)
            {
                transform.position = Vector3.Lerp(transform.position, playerHand.position, timeElapsed / lerpDuration);
                transform.rotation = Quaternion.Lerp(transform.rotation, playerHand.rotation, timeElapsed / lerpDuration);
                timeElapsed += Time.fixedDeltaTime;
            }
            else
            {
                isMovingToPlayer = false; // Stop lerping
                //gameObject.transform.SetParent(cardLocation, true);
                //Player.GetComponent<Inventory>().AddCardToInv(cardName, gameObject);
            }
        }

        if (playerInRange && FirstPersonController.IsInteracting && !isHeld)
        {
            isHeld = true;
            isMovingToPlayer = true;
            rb.isKinematic = true;
            
            gameObject.transform.SetParent(cardLocation, true);

            Player.GetComponent<Inventory>().AddCardToInv(cardName, gameObject);

            PickupSound.Play();
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (transform.parent != null)
            {
                Player.GetComponent<Inventory>().playerInv = null;
                Player.GetComponent<Inventory>().CardHeld = null;

                timeElapsed = 0f;
                DropCard();
            }
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (transform.parent != null)
            {
                Player.GetComponent<Inventory>().playerInv = null;
                Player.GetComponent<Inventory>().CardHeld = null;

                timeElapsed = 0f;
                ThrowCard();
            }
        }

    }

    public void DropCard()
    {
        rb.isKinematic = false;
        gameObject.transform.SetParent(null, true);
        isHeld = false;

        rb.AddRelativeForce(Vector3.forward * 1f, ForceMode.Impulse);

        DropSound.Play();
    }
    public void ThrowCard()
    {
        rb.isKinematic = false;
        gameObject.transform.SetParent(null, true);
        isHeld = false;

        Vector3 launchDir = new Vector3 (0f, cardUppies , 1f);

        rb.AddRelativeForce(launchDir * 25f, ForceMode.Impulse);

    
        DropSound.Play();//throwsound
    }
}
