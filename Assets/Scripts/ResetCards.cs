using UnityEngine;

public class ResetCards : MonoBehaviour
{
    public Transform tpPos;
    Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("FallReset"))
        {
            ResetCard();
        }
    }

    public void ResetCard()
    {
        rb.isKinematic = false;
        gameObject.transform.SetParent(null, true);

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.transform.position = tpPos.position;
        rb.transform.rotation = tpPos.rotation;
    }
}
