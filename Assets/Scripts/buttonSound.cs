using UnityEngine;

public class buttonSound : MonoBehaviour
{
    public AudioSource _buttonSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlaySound()
    {
        _buttonSound.Play();
    }
}
