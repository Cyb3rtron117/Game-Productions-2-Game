using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class TimeLoop : MonoBehaviour
{
    public float LoopTime = 60f;
    public float timer;
    public Transform playerSpawn;
    public GameObject Player;
    public GameObject[] CardReaders = new GameObject[7];

    public TMP_Text timerText; //the text box to be used

    public GameObject InteractText;

    public GameObject LoreText;

    
    void Start()
    {
        //this.enabled = false;

        timer = LoopTime;
    }

    
    void FixedUpdate()
    {
        timerText.SetText("Next Loop In: " + timer.ToString("00") + "s");

        if(timer <= 0f)
        {
            ResetLoop();
        }
        else
        {
            timer -= Time.fixedDeltaTime;
        }

    }

    public void ResetLoop()
    {
        Cursor.lockState = CursorLockMode.Locked;

        InteractText.SetActive(false);
        LoreText.SetActive(false);

        Player.transform.position = playerSpawn.position;
        Player.transform.rotation = playerSpawn.rotation;

        Player.GetComponent<PlayerInput>().enabled = true;
        Player.GetComponent<FirstPersonController>().enabled = true;

        // reset all Readers in scene

        var readers = Object.FindObjectsByType<Reader>(FindObjectsSortMode.None);
        foreach (var r in readers)
        {
            r.LockReader(); 
        }

        timer = LoopTime;
    }

}
