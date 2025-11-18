using UnityEngine;

public class Bridge : MonoBehaviour
{
    public Animator anim;
    public bool bridgeExtended = false;
    public AudioSource bridgeSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(anim == null)
        {
            anim = GetComponent<Animator>();
        }
        RetractBridge();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ExtendBridge()
    {
        bridgeExtended = true;
        anim.SetBool("extended", bridgeExtended);
    }
    public void RetractBridge()
    {
        bridgeExtended = false;
        anim.SetBool("extended", bridgeExtended);
    }

    public void PlaySound()
    {
        bridgeSound.Play();
    }
}
