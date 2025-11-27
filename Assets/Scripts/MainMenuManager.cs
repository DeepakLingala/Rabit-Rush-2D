using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    // Called when Start button is clicked
    public void OnStartButtonClicked()
    {
        SceneManager.LoadScene("Game"); // ✅ Ensure "Game" is the exact scene name in Build Settings
    }

    // Called when Quit button is clicked
    public void OnQuitButtonClicked()
    {
        Application.Quit();
        Debug.Log("Game Quit"); // This will show in editor only, not on real builds
    }
}
