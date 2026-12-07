using UnityEngine;

public class SpawnBall : MonoBehaviour
{
    public static SpawnBall Instance;

    public GameObject ballPrefab;

    public GameObject ball;


    private void Start()
    {

    }

    public void ballSpawn()
    {
        ball = Instantiate(ballPrefab);
    }

    private void Awake()
    {
        Instance = this;
        ballSpawn();
    }

}
