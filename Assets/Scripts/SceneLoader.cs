using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // Load a scene by its name (e.g., "MainMenu", "Game")
    public void LoadSceneByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // Load a scene by its index in Build Settings
    public void LoadSceneByIndex(int index)
    {
        SceneManager.LoadScene(index);
    }

    // Restart the currently active scene
    public void RestartCurrentScene()
    {
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.name); // ✅ Fix: use current.name
    }

    // Load MainMenu when game is over
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu"); // ✅ Make sure "MainMenu" is the exact name
    }
}
