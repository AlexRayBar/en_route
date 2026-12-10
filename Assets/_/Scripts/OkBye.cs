using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class OkBye : MonoBehaviour
{
    

   public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
    }
}