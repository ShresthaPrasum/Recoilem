using UnityEngine;
using UnityEngine.SceneManagement;

public class Home : MonoBehaviour
{
    public string gameSceneName = "Guide";

    public string levelSceneName = "Levels";

    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void LoadLevels()
    {
        SceneManager.LoadScene(levelSceneName);
    }

}