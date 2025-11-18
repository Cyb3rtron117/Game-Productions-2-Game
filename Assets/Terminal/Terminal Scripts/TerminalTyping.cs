
using System.Collections;
using TMPro;
using UnityEngine;

public class TerminalTyping : MonoBehaviour
{
    public TMP_Text textComponent;

    [TextArea] public string fullText;

    public float lettersPerSecond = 20f;

    private Coroutine typingCoroutine;

    public void StartTyping()
    {
        if (textComponent == null) return;

        textComponent.text = "";

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        typingCoroutine = StartCoroutine(TypeText());
    }

    public void StopTyping()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
    }

    private IEnumerator TypeText()
    {
        for (int i = 0; i < fullText.Length; i++)
        {
            textComponent.text += fullText[i];
            yield return new WaitForSeconds(1f / lettersPerSecond);
        }
        StopCoroutine(typingCoroutine);
    }
}