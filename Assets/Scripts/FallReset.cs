using UnityEngine;

public class FallReset : MonoBehaviour
{
    public Transform checkpoint;   
    public float fallTimeout = 1f; 

    private float fallTimer;
    private FirstPersonController playerController;

    void Start()
    {
        playerController = GetComponent<FirstPersonController>();
    }

    void Update()
    {
        
        if (!playerController.isGrounded)
        {
            fallTimer += Time.deltaTime;
            if (fallTimer >= fallTimeout)
            {
                ResetPlayer();
            }
        }
        else
        {
            fallTimer = 0f;
        }
    }

    void ResetPlayer()
    {
        Debug.Log("Player fell — resetting to checkpoint!");
        transform.position = checkpoint.position;
        transform.rotation = checkpoint.rotation;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        fallTimer = 0f;
    }
}
