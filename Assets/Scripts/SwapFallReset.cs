using UnityEngine;

public class SwapFallReset : MonoBehaviour
{
    public GameObject _fallreset;
    public Transform _transform;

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
            if(_fallreset.GetComponent<FallReset>().checkpoint != _transform)
            {
                _fallreset.GetComponent<FallReset>().checkpoint = _transform;
            }
            
        }
    }
}
