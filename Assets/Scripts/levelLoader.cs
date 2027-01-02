using UnityEngine;

using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public string[] levelScenes = new string[5];

    public void LoadLevel(int i)
    {
        if(i<0  || i >= levelScenes.Length)
        {
            return;
        }

        SceneManager.LoadScene(levelScenes[i]);
    }
}