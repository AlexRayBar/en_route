using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// Keyboard + swipe input. Works with the new Input System or the legacy Input Manager.
public static class LaneInput
{
    const float SwipePixels = 60f;
    static Vector2 swipeStart;
    static bool tracking;

    /// Returns -1 (left), 1 (right) or 0 (nothing this frame).
    public static int ReadLaneChange()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame) return -1;
            if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame) return 1;
        }
        var ts = Touchscreen.current;
        if (ts != null)
        {
            var t = ts.primaryTouch;
            if (t.press.wasPressedThisFrame) { swipeStart = t.position.ReadValue(); tracking = true; }
            else if (tracking && t.press.isPressed)
            {
                float dx = t.position.ReadValue().x - swipeStart.x;
                if (Mathf.Abs(dx) > SwipePixels) { tracking = false; return dx > 0 ? 1 : -1; }
            }
            if (t.press.wasReleasedThisFrame) tracking = false;
        }
#else
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) return -1;
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) return 1;
        if (Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Began) { swipeStart = t.position; tracking = true; }
            else if (tracking && t.phase == TouchPhase.Moved)
            {
                float dx = t.position.x - swipeStart.x;
                if (Mathf.Abs(dx) > SwipePixels) { tracking = false; return dx > 0 ? 1 : -1; }
            }
            else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) tracking = false;
        }
#endif
        return 0;
    }

    public static bool RestartPressed()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null && (kb.rKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame)) return true;
        var ts = Touchscreen.current;
        return ts != null && ts.primaryTouch.press.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)
            || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began);
#endif
    }
}
