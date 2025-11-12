using UnityEngine;

public class TriggerArrow : MonoBehaviour
{
    public GameObject arrowCanvas;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        arrowCanvas.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            arrowCanvas.SetActive(true);
        }
    }
}
