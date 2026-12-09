using UnityEngine.SceneManagement;
using UnityEngine;
using Debug = UnityEngine.Debug;
using UnityEngine.Rendering;

public class Change_Scene : MonoBehaviour
{

    public void MenuChangeScene()
    {
        SceneManager.LoadScene("Tutorial_1");
    }

    public void GameChangeScene()
    {
        SceneManager.LoadScene("TitleScreen");
    }

    public void ChangeSceneFromTutorial()
    {
         SceneManager.LoadScene("Level_1");
    }


    public void NextLevelChangeScene()
    {
        Debug.Log("Next Level");

        string currentScene = SceneManager.GetActiveScene().name;

        int currentLevel = int.Parse(currentScene.Replace("Level_", ""));

        int nextLevel = currentLevel + 1;

        SceneManager.LoadScene("Level_" + nextLevel);
    }

    public void ReplayLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void endOfDemo()
    {
        SceneManager.LoadScene("EndOfDemo");
    }

}
