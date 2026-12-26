using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [SerializeField] private int maxMissedBalls = 8;

    private int missedBalls;

    public int score;

    public TMP_Text scoreText;

    // Stores score while paused
    public static int savedScore = 0;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    void Start()
    {
        // Restore saved score instead of resetting
        score = savedScore;

        missedBalls = 0;

        UpdateScoreDisplay();
    }

    public void BallMissed()
    {
        missedBalls++;

        if (missedBalls >= maxMissedBalls)
        {
            GameOver();

            SceneManager.LoadScene(3);
        }
    }

    public void BallCaught()
    {
        Debug.Log("BallCaught CALLED");

        score++;

        // Save latest score continuously
        savedScore = score;

        missedBalls = Mathf.Max(0, missedBalls - 1);

        UpdateScoreDisplay();
    }

    void UpdateScoreDisplay()
    {
        if (scoreText == null)
        {
            return;
        }

        scoreText.text = "Score: " + score;
    }

    void GameOver()
    {
        Time.timeScale = 0f;
        ResetScore();

    }

    // Restart game from zero
    public void ResetScore()
    {
        score = 0;
        savedScore = 0;

        UpdateScoreDisplay();
    }
}