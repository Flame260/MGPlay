using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class WaveManager : MonoBehaviour
{
    public static float difficulty = 1f;

    public GameObject[] enemyPrefabs;  
    public GameObject[] bossPrefabs;
    public int bossEvery = 5;
    public int startLevel = 1;         
    public TMP_Text waveText;
    public Slider bossBar;

    void Start()
    {
        difficulty = 1f;
        if (bossBar != null)
        {
            bossBar.gameObject.SetActive(false);
        }
        StartCoroutine(PlayForever());
    }

    IEnumerator PlayForever()
    {
        yield return new WaitForSeconds(1.5f);

        int level = startLevel;

        while (true)
        {
            difficulty = Mathf.Min(1f + (level - 1) * 0.1f, 2.5f);

            if (level % bossEvery == 0)
            {
                waveText.text = "BOSS INCOMING";
                yield return new WaitForSeconds(2f);
                waveText.text = "";
                yield return StartCoroutine(BossLevel(level));
            }
            else
            {
                waveText.text = "LEVEL " + level;
                yield return new WaitForSeconds(2f);
                waveText.text = "";
                yield return StartCoroutine(NormalLevel(level));
            }

            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddScore(level * 100);
            }

            level++;
            yield return new WaitForSeconds(2f);
        }
    }

    IEnumerator NormalLevel(int level)
    {
        Camera cam = Camera.main;
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        int count = Mathf.Min(6 + level * 2, 30);
        float delay = Mathf.Max(0.25f, 0.8f - level * 0.04f);

        // new enemy types unlock as the levels go up
        int types = Mathf.Min(enemyPrefabs.Length, 1 + level / 2);

        for (int i = 0; i < count; i++)
        {
            int pick = Random.Range(0, types);
            float x = Random.Range(-halfWidth + 1, halfWidth - 1);
            Instantiate(enemyPrefabs[pick], new Vector3(x, 0, halfHeight + 2), Quaternion.identity);
            yield return new WaitForSeconds(delay);
        }

        while (FindObjectsByType<EnemyShip>(FindObjectsSortMode.None).Length > 0)
        {
            yield return null;
        }
    }

    IEnumerator BossLevel(int level)
    {
        Camera cam = Camera.main;
        float halfHeight = cam.orthographicSize;

        int bossNumber = level / bossEvery;
        GameObject prefab = bossPrefabs[(bossNumber - 1) % bossPrefabs.Length];

        GameObject go = Instantiate(prefab, new Vector3(0, 0, halfHeight + 4), Quaternion.identity);
        Boss boss = go.GetComponent<Boss>();
        boss.maxHealth = 200 + (bossNumber - 1) * 100;

        if (bossBar != null)
        {
            bossBar.gameObject.SetActive(true);
            bossBar.value = 1f;
            boss.healthBar = bossBar;
        }

        while (boss != null)
        {
            yield return null;
        }

        if (bossBar != null)
        {
            bossBar.gameObject.SetActive(false);
        }
    }
}