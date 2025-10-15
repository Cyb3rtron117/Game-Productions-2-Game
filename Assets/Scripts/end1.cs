using UnityEngine;

public class end1 : MonoBehaviour
{
    public GameObject canvas1;


    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            Cursor.lockState = CursorLockMode.Confined;
            canvas1.GetComponent<SceneLoad>().loadMainMenu();

        }
    }
}
