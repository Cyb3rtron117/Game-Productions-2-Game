using UnityEngine;

public class TerminalInteraction : MonoBehaviour
{
    public TerminalEffects terminalEffects;  
    public GameObject pressEInteractPrompt;  
    public GameObject pressEClosePrompt;     
    public Canvas terminalOverlay;
    private TerminalTyping typingScript;

   
    public Transform playerCamera;   
    public Vector3 zoomPosition;     
    public float zoomSpeed = 5f;

    private bool playerInRange = false;
    private bool terminalActive = false;
    private Vector3 originalCamPos;

    void Start()
    {
       
        if (pressEInteractPrompt != null) pressEInteractPrompt.SetActive(false);
        if (pressEClosePrompt != null) pressEClosePrompt.SetActive(false);

       
        if (terminalOverlay != null)
            terminalOverlay.gameObject.SetActive(false);

        
        if (terminalEffects != null)
            terminalEffects.OnScreenPoweredOn += ShowOverlay;

        
        if (playerCamera != null)
            originalCamPos = playerCamera.localPosition;

        if (terminalOverlay != null)
            typingScript = terminalOverlay.GetComponentInChildren<TerminalTyping>();
    }

    void Update()
    {      




        if (!playerInRange) return;

        if (!terminalActive)
        {
           
            if (pressEInteractPrompt != null) pressEInteractPrompt.SetActive(true);

            
            if (FirstPersonController.IsInteracting)
                ActivateTerminal();
        }
        else
        {
            
            if (pressEClosePrompt != null) pressEClosePrompt.SetActive(true);

           
            if (FirstPersonController.IsInteracting)
                DeactivateTerminal();
        }

        
        if (terminalActive && playerCamera != null)
        {
            playerCamera.localPosition = Vector3.Lerp(playerCamera.localPosition, zoomPosition, Time.deltaTime * zoomSpeed);
        }
        else if (!terminalActive && playerCamera != null)
        {
            playerCamera.localPosition = Vector3.Lerp(playerCamera.localPosition, originalCamPos, Time.deltaTime * zoomSpeed);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInRange = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (pressEInteractPrompt != null) pressEInteractPrompt.SetActive(false);
            if (pressEClosePrompt != null) pressEClosePrompt.SetActive(false);
        }
    }

    private void ActivateTerminal()
    {
        terminalActive = true;

        if (pressEInteractPrompt != null)
            pressEInteractPrompt.SetActive(false);

        if (terminalEffects != null)
            terminalEffects.TriggerScreenPowerOn(); 

        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;

       
    }

    private void DeactivateTerminal()
    {
        terminalActive = false;

        if (pressEClosePrompt != null)
            pressEClosePrompt.SetActive(false);

        if (terminalEffects != null)
            terminalEffects.TriggerScreenPowerOff();

        if (terminalOverlay != null)
            terminalOverlay.gameObject.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (typingScript != null)
            typingScript.StopTyping();
    }

    private void ShowOverlay()
    {
        if (terminalOverlay != null)
            terminalOverlay.gameObject.SetActive(true);

        if (typingScript != null)
            typingScript.StartTyping();

        Debug.Log("Power On Event Fired!");
    }
}
