using UnityEngine;

public class PauseGame : MonoBehaviour
{

    public GameObject pauseMenuUI;
    public GameObject pauseButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pauseButton.SetActive(true);
        pauseMenuUI.SetActive(false);
    }

    public void Pause()
    {
        Handheld.Vibrate();
        pauseMenuUI.SetActive(true);
        pauseButton.SetActive(false);

        Time.timeScale = 0f;
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        pauseButton.SetActive(true);

        Time.timeScale = 1f;
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause == true)
        {
            Pause();
        }
    }

}