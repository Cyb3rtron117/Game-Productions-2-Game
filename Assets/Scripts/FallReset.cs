using UnityEngine;

public class FallReset : MonoBehaviour
{
    public Transform checkpoint;   // Assign a checkpoint transform in Inspector
    public float fallTimeout = 1f; // Time player must be ungrounded before reset

    private float fallTimer;
    private FirstPersonController playerController;

    void Start()
    {
        playerController = GetComponent<FirstPersonController>();
    }

    void Update()
    {
        // If player is not grounded, start counting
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
            fallTimer = 0f; // Reset timer when grounded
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
