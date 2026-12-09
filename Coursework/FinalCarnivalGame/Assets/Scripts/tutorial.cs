using UnityEngine;

public class tutorial : MonoBehaviour
{

    public GameObject tutorialText;
    public GameObject gameover;
    public GameObject nextLevel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (gameover.activeInHierarchy)
        {
            tutorialText.SetActive(false);
        }
        else if (nextLevel.activeInHierarchy)
        {
            tutorialText.SetActive(false);
        }
    }
}
