using UnityEngine;

public class QuitManager : MonoBehaviour
{
    public void QuitGame()
    {
        // Logs a message so you can verify it works inside the Unity Editor
        Debug.Log("Quit button pressed!");

        #if UNITY_EDITOR
            // Stops play mode if testing inside the Unity Editor
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            // Quits the actual built application
            Application.Quit();
        #endif
    }
}
