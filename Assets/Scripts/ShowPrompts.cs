using TMPro;
using UnityEngine;

public class ShowPrompts : MonoBehaviour
{
    public Animator promptAnim;
    public TextMeshProUGUI displayText;
    public string TextToDisplay;
    bool triggered = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        triggered = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player" && !triggered)
        {
            triggered = true;
            displayText.text = TextToDisplay;
            promptAnim.SetTrigger("show");
        }
    }
}
