using UnityEngine;

public class PauseGame : MonoBehaviour
{

    public GameObject pauseMenuUI;
    public GameObject pauseButton;
    private GameObject Ball;
    private Rigidbody2D ballRb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Ball = SpawnBall.Instance.ball;
        ballRb = Ball.GetComponent<Rigidbody2D>();
        pauseButton.SetActive(true);
        pauseMenuUI.SetActive(false);
    }

    public void Pause()
    {
        pauseMenuUI.SetActive(true);
        pauseButton.SetActive(false);
        ballRb.constraints = RigidbodyConstraints2D.FreezeAll;
        Time.timeScale = 0f;
        
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        pauseButton.SetActive(true);
        ballRb.constraints = RigidbodyConstraints2D.None;
        Time.timeScale = 1f;
    }
}
