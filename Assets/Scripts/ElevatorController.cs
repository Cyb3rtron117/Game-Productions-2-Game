using UnityEngine;

public class ElevatorController : MonoBehaviour
{
  
    public Transform startPoint;
    public Transform endPoint;
    public float speed = 2f;
    public bool startAtTop = false;

    private bool movingUp;
    private bool isMoving = false;
    private Vector3 initialPosition;
    private Quaternion initialRotation;

    void Start()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation;

        transform.position = startAtTop ? endPoint.position : startPoint.position;
        movingUp = !startAtTop;
    }

    void Update()
    {
        if (!isMoving)
        {
            return;
        }

        Vector3 target = movingUp ? endPoint.position : startPoint.position;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.01f)
        {
            isMoving = false;
        }
    }

    public void ToggleElevator()
    {
        movingUp = !movingUp;
        isMoving = true;
    }

    public void MoveUp()
    {
        movingUp = true;
        isMoving = true;
    }

    public void MoveDown()
    {
        movingUp = false;
        isMoving = true;
    }

    public void ResetElevator()
    {
        
        // snap back to initialPosition and stop movement

        transform.position = startAtTop ? endPoint.position : startPoint.position;
        transform.rotation = initialRotation;
        isMoving = false;
        movingUp = !startAtTop;
    }
}
