using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class Lore : MonoBehaviour
{
    public TMP_Text loreTextObj;
    public GameObject LoreUI;

    public bool canTurnOff = true;

    [TextArea] // This will create a multi-line text area
    public string LoreForCard;

    public GameObject interactText;

    private bool playerInRange;

    public float time;

    public GameObject Player;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            time = 1.5f;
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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(loreTextObj == null)
        {
            Debug.LogWarning("Text object for lore item not assigned!");
        }
        else
        {
            LoreUI.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (playerInRange && FirstPersonController.IsInteracting)
        {
            ShowLore();
            interactText.SetActive(false );
        }

        /*if(LoreUI.activeSelf)
        {
            if(time >= 0f)
            {
                time -= Time.deltaTime;
            }
            else
            {
                HideLore();
            }
        }*/
    }

    public void ShowLore()
    {
        loreTextObj.SetText(LoreForCard);
        LoreUI.SetActive(true);
        Cursor.lockState = CursorLockMode.Confined;

        //Player.GetComponent<FirstPersonController>().enabled = false;
    }
    public void HideLore()
    {
        print("hide");
        

        //Player.GetComponent<FirstPersonController>().enabled = true;
        Cursor.lockState = CursorLockMode.Locked;

        LoreUI.SetActive(false);
    }
}
