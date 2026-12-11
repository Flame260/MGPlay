using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public TMP_Text scoreText;
    public TMP_Text finalScoreText;

    int score;
    float doubleTimer;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        scoreText.text = "SCORE: 0";
    }

    void Update()
    {
        doubleTimer -= Time.deltaTime;
    }

    public void AddScore(int amount)
    {
        if (doubleTimer > 0)
        {
            amount = amount * 2;
        }
        score += amount;
        scoreText.text = "SCORE: " + score;
    }

    public void StartDoubleScore(float time)
    {
        doubleTimer = time;
    }

    public void ShowFinalScore()
    {
        int best = PlayerPrefs.GetInt("HighScore", 0);
        if (score > best)
        {
            best = score;
            PlayerPrefs.SetInt("HighScore", best);
        }

        if (finalScoreText != null)
        {
            finalScoreText.text = "SCORE: " + score + "\nBEST: " + best;
        }
    }
}
