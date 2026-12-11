using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int health = 10;
    public TMP_Text hpText;
    public GameObject shieldVisual;

    float hitTimer;
    int maxHealth;
    float shieldTimer;

    void Start()
    {
        maxHealth = health;
        if (shieldVisual != null)
        {
            shieldVisual.SetActive(false);
        }
        UpdateText();
    }

    void Update()
    {
        hitTimer -= Time.deltaTime;
        shieldTimer -= Time.deltaTime;

        if (shieldVisual != null)
        {
            shieldVisual.SetActive(shieldTimer > 0);
        }
    }

    public void TakeDamage(int amount)
    {
        if (hitTimer > 0 || shieldTimer > 0) return;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play(AudioManager.Instance.hurtSound, 1f);
        }

        health -= amount;
        hitTimer = 1.5f;
        UpdateText();

        if (health <= 0)
        {
            GameManager2.Instance.GameOver();
        }
    }

    public void Heal()
    {
        health = Mathf.Min(maxHealth, health + 1);
        UpdateText();
    }

    public void StartShield(float time)
    {
        shieldTimer = time;
    }

    public void Bomb()
    {
        foreach (Bullet b in FindObjectsByType<Bullet>(FindObjectsSortMode.None))
        {
            if (!b.fromPlayer)
            {
                Destroy(b.gameObject);
            }
        }

        foreach (EnemyShip e in FindObjectsByType<EnemyShip>(FindObjectsSortMode.None))
        {
            e.TakeDamage(10);
        }

        Boss boss = FindFirstObjectByType<Boss>();
        if (boss != null)
        {
            boss.TakeDamage(20);
        }
    }

    void UpdateText()
    {
        hpText.text = "HP: " + health;
    }
}
   
