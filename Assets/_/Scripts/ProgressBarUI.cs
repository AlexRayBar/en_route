using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// Drives a progress bar in YOUR HUD canvas. Add it to any UI object, then fill in whichever
/// slots you use: a Slider, a Filled Image, a marker (van icon) and/or a percent text.
/// Everything is optional.
public class ProgressBarUI : MonoBehaviour
{
    [Tooltip("A UI Slider (Min 0, Max 1). Its fill grows with progress.")]
    public Slider slider;

    [Tooltip("Or an Image with Image Type = Filled, Fill Method = Horizontal.")]
    public Image fillImage;

    [Tooltip("Optional icon (like a van) that slides along the bar. Must be a child of the bar, anchored middle-center.")]
    public RectTransform marker;
    [Tooltip("The bar the marker slides along (its width is used).")]
    public RectTransform markerTrack;

    [Tooltip("Optional text showing e.g. 42%.")]
    public TMP_Text percentText;

    [Tooltip("Optional. Hidden during the driveway intro if set.")]
    public CanvasGroup group;

    public float smoothing = 12f; // higher = bar follows faster

    float shown;

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        if (group != null) group.alpha = gm.State == GameState.Intro ? 0f : 1f;

        float target = gm.Progress;
        shown = target < shown - 0.5f ? target : Mathf.Lerp(shown, target, 1f - Mathf.Exp(-smoothing * Time.deltaTime));

        if (slider != null) slider.value = shown;
        if (fillImage != null) fillImage.fillAmount = shown;

        if (marker != null && markerTrack != null)
        {
            var pos = marker.anchoredPosition;
            pos.x = (shown - 0.5f) * markerTrack.rect.width;
            marker.anchoredPosition = pos;
        }

        if (percentText != null) percentText.text = Mathf.RoundToInt(shown * 100f) + "%";
    }
}
