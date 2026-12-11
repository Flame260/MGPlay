using UnityEngine;
using UnityEngine.UI;

public class Boss : MonoBehaviour
{
    
    public int maxHealth = 100;
    public float targetZ = 5f;
    public float moveRange = 3f;
    public float moveSpeed = 1f;
    public float bulletSpeed = 5f;
    public int points = 1000;

    public GameObject bulletPrefab;
    public GameObject explosionPrefab;
    public GameObject[] drops;
    public Slider healthBar;

    int health;
    bool arrived;
    bool dead;
    float time;
    float shootTimer;
    float ringOffset;
    Transform player;

    void Start()
    {
        health = maxHealth;
        PlayerHealth p = FindFirstObjectByType<PlayerHealth>();
        if (p != null)
        {
            player = p.transform;
        }
        UpdateBar();
    }

    void Update()
    {
        if (!arrived)
        {
            Vector3 target = new Vector3(0, 0, targetZ);
            transform.position = Vector3.MoveTowards(transform.position, target, 3f * Time.deltaTime);
            if (Vector3.Distance(transform.position, target) < 0.05f)
            {
                arrived = true;
            }
            return;
        }

        time += Time.deltaTime;
        Vector3 pos = transform.position;
        pos.x = Mathf.Sin(time * moveSpeed) * moveRange;
        transform.position = pos;

        float ratio = health / (float)maxHealth;
        float interval = 1.2f;
        if (ratio < 0.66f) interval = 0.9f;
        if (ratio < 0.33f) interval = 0.6f;

        shootTimer += Time.deltaTime;
        if (shootTimer >= interval)
        {
            shootTimer = 0;
            Attack(ratio);
        }
    }

    void Attack(float ratio)
    {
        if (ratio > 0.66f)
        {
            AimedSpread(5, 15);
        }
        else if (ratio > 0.33f)
        {
            Ring(14, ringOffset);
            ringOffset += 10;
        }
        else
        {
            AimedSpread(7, 12);
            Ring(10, ringOffset);
            ringOffset += 15;
        }
    }

    void AimedSpread(int count, float step)
    {
        Vector3 center = Vector3.back;
        if (player != null)
        {
            center = player.position - transform.position;
            center.y = 0;
            center.Normalize();
        }

        for (int i = 0; i < count; i++)
        {
            float angle = (i - (count - 1) / 2f) * step;
            FireBullet(Quaternion.Euler(0, angle, 0) * center);
        }
    }

    void Ring(int count, float offset)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = i * (360f / count) + offset;
            FireBullet(Quaternion.Euler(0, angle, 0) * Vector3.forward);
        }
    }

    void FireBullet(Vector3 dir)
    {
        Vector3 spawnPos = transform.position;
        spawnPos.y = 0;
        GameObject b = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
        b.GetComponent<Bullet>().Setup(dir, bulletSpeed * WaveManager.difficulty, false);
    }

    public void TakeDamage(int amount)
    {
        if (!arrived || dead) return;

        health -= amount;
        UpdateBar();

        if (health <= 0)
        {
            Die();
        }
    }

    void UpdateBar()
    {
        if (healthBar != null)
        {
            healthBar.value = health / (float)maxHealth;
        }
    }

    void Die()
    {
        dead = true;

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(points);
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play(AudioManager.Instance.enemyDieSound, 1f);
        }

        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }

        foreach (GameObject d in drops)
        {
            Vector3 pos = transform.position + new Vector3(Random.Range(-1.5f, 1.5f), 0, 0);
            Instantiate(d, pos, Quaternion.identity);
        }

        foreach (Bullet b in FindObjectsByType<Bullet>(FindObjectsSortMode.None))
        {
            if (!b.fromPlayer)
            {
                Destroy(b.gameObject);
            }
        }

        Destroy(gameObject);
    }

    void OnTriggerStay(Collider other)
    {
        PlayerHealth hit = other.GetComponentInParent<PlayerHealth>();
        if (hit != null)
        {
            hit.TakeDamage(1);
        }
    }
}