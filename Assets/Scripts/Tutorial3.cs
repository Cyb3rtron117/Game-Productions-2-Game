using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class Tutorial3 : MonoBehaviour
{
    [Header("Loop")]
    public float LoopTime = 5f;
    public float timer;

    public bool startLoop = false;
    public AudioSource loopSound;
    [Header("Player")]
    public Transform playerSpawn;
    public GameObject Player;
    //public GameObject[] CardReaders = new GameObject[8];

    [Header("Text")]

    public TMP_Text timerText; //the text box to be used
    public GameObject InteractText;
    public Animator anim;

    [Header("Cards")]

    public GameObject card1;
    public GameObject card2;

    void Start()
    {
        timer = LoopTime;
    }


    void FixedUpdate()
    {
        timerText.SetText("Next Loop In: " + timer.ToString("00") + "s");
        if (startLoop)
        {
            

            if (timer <= 0f)
            {
                ResetLoop();
            }
            else
            {
                timer -= Time.fixedDeltaTime;
            }
            if (timer <= 2.5f && !loopSound.isPlaying)
            {
                loopSound.Play();
            }
        }

    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            startLoop = true;
            anim.SetTrigger("show");
        }
    }

    public void ResetLoop()
    {
        loopSound.Stop();
        Cursor.lockState = CursorLockMode.Locked;

        InteractText.SetActive(false);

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

        if (card1.transform.parent == null)
        {
            //card1.GetComponent<CardPickUp>().DropCard();
            card1.GetComponent<ResetCards>().ResetCard();
        }

        if (card2.transform.parent == null)
        {
            //card2.GetComponent<CardPickUp>().DropCard();
            card2.GetComponent<ResetCards>().ResetCard();
        }

        startLoop = false;
    }

}
