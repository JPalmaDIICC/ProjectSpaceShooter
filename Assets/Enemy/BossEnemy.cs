
using UnityEngine;
using System.Collections;

public class BossEnemy : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 60;
    [SerializeField] private int scoreValue = 5000;

    [Header("Movement")]
    [SerializeField] private float moveAmplitude = 5f;
    [SerializeField] private float moveFrequency = 1.2f;

    [Header("Attack")]
    [SerializeField] private GameObject enemyShotPrefab;
    [SerializeField] private float phase1Interval = 1.5f;
    [SerializeField] private float phase2Interval = 1.2f;
    [SerializeField] private float phase3Interval = 0.8f;

    [Header("Effects")]
    [SerializeField] private GameObject explosionPrefab;

    private int currentHealth;
    private float elapsedTime;
    private float nextFireTime;

    private Vector3 initialPosition;
    private Transform player;

    private bool isDestroyed;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Coroutine flashCoroutine;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    public bool IsDefeated => isDestroyed;

    public int CurrentPhase
    {
        get
        {
            float percentage =
                (float)currentHealth / maxHealth;

            if (percentage > 2f / 3f)
                return 1;

            if (percentage > 1f / 3f)
                return 2;

            return 3;
        }
    }

    private void Awake()
    {
        currentHealth = maxHealth;

        initialPosition = transform.position;

        spriteRenderer =
            GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    private void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        nextFireTime = Time.time + 2f;
    }

    private void Update()
    {
        if (isDestroyed ||
            player == null ||
            !player.gameObject.activeInHierarchy)
            return;

        MoveBoss();

        if (Time.time >= nextFireTime)
        {
            Attack();
        }
    }

    private void MoveBoss()
    {
        elapsedTime += Time.deltaTime;

        Vector3 position = initialPosition;

        position.x += Mathf.Sin(
            elapsedTime * moveFrequency)
            * moveAmplitude;

        transform.position = position;
    }

    private void Attack()
    {
        Vector2 direction =
            (player.position -
            transform.position).normalized;

        switch (CurrentPhase)
        {
            case 1:

                SpawnBullet(direction);

                nextFireTime =
                    Time.time + phase1Interval;

                break;

            case 2:

                for (int i = -2; i <= 2; i++)
                {
                    Vector2 rotatedDirection =
                        Quaternion.Euler(
                            0, 0, i * 15f)
                        * direction;

                    SpawnBullet(rotatedDirection);
                }

                nextFireTime =
                    Time.time + phase2Interval;

                break;

            case 3:

                for (int i = 0; i < 12; i++)
                {
                    float angle =
                        i * 30f + elapsedTime * 20f;

                    Vector2 radialDirection =
                        Quaternion.Euler(
                            0, 0, angle)
                        * Vector2.down;

                    SpawnBullet(radialDirection);
                }

                nextFireTime =
                    Time.time + phase3Interval;

                break;
        }
    }

    private void SpawnBullet(Vector2 direction)
    {
        if (enemyShotPrefab == null)
            return;

        Vector3 spawnPosition =
            transform.position +
            (Vector3)direction * 0.8f;

        GameObject bullet = Instantiate(
            enemyShotPrefab,
            spawnPosition,
            Quaternion.identity
        );

        EnemyShot enemyShot =
            bullet.GetComponent<EnemyShot>();

        if (enemyShot != null)
        {
            enemyShot.SetDirection(direction);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDestroyed)
            return;

        if (collision.CompareTag("PlayerShot"))
        {
            if (!collision.gameObject.activeSelf)
                return;

            collision.gameObject.SetActive(false);
            Destroy(collision.gameObject);

            TakeDamage(1);
        }

        if (collision.CompareTag("Player"))
        {
            PlayerHealth health =
                collision.GetComponent<PlayerHealth>();

            if (health != null)
            {
                health.TakeDamage(1);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDestroyed)
            return;

        currentHealth = Mathf.Max(
            0, currentHealth - damage);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            if (flashCoroutine != null)
                StopCoroutine(flashCoroutine);

            flashCoroutine =
                StartCoroutine(DamageFlash());
        }
    }

    private IEnumerator DamageFlash()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.red;

            yield return new WaitForSeconds(0.15f);

            spriteRenderer.color = originalColor;
        }
    }

    
private void Die()
{
    isDestroyed = true;

    if (explosionPrefab != null)
    {
        Instantiate(
            explosionPrefab,
            transform.position,
            Quaternion.identity
        );
    }

    if (GameManager.Instance != null)
    {
        GameManager.Instance.AddScore(scoreValue);
    }

    Debug.Log("JEFE FINAL DERROTADO");

    Destroy(gameObject);
    AudioManager.Instance?.PlayExplosion();
}

}

