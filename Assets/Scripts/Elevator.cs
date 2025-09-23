using UnityEngine;

public class Elevator : MonoBehaviour
{
    [Header("Elevator Settings")]

    public Transform startPoint;      
    public Transform endPoint;        
    public float speed = 2f;          
    public bool startAtTop = false;   

    private bool movingUp = true;
    private bool isMoving = true;

    void Start()
    {
        // Snap elevator to starting position
        transform.position = startAtTop ? endPoint.position : startPoint.position;
    }

    void Update()
    {
        if (isMoving)
        {
            // Choose target based on direction
            Vector3 target = movingUp ? endPoint.position : startPoint.position;

            // Move towards target
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

            // Stop when we reach target
            if (Vector3.Distance(transform.position, target) < 0.01f)
                isMoving = false;
        }
    }

    public void ToggleElevator()
    {
        movingUp = !movingUp;
        isMoving = true;
    }

    public void MoveUp()  // Optional direct call
    {
        movingUp = true;
        isMoving = true;
    }

    public void MoveDown()  // Optional direct call
    {
        movingUp = false;
        isMoving = true;
    }
}
