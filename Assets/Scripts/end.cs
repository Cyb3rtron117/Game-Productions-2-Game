using UnityEngine;

public class end : MonoBehaviour
{
    public GameObject canvas1;
    public int nextLevel = 2;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            Cursor.lockState = CursorLockMode.Confined;
            if (nextLevel == 2)
            {
                canvas1.GetComponent<SceneLoad>().LoadTutorial2();
            }
            if (nextLevel == 3)
            {
                canvas1.GetComponent<SceneLoad>().LoadTutorial3();
            }
            if (nextLevel == 4)
            {
                canvas1.GetComponent<SceneLoad>().loadLevel();
            }
            if (nextLevel == 5)
            {
                canvas1.GetComponent<SceneLoad>().loadEnd();
            }


        }
    }
}
