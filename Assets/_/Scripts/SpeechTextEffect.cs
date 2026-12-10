
using System.Collections;
using TMPro;
using UnityEngine;

public class SpeechTextEffect : MonoBehaviour
{
    public TMP_Text dialogueText;

    [Header("Settings")]
    public float displayTime = 1.2f;
    public float fadeTime = 0.3f;
    public float pauseBetweenLines = 0.2f;

    [TextArea(2, 5)]
    public string[] dialogueLines;

    private Coroutine speechCoroutine;

    public void StartSpeech()
    {
        if (speechCoroutine != null)
            StopCoroutine(speechCoroutine);

        speechCoroutine = StartCoroutine(PlaySpeech());

        GetComponent<SpeechTextEffect>().StartSpeech();
    }

    IEnumerator PlaySpeech()
    {
        dialogueText.text = "";

        foreach (string line in dialogueLines)
        {
            dialogueText.text = line;

            // Fade in
            yield return StartCoroutine(FadeText(0, 1));

            yield return new WaitForSeconds(displayTime);

            // Fade out
            yield return StartCoroutine(FadeText(1, 0));

            yield return new WaitForSeconds(pauseBetweenLines);
        }

        dialogueText.text = "";
        speechCoroutine = null;
    }

    IEnumerator FadeText(float start, float end)
    {
        float elapsed = 0;

        Color color = dialogueText.color;

        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;

            color.a = Mathf.Lerp(start, end, elapsed / fadeTime);
            dialogueText.color = color;

            yield return null;
        }

        color.a = end;
        dialogueText.color = color;
    }
}

