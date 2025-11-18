using UnityEngine;
using System;

public class TerminalEffects : MonoBehaviour
{
 
    public Renderer screenRenderer;
    public Color screenOnColor = Color.white;
    public Color screenOffColor = Color.black;
    public float screenFadeDuration = 1f;

  
    public Renderer panelRenderer;
    public Color panelEmissionColor = Color.cyan;
    public float pulseSpeed = 2f;
    public float pulseStrength = 1f;

    private float fadeTimer = 0f;
    private bool poweringOn = false;
    private bool poweringOff = false;

    
    public event Action OnScreenPoweredOn;

    void Start()
    {
        if (screenRenderer != null)
        {
            screenRenderer.material = new Material(screenRenderer.material);
        }

        if (panelRenderer != null)
        {
            panelRenderer.material = new Material(panelRenderer.material);
        }

        if (screenRenderer != null)
        {
            screenRenderer.material.color = screenOffColor;
        }
    }

    void Update()
    {
        if (poweringOn)
        {
            fadeTimer += Time.deltaTime;
            float t = Mathf.Clamp01(fadeTimer / screenFadeDuration);
            screenRenderer.material.color = Color.Lerp(screenOffColor, screenOnColor, t);

            if (t >= 1f)
            {
                poweringOn = false;
                //OnScreenPoweredOn?.Invoke(); // 🔹 notify TerminalInteraction
            }
        }

        if (poweringOff)
        {
            fadeTimer += Time.deltaTime;
            float t = Mathf.Clamp01(fadeTimer / screenFadeDuration);
            screenRenderer.material.color = Color.Lerp(screenOnColor, screenOffColor, t);

            if (t >= 1f)
            {
                poweringOff = false;
            }
        }

        if (!poweringOff && !poweringOn && panelRenderer != null)
        {
            float emission = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;
            Color finalEmission = panelEmissionColor * Mathf.LinearToGammaSpace(emission * pulseStrength);
            panelRenderer.material.SetColor("_EmissionColor", finalEmission);
        }
    }

    public void TriggerScreenPowerOn()
    {
        poweringOff = false;
        poweringOn = true;
        fadeTimer = 0f;
    }

    public void TriggerScreenPowerOff()
    {
        poweringOn = false;
        poweringOff = true;
        fadeTimer = 0f;
    }
}
