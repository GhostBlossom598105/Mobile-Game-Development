using UnityEngine;

public class Bucket_Score : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (Score.Instance.vibrationEnabled == true)
            {
                Handheld.Vibrate();
            }
            Score.Instance.levelPassed();
            Destroy(other.gameObject);
        }
    }
}
