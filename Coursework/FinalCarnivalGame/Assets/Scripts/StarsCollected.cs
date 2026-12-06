using UnityEngine;
using UnityEngine.UI;

public class StarsCollected : MonoBehaviour
{
    public static StarsCollected Instance;


    public Image Star1;
    public Image Star2;
    public Image Star3;

    public Sprite ColourStar;

    private int StarsCollectedCount = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StarsCollectedCount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddStar()
    {
        StarsCollectedCount++;
        if (StarsCollectedCount == 1)
        {
            Star1.GetComponent<Image>().sprite = ColourStar;
        }
        else if (StarsCollectedCount == 2)
        {
            Star2.GetComponent<Image>().sprite = ColourStar;
        }
        else if (StarsCollectedCount == 3)
        {
            Star3.GetComponent<Image>().sprite = ColourStar;
        }
    }


    private void Awake()
    {
        Instance = this;
    }
}
