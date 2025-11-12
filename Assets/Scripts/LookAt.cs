using UnityEngine;

public class LookAt : MonoBehaviour
{
    public Transform Player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 targetPositionFlat = new Vector3(Player.position.x, transform.position.y, Player.position.z);

        // Make this object look at the flattened target position
        transform.LookAt(targetPositionFlat);
    }
}
