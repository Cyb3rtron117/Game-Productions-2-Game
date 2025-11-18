using UnityEngine;

public class DeactivateTerminal : MonoBehaviour
{
    public TerminalInteraction activeTerminal;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Deactivate()
    {
        activeTerminal.DeactivateTerminal();
    }
}
