using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;
    //The score for the current session
    public int score = 0;
    //The max time the game can play
    public float endGameTimerMax = 60f;
    //The current time remaining
    public float endGameTimerCurrent;

    //Max and min time between targets
    public float TargetTimerMax = 5f;
    public float TargetTimerMin = 2f;
    //The current time between eggs
    public float TargetTimerCurrent;

    //An Array of different targets to spawn from
    public GameObject[] theTargets;

    //min and max boundarys for X to spawn
    private float minX, maxX;

    //Position to spawn on y-axis for targets

    [SerializeField]
    private float spawnY;

    //The text holders for the score and timer
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI finalscoreText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f;
        gameOverPanel.SetActive(false);
        //calculate the min and max X bounds using the camera
        //These values represent the bottome left and bottom right of the screen
        Vector3 leftBound = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0));
        Vector3 rightBound = Camera.main.ViewportToWorldPoint(new Vector3(1, 0, 0));

        //Get the upper bounds of the camera
        Vector3 topBound = Camera.main.ViewportToWorldPoint(new Vector3(0, 1, 0));

        //Assign our minX and maxX values the X value derived from the camera
        minX = leftBound.x;
        maxX = rightBound.x;

        //Assign our Y spawn point
        //spawnY = topBound.y;

        //sets our TargetTimer to minimun possible spawn time to start
        TargetTimerCurrent = TargetTimerMax;

        //sets our EndGameTimer to start position
        endGameTimerCurrent = endGameTimerMax;
    }

    // Update is called once per frame
    void Update()
    {
        //reduces or timers
        TargetTimerCurrent -= Time.deltaTime;
        endGameTimerCurrent -= Time.deltaTime;

        //if its time for an Target to spawn
        if (TargetTimerCurrent <= 0)
        {
            SpawnTarget();
        }

        if (endGameTimerCurrent <= 0)
        {
            
            
            gameOverPanel.SetActive(true);
            finalScoreText.text = "Score: " + score;
            // Pause the game
            Time.timeScale = 0f;

        }

        //updating the current value of the score text
        scoreText.text = "Score: " + score;

        //Updating the current value of the timer text. we convert it to a string and format it to 2 decimal places.
        timerText.text = "Time Remaining" + endGameTimerCurrent.ToString("F2");
    }

    public void SpawnTarget()
    {
        //resets Target timer to a point between max and min values
        TargetTimerCurrent = Random.Range(TargetTimerMin, TargetTimerMax);

        //sets a random range in X-axis
        float randomX = Random.Range(minX, maxX);

        //creates a point for Target to spawn at
        Vector3 spawnPosition = new Vector3(randomX, spawnY, 0);

        //spawn a random egg between the max and min egg ranges
        Instantiate(theTargets[Random.Range(0, theTargets.Length)], spawnPosition, Quaternion.identity);
    }
}
