using UnityEngine;
using System.Collections.Generic;

public class FallReset : MonoBehaviour
{
    public Transform checkpoint;
    public GameObject Player;
    public Rigidbody playerRb;


    void Start()
    {
        playerRb = Player.GetComponent<Rigidbody>();
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Player.transform.position = checkpoint.position;
            Player.transform.rotation = checkpoint.rotation;

            playerRb.linearVelocity = Vector3.zero;
            playerRb.angularVelocity = Vector3.zero;
        }
    }
}
