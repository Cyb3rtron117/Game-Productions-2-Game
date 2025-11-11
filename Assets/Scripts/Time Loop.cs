using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class TimeLoop : MonoBehaviour
{
    [Header("Loop")]
    public float LoopTime = 60f;
    public float timer;
    public static int LoopCount = 1;
    [SerializeField] private int _loopCount = 1;
    [Header("Player")]
    public Transform playerSpawn;
    public GameObject Player;
    //public GameObject[] CardReaders = new GameObject[8];

    [Header("Text")]

    public TMP_Text timerText; //the text box to be used
    public GameObject InteractText;
    public GameObject LoreText;

    [Header("Cards")]

    public GameObject card1;
    public GameObject card2;
    public GameObject card3;
    public GameObject card4;
    public GameObject card5;

    void Start()
    {
<<<<<<< HEAD
       // this.enabled = false;
=======
<<<<<<< Updated upstream
<<<<<<< Updated upstream
<<<<<<< Updated upstream
<<<<<<< Updated upstream
<<<<<<< Updated upstream
<<<<<<< Updated upstream
        LoopCount = 1;
        this.enabled = false;
=======
        this.enabled = false;
>>>>>>> Stashed changes
=======
        this.enabled = false;
>>>>>>> Stashed changes
=======
        this.enabled = false;
>>>>>>> Stashed changes
=======
        this.enabled = false;
>>>>>>> Stashed changes
=======
        this.enabled = false;
>>>>>>> Stashed changes
=======
        this.enabled = false;
>>>>>>> Stashed changes
>>>>>>> parent of cde5021 (Terminal Redo)
        _loopCount = LoopCount;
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

        if(card1.transform.parent == null)
        {
            //card1.GetComponent<CardPickUp>().DropCard();
            card1.GetComponent<ResetCards>().ResetCard();
        }

        if (card2.transform.parent == null)
        {
            //card2.GetComponent<CardPickUp>().DropCard();
            card2.GetComponent<ResetCards>().ResetCard();
        }

        if (card3.transform.parent == null)
        {
            //card3.GetComponent<CardPickUp>().DropCard();
            card3.GetComponent<ResetCards>().ResetCard();
        }

        if (card4.transform.parent == null)
        {
            //card4.GetComponent<CardPickUp>().DropCard();
            card4.GetComponent<ResetCards>().ResetCard();
        }

        if (card5.transform.parent == null)
        {
            //card4.GetComponent<CardPickUp>().DropCard();
            card4.GetComponent<ResetCards>().ResetCard();
        }

        LoopCount++;
        _loopCount = LoopCount;
    }

}
