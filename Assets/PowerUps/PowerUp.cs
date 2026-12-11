
using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public enum PowerUpType
    {
        Health,
        Bomb,
        TripleShot,
        Shield
    }

    [Header("Power Up Settings")]
    [SerializeField] private PowerUpType powerUpType;
    [SerializeField] private float speed = 2f;
    [SerializeField] private float lifeTime = 12f;
    [SerializeField] private float duration = 10f;

    private bool collected;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position +=
            Vector3.down * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected || !collision.CompareTag("Player"))
            return;

        PlayerHealth health =
            collision.GetComponent<PlayerHealth>();

        PlayerBomb bomb =
            collision.GetComponent<PlayerBomb>();

        TwinBee player =
            collision.GetComponent<TwinBee>();

        collected = true;

        switch (powerUpType)
        {
            case PowerUpType.Health:

                if (health != null)
                    health.Heal(1);

                break;

            case PowerUpType.Bomb:

                if (bomb != null)
                    bomb.AddBomb(1);

                break;

            case PowerUpType.TripleShot:

                if (player != null)
                    player.ActivateTripleShot(duration);

                break;

            case PowerUpType.Shield:

                if (health != null)
                    health.ActivateShield(duration);

                break;
        }

        Debug.Log("Power Up obtenido: " + powerUpType);

        AudioManager.Instance?.PlayPowerUp();

        Destroy(gameObject);
    }
}

