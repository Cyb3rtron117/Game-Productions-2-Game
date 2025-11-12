using UnityEngine;

public class Cursorlocker : MonoBehaviour
{
    public bool LockCursor = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (LockCursor)
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Confined;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
