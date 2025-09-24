using UnityEngine;

public class RetractableCeiling : MonoBehaviour
{
    
    public Transform startPoint;       // Left point (fully retracted)
    public Transform endPoint;         // Right point (fully extended)
    public float speed = 4f;           // Movement speed
    public bool startOnLeft = false;    

    private bool movingLeft;

    void Start()
    {
        // Snap ceiling to starting position
        transform.position = startOnLeft ? endPoint.position : startPoint.position;
        movingLeft = !startOnLeft;
    }

    void Update()
    {
        // Determine target based on current direction
        Vector3 target = movingLeft ? endPoint.position : startPoint.position;

        // Move towards target
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        // If reached target, reverse direction (keeps moving forever)
        if (Vector3.Distance(transform.position, target) < 0.01f)
        {
            movingLeft = !movingLeft;
        }
    }
}
