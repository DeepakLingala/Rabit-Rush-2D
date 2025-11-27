using UnityEngine;

public class UIManager : MonoBehaviour
{
    // This will be called by the Exit button OnClick()
    public void ExitGame()
    {
        Debug.Log("Exit button clicked!");
        
        // For standalone builds
        Application.Quit();

        // In Editor only (for testing inside Unity)
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
