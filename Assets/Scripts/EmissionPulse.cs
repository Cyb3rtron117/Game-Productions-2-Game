using UnityEngine;

public class EmissionPulse : MonoBehaviour
{
    public Renderer rend;
    public Color baseColor = Color.white;
    public float baseIntensity = 2f;
    public float pulseAmount = 1.5f;
    public float speed = 1f;

    void Start()
    {
        if (rend == null)
        {
            rend = GetComponent<Renderer>();
        }
    }

    void Update()
    {
        float t = (Mathf.Sin(Time.time * speed) * 0.5f + 0.5f); // 0..1
        float intensity = baseIntensity + t * pulseAmount;
        Color emissive = baseColor * intensity;
        rend.material.SetColor("_EmissionColor", emissive);
    }
}
