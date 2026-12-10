
using System.Collections;
using UnityEngine;
using TMPro;

public class DialogueController : MonoBehaviour
{
    [Header("Text Settings")]
    public TMP_Text dialogueText;
    public TMP_FontAsset dialogueFont;
    public float fontSize = 36f;
    public Color textColor = Color.white;

    [Header("Dialogue Lines")]
    [TextArea(2, 4)]
    public string[] dialogueLines;

    [Header("Animation Settings")]
    public float displayTime = 1.5f;
    public float fadeTime = 0.3f;
    public float delayBetweenLines = 0.2f;

    [Header("Playback")]
    public bool playOnStart = false;

    private Coroutine dialogueCoroutine;

    void Awake()
    {
        if (dialogueText == null)
            dialogueText = GetComponent<TMP_Text>();

        dialogueText.fontSize = fontSize;
        dialogueText.color = textColor;

        if (dialogueFont != null)
            dialogueText.font = dialogueFont;

        dialogueText.text = "";
    }

    void Start()
    {
        if (playOnStart)
            PlayDialogue();
    }

    public void PlayDialogue()
    {
        if (dialogueCoroutine != null)
            StopCoroutine(dialogueCoroutine);

        dialogueCoroutine = StartCoroutine(ShowDialogue());
    }

    IEnumerator ShowDialogue()
    {
        dialogueText.text = "";

        foreach (string line in dialogueLines)
        {
            dialogueText.text = line;

            yield return Fade(0, 1);

            yield return new WaitForSeconds(displayTime);

            yield return Fade(1, 0);

            dialogueText.text = "";

            yield return new WaitForSeconds(delayBetweenLines);
        }

        dialogueCoroutine = null;
    }

    IEnumerator Fade(float start, float end)
    {
        float elapsed = 0;

        Color color = textColor;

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

    public void StopDialogue()
    {
        if (dialogueCoroutine != null)
            StopCoroutine(dialogueCoroutine);

        dialogueCoroutine = null;
        dialogueText.text = "";
    }
}
