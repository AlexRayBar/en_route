using UnityEngine;

public class CanvasCursorHandler : MonoBehaviour
{
    [Header("Settings when Canvas is Closed")]
    [Tooltip("Check this if your game normally hides and locks the cursor during gameplay (e.g., First-Person games).")]
    public bool hideAndLockOnDisable = true;

    // Automatically runs when the Canvas GameObject is set to Active
    private void OnEnable()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    // Automatically runs when the Canvas GameObject is set to Inactive
    private void OnDisable()
    {
        if (hideAndLockOnDisable)
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }
}
