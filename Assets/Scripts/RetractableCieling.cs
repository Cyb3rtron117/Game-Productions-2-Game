using UnityEngine;

public class RetractableCeiling : MonoBehaviour
{
    
    public Transform startPoint;       // Left point (fully retracted)
    public Transform endPoint;         // Right point (fully extended)
    public float speed = 4f;           
    public bool startOnLeft = false;    

    private bool movingLeft;

    void Start()
    {
        
        transform.position = startOnLeft ? endPoint.position : startPoint.position;
        movingLeft = !startOnLeft;
    }

    void Update()
    {
      
        Vector3 target = movingLeft ? endPoint.position : startPoint.position;

       
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        
        if (Vector3.Distance(transform.position, target) < 0.01f)
        {
            movingLeft = !movingLeft;
        }
    }
}
