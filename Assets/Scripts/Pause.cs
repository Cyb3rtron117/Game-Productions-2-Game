using UnityEngine;
using UnityEngine.InputSystem;

public class Pause : MonoBehaviour
{
    public PlayerInputSystem playerInputSys; //reference to the input system

    public bool IsPaused = false;

    public GameObject pauseMenuUI;
    public GameObject normalUI;
    public GameObject Player;

    void Awake()
    {
        playerInputSys = new PlayerInputSystem(); //initialises the InputSystem
    }

    void OnEnable()
    {
        playerInputSys.Enable();
    }

    void OnDisable()
    {
        playerInputSys.Disable();
    }

    void Start()
    {
        LockCursor(true);
    }

    public void OnPause()
    {
        IsPaused = !IsPaused;

        if (IsPaused == true)
        {
            print("paused");
            PauseGame();
        }
        else
        {
            print("resume");
            ResumeGame();
        }
    }

    public void PauseGame()
    {
        normalUI.SetActive(false);
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        Player.GetComponent<PlayerInput>().enabled = false;
        Player.GetComponent<FirstPersonController>().enabled = false;
        LockCursor(false);

    }

    public void ResumeGame()
    {
        pauseMenuUI.SetActive(false);
        normalUI.SetActive(true);
        Time.timeScale = 1f;
        Player.GetComponent<PlayerInput>().enabled = true;
        Player.GetComponent<FirstPersonController>().enabled = true;
        LockCursor(true);
        IsPaused = false;

    }

    public void UnFreeze()
    {
        Time.timeScale = 1f;
    }

    public void LockCursor(bool isLocked)
    {
        if (isLocked)
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Confined;
        }
    }
}
