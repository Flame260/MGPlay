using UnityEngine;
using UnityEngine.SceneManagement;

public class PowerUp : MonoBehaviour
{
    public enum Type { Spread, Rapid, Shield, Heal, Bomb, DoubleScore }

    public Type type;
    public float duration = 8f;
    public float fallSpeed = 2.5f;

    void Update()
    {
        transform.position += Vector3.back * fallSpeed * Time.deltaTime;

        if (transform.position.z < -12)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        PlayerHealth player = other.GetComponent<PlayerHealth>();
        if (player == null) return;

        AutoShoot shoot = other.GetComponent<AutoShoot>();

        if (type == Type.Spread) shoot.StartSpread(duration);
        else if (type == Type.Rapid) shoot.StartRapid(duration);
        else if (type == Type.Shield) player.StartShield(3f);
        else if (type == Type.Heal) player.Heal();
        else if (type == Type.Bomb) player.Bomb();
        else if (type == Type.DoubleScore)
        {
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.StartDoubleScore(10f);
            }
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play(AudioManager.Instance.powerUpSound, 1f);
        }

        Destroy(gameObject);
    }
}

