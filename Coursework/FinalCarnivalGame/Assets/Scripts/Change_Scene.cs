using UnityEngine.SceneManagement;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class Change_Scene : MonoBehaviour
{

    public void MenuChangeScene()
    {
        SceneManager.LoadScene("SampleLevel");
    }

    public void GameChangeScene()
    {
        SceneManager.LoadScene("TitleScreen");
    }

    public void NextLevelChangeScene()
    {
        Debug.Log("Next Level");
        //SceneManager.LoadScene("SampleLevel2");
    }

    public void ReplayLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }


}
