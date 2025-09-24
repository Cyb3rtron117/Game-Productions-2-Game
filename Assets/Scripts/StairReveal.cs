using System.Collections;
using UnityEngine;

public class StairReveal : MonoBehaviour
{
    [Header("Stair Reveal Settings")]
    public Transform floorTransform;       // the rotating floor object
    public float rotateDuration = 0.8f;
    public bool startRevealed = false;     // if true, the floor is already flipped

    private bool isRevealed;

    void Start()
    {
        isRevealed = startRevealed;

        if (isRevealed)
        {
            floorTransform.localRotation = Quaternion.Euler(180f, 0f, 0f);
        }
        else
        {
            floorTransform.localRotation = Quaternion.identity;
        }
    }

    public void Reveal()
    {
        if (isRevealed)
        {
            return;
        }
        StopAllCoroutines();
        StartCoroutine(RotateTo(180f, rotateDuration));
        isRevealed = true;
    }

    public void ResetReveal()
    {
        if (!isRevealed)
        {
            return;
        }
        StopAllCoroutines();
        StartCoroutine(RotateTo(0f, rotateDuration));
        isRevealed = false;
    }

    IEnumerator RotateTo(float targetXDegrees, float duration)
    {
        Quaternion startRot = floorTransform.localRotation;
        Quaternion endRot = Quaternion.Euler(targetXDegrees, 0f, 0f);
        float elapsed = 0f;
        while (elapsed < duration)
        {
            floorTransform.localRotation = Quaternion.Slerp(startRot, endRot, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        floorTransform.localRotation = endRot;
    }
}
