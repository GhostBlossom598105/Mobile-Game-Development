using UnityEngine;

public class SpawnBall : MonoBehaviour
{
    public static SpawnBall Instance;

    public GameObject ballPrefab;

    public GameObject ball;

    public Transform spawnPoint;


    private void Start()
    {

    }

    public void ballSpawn()
    {
        ball = Instantiate(ballPrefab, spawnPoint.position, spawnPoint.rotation);
    }

    private void Awake()
    {
        Instance = this;
        ballSpawn();
    }

}
