using UnityEngine;
using UnityEngine.UI;

public class CompleteStars : MonoBehaviour
{
    public static CompleteStars Instance;

    public Image Star1;
    public Image Star2;
    public Image Star3;

    public Sprite CollectedStars;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void levelComplete()
    {
        if (StarsCollected.Instance.StarsCollectedCount == 1)
        {
            Star1.GetComponent<Image>().sprite = CollectedStars;
        }
        else if (StarsCollected.Instance.StarsCollectedCount == 2)
        {
            Star1.GetComponent<Image>().sprite = CollectedStars;
            Star2.GetComponent<Image>().sprite = CollectedStars;
        }
        else if (StarsCollected.Instance.StarsCollectedCount == 3)
        {
            Star1.GetComponent<Image>().sprite = CollectedStars;
            Star2.GetComponent<Image>().sprite = CollectedStars;
            Star3.GetComponent<Image>().sprite = CollectedStars;
        }
    }


    private void Awake()
    {
        Instance = this;
    }

}
