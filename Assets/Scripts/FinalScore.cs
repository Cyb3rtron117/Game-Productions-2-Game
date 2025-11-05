using TMPro;
using UnityEngine;

public class FinalScore : MonoBehaviour
{
    [SerializeField] private int _loopCount;

    public TextMeshProUGUI finaltext;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _loopCount = TimeLoop.LoopCount;
        if (_loopCount == 1)
        {
            finaltext.SetText("You Won and broke out of the loop within " + _loopCount + " loop!");
        }
        else
        {
            finaltext.SetText("You Won and broke out of the loop within " + _loopCount + " loops!");
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
