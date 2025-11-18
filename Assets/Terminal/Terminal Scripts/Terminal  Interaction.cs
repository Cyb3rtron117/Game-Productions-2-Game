using UnityEngine;

public class TerminalInteraction : MonoBehaviour
{
    public TerminalEffects terminalEffects;  
    public GameObject pressEInteractPrompt;
    private TerminalTyping typingScript;
    public Animator anim;
    public DeactivateTerminal _deactivateScript;

   
    private bool playerInRange = false;
    private bool terminalActive = false;
    private Vector3 originalCamPos;

    void Start()
    {
       
        if (pressEInteractPrompt != null) pressEInteractPrompt.SetActive(false);



        if (terminalEffects != null)
        {
            terminalEffects.OnScreenPoweredOn += ShowOverlay;
        }
        typingScript = GetComponent<TerminalTyping>();
    }

    void Update()
    {
        if (!playerInRange) return;

        if (!terminalActive)
        {
            
            if (pressEInteractPrompt != null) pressEInteractPrompt.SetActive(true);


            if (FirstPersonController.IsInteracting && !terminalActive)
            {
                ActivateTerminal();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (pressEInteractPrompt != null) pressEInteractPrompt.SetActive(false);
        }
    }

    private void ActivateTerminal()
    {

        if (!terminalActive)
        {
            print("activated terminal");
            terminalActive = true;
            _deactivateScript.activeTerminal = this;


            if (pressEInteractPrompt != null)
            { 
                pressEInteractPrompt.SetActive(false);
            }

            if (terminalEffects != null)
            {
                terminalEffects.TriggerScreenPowerOn();
            }
            ShowOverlay();
        }
       
    }

    public void DeactivateTerminal()
    {
        terminalActive = false;

        if (terminalEffects != null)
        {
            terminalEffects.TriggerScreenPowerOff();
        }


        if (typingScript != null)
        {
            typingScript.StopTyping();
        }
    }

    private void ShowOverlay()
    {
        print("triggered");
        anim.SetTrigger("show");
        if (typingScript != null)
        {
            typingScript.StartTyping();
        }
    }
}
