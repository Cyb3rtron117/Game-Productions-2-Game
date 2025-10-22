using System.Collections.Generic;
using UnityEngine;

public class ElevatorScript : MonoBehaviour
{
    public Animator anim;

    public bool isUp = true;

    public List<GameObject> ObjectsInside = new List<GameObject>();

    public GameObject hand;

    [Header("Sound")]
    public AudioSource DoorSound;
    public AudioSource ElevatorSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ObjectsInside.Clear();

        if(anim == null)
        {
            anim = GetComponent<Animator>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateAnim()
    {
        if(isUp)
        {
            anim.SetTrigger("Down");
            
        }
        else
        {
            anim.SetTrigger("Up");
        }

    }

    public void ResetElev()
    {
        if(!isUp)
        {
            anim.SetTrigger("Up");
        }
        ObjectsInside.Clear();
    }

    public void ElevStateDown() //method to access form animator to set elevator's state to down
    {
        isUp = false;
        anim.ResetTrigger("Up");
        anim.ResetTrigger("Down");
    }

    public void ElevStateUp() //method to access form animator to set elevator's state to up
    {
        isUp = true;
        anim.ResetTrigger("Down");
        anim.ResetTrigger("Up");
    }

    public void PlayDoorSound()
    {
        DoorSound.Play();
    }

    public void ElevSoundStart()
    {
        ElevatorSound.Play();
    }
    public void ElevSoundStop()
    {
        ElevatorSound.Stop();
    }
}
