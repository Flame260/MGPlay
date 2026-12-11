using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager2 : MonoBehaviour
{
    public static GameManager2 Instance;

    public GameObject gameOverUI;
    public GameObject gameClearUI;
    static int restartCount;

    bool ended;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        if (gameOverUI != null) gameOverUI.SetActive(false);
        if (gameClearUI != null) gameClearUI.SetActive(false);

    }

    public void GameOver()
    {
        if (ended) return;
        ended = true;

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ShowFinalScore();
        }
        AudioManager.Instance.Play(AudioManager.Instance.gameOverSound, 1f);
        gameOverUI.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Win()
    {
        if (ended) return;
        ended = true;
        gameClearUI.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        restartCount++;

        if (restartCount % 3 == 0 && AdsManagerScript.Instance != null)
        {
            AdsManagerScript.Instance.ShowInterstitial();
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Test");
    }
}

