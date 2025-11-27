using UnityEngine;
using UnityEngine.SceneManagement;

public class Sceneswitch : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("Game"); // Replace with your scene name
    }

    public void ExitGame()
    {
        Debug.Log("Game is exiting...");

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Only works in the editor
#endif
    }
}
