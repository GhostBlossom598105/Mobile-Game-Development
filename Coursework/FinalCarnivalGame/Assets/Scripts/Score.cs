using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{

    public bool vibrationEnabled = true;
    public GameObject gameOverScreen;
    public GameObject levelPassedScreen;

    public static Score Instance;

    public TMP_Text Score_UI;
    public TMP_Text Ball_UI;

    public int Balls;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameOverScreen.SetActive(false);
        levelPassedScreen.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void levelPassed()
    {
        if (gameOverScreen.activeSelf == false)
        {
            levelPassedScreen.SetActive(true);
            CompleteStars.Instance.levelComplete();
        }
    }

    public void gameOver()
    {
        gameOverScreen.SetActive(true);
    }

    private void Awake()
    {
       Instance = this;
    }

}
