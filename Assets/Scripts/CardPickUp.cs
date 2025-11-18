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
    [SerializeField] bool isMovingToPlayer = false;


    public Rigidbody rb;

    public float lerpDuration = 1f;

    public float timeElapsed = 0f;

    public bool isHeld = false;

    public GameObject Player;

    private bool otherCard = false;

    [Header("Sounds")]
    public AudioSource PickupSound;
    public AudioSource DropSound;
    public AudioSource ThrowSound;

    [Header("For card launch")]
    public float cardUppies = 0.5f;
    public Camera playerCam;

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


        if (other.CompareTag("Reader"))
        {
            if ((other.gameObject.GetComponent<Reader>().RequiredCard == cardName) && (isHeld == false))
            {
                other.gameObject.GetComponent<Reader>().OnCardAccepted();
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
        if(playerCam == null)
        {
            Debug.LogWarning("Player cam not assigned");
        }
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
                timeElapsed += Time.deltaTime;
            }
            else
            {
                isMovingToPlayer = false; // Stop lerping
                rb.isKinematic = true;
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

        if (Input.GetMouseButtonDown(1)) //if (Input.GetKeyDown(KeyCode.Q))
        {
            if (transform.parent != null)
            {
                Player.GetComponent<Inventory>().playerInv = null;
                Player.GetComponent<Inventory>().CardHeld = null;

                timeElapsed = 0f;
                DropCard();
            }
        }
        if (Input.GetMouseButtonDown(0)) //if (Input.GetKeyDown(KeyCode.R))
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

        //Vector3 launchDir = new Vector3 (0f, playerCam.transform.forward.y + cardUppies , 1);
        Vector3 launchDir = new Vector3 (playerCam.transform.forward.x, playerCam.transform.forward.y + cardUppies , playerCam.transform.forward.z);
        //rb.AddRelativeForce(launchDir * 25f, ForceMode.Impulse);
        rb.AddForce(launchDir * 25f, ForceMode.Impulse);

        ThrowSound.Play();//throwsound
    }
}
