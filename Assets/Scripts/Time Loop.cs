using TMPro;
using UnityEngine;

public class TimeLoop : MonoBehaviour
{
    public float LoopTime = 60f;
    public float timer;
    public Transform playerSpawn;
    public GameObject Player;
    public GameObject[] CardReaders = new GameObject[7];

    public TMP_Text timerText; //the text box to be used

    public GameObject InteractText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = LoopTime;
    }

    // Update is called once per frame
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
        InteractText.SetActive(false);

        Player.transform.position = playerSpawn.position;
        Player.transform.rotation = playerSpawn.rotation;

        foreach (GameObject cardReader in CardReaders)
        {
            cardReader.GetComponent<Reader>().LockDoor();
        }

        timer = LoopTime;
    }
}
