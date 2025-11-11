using UnityEngine;

public class CardSpin : MonoBehaviour
{
    public Vector3 rotationAxis = Vector3.up;  
    public float rotationSpeed = 45f;          // Degrees per second

    void Update()
    {
      
        transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime, Space.Self);
    }
}
