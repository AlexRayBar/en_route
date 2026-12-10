
using UnityEngine;
using System.Collections;

public class FadeTrigger : MonoBehaviour
{
    [Header("Fade Settings")]
    public CanvasGroup fadePanel;

    [Header("Fade Out")]
    [Min(0f)]
    public float fadeOutDuration = 2f;

    [Header("Black Screen")]
    [Min(0f)]
    public float blackScreenDuration = 1f;

    [Header("Fade In")]
    [Min(0f)]
    public float fadeInDuration = 2f;

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered || !other.CompareTag("Player"))
            return;

        triggered = true;
        StartCoroutine(PlayFade());
    }

    IEnumerator PlayFade()
    {
        // Fade Out
        yield return StartCoroutine(
            Fade(0f, 1f, fadeOutDuration)
        );

        // Stay black
        yield return new WaitForSeconds(blackScreenDuration);

        // Fade In
        yield return StartCoroutine(
            Fade(1f, 0f, fadeInDuration)
        );
    }

    IEnumerator Fade(float start, float end, float duration)
    {
        if (duration <= 0f)
        {
            fadePanel.alpha = end;
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            fadePanel.alpha = Mathf.Lerp(
                start,
                end,
                elapsed / duration
            );

            yield return null;
        }

        fadePanel.alpha = end;
    }
}
