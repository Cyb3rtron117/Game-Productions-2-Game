using UnityEngine;
using UnityEngine.InputSystem;

public class Pause : MonoBehaviour
{
    public PlayerInputSystem playerInputSys; //reference to the input system

    public static bool IsPaused = false;

    public GameObject pauseMenuUI;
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

    // Update is called once per frame
    void Update()
    {

        if (playerInputSys.Player.Pause.WasPressedThisFrame())
        {
            if (IsPaused == false)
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

    }

    public void PauseGame()
    {
        pauseMenuUI.SetActive(true);
        //Time.timeScale = 0f;
        IsPaused = true;
        Player.GetComponent<FirstPersonController>().enabled = false;
    }

    public void ResumeGame()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        IsPaused = false;
        Player.GetComponent<FirstPersonController>().enabled = true;
    }

    public void HideMenu()
    {
        Time.timeScale = 1f;
        pauseMenuUI.SetActive(false);
    }
}
