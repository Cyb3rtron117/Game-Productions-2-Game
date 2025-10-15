using UnityEngine;

public class ElevatorScript : MonoBehaviour
{
    public Animator anim;

    public bool isUp = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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
        anim.SetTrigger("Up");
        isUp = true;
    }

    public void ElevStateDown() //method to access form animator to set elevator's state to down
    {
        isUp = false;
    }

    public void ElevStateUp() //method to access form animator to set elevator's state to up
    {
        isUp = true;
    }
}
