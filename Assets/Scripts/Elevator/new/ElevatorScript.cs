using UnityEngine;

public class ElevatorScript : MonoBehaviour
{
    public Animator anim;

    public bool shouldMove = false;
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
        anim.SetBool("Move", true);
    }

    public void MoveFalse()
    {
        shouldMove = false;
        anim.SetBool("Move", false);
    }
}
