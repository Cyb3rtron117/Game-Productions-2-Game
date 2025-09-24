using UnityEngine;

public class FallReset : MonoBehaviour
{
    public Transform checkpoint;
    public GameObject Player;
    public Rigidbody playerRb;

    void Start()
    {

        playerRb = Player.GetComponent<Rigidbody>();
    }

    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {            
            Player.transform.position = checkpoint.position;
            Player.transform.rotation = checkpoint.rotation;

            playerRb.linearVelocity = Vector3.zero;
            playerRb.angularVelocity = Vector3.zero;
        }
    }
}
