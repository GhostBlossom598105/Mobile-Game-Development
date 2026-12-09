using UnityEngine;
using UnityEngine.SceneManagement;

public class Tutorial_Scene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void NextTutorialLevel()
    {
        Debug.Log("Next Level");

        string currentScene = SceneManager.GetActiveScene().name;

        int currentLevel = int.Parse(currentScene.Replace("Tutorial_", ""));

        int nextLevel = currentLevel + 1;

        SceneManager.LoadScene("Tutorial_" + nextLevel);
    }


}
