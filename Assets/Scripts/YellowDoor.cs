using UnityEngine;

public class YellowDoor : MonoBehaviour
{
    public GameObject _yellowDoor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            _yellowDoor.GetComponent<DoorController>().LockDoor();
        }
    }
}
