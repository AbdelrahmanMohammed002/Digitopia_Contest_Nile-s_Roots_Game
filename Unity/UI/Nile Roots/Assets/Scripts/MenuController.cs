using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void PlayGame()
    {
        // Loads the next scene (make sure you add it in Build Settings)
        Debug.Log("Start Game!");
    }

    public void Options()
    {
        // Loads the Options scene (make sure you add it in Build Settings)
        Debug.Log("Options");
    }

    public void QuitGame()
    {
        Debug.Log("Quit!");
        Application.Quit();
    }
}
