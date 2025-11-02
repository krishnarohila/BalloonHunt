using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Text scoreValueField;
    public Text highScoreValueField;
    public GameObject restartButton;
    public bool isGamePaused;
    public List<GameObject> heartsLifeList;

    private float gameScore;
    private float gameHighScore;
    private float maxBalloonLife = 3;
    private float balloonLifeCount;
    


    // Start is called before the first frame update
    void Start()
    {

        InitGameVars();
        Button restartBtn = restartButton.GetComponent<Button>();
        restartBtn.onClick.AddListener(RestartGameOnClick);
    }


    private void ReduceBalloonLife()
    {
        if (heartsLifeList.Count > 0)
        {
            heartsLifeList[heartsLifeList.Count - 1].SetActive(false); // Hide last heart
            heartsLifeList.RemoveAt(heartsLifeList.Count - 1);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (balloonLifeCount <= 0)
        {
            if (gameScore > gameHighScore)
            {
                gameHighScore = gameScore;
                PlayerPrefs.SetInt("HighScore", (int)gameHighScore);
                PlayerPrefs.Save();
            }
            Time.timeScale = 0;
            isGamePaused = true;
            restartButton.SetActive(true);
        }
    }

    private void RestartGameOnClick()
    {
        // Reload the current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1;
        InitGameVars();
    }

    private void InitGameVars()
    {
        gameScore = 0;
        gameHighScore = PlayerPrefs.GetInt("HighScore", 0);
        balloonLifeCount = maxBalloonLife;
        isGamePaused = false;

        highScoreValueField.text = gameHighScore.ToString();
    }

    public void DecrementBalloonLife() 
    {
        balloonLifeCount--;
        ReduceBalloonLife();
    }

    public void IncrementScore(float score)
    {
        gameScore = gameScore + score;
        scoreValueField.text = gameScore.ToString();        
    }
}
