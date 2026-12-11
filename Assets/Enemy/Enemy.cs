
using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    public enum MovementType
    {
        Straight,
        ZigZag
    }

    [Header("Movement")]
    [SerializeField] private float speed = -10f;
    [SerializeField] private float lifeTime = 10f;
    [SerializeField] private MovementType movementType;

    [Header("ZigZag")]
    [SerializeField] private float amplitude = 1.5f;
    [SerializeField] private float frequency = 3f;

    [Header("Health")]
    [SerializeField] private int maxHealth = 1;

    [Header("Score")]
    [SerializeField] private int scoreValue = 100;

    [Header("Effects")]
    [SerializeField] private GameObject explosionPrefab;

    private int currentHealth;
    private bool isDestroyed = false;
    private float initialX;
    private float elapsedTime;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Coroutine flashCoroutine;

    void Start()
    {
        currentHealth = maxHealth;
        initialX = transform.position.x;

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;

        Vector3 position = transform.position;

        position.y += speed * Time.deltaTime;

        if (movementType == MovementType.ZigZag)
        {
            position.x = initialX +
                Mathf.Sin(elapsedTime * frequency)
                * amplitude;
        }

        transform.position = position;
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
    }

    public void TakeDamage(int damage)
    {
        if (isDestroyed)
            return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            if (flashCoroutine != null)
                StopCoroutine(flashCoroutine);

            flashCoroutine = StartCoroutine(DamageFlash());
        }
    }

    private IEnumerator DamageFlash()
{
    if (spriteRenderer != null)
    {
        spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(0.25f);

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

    PowerUpDrop powerUpDrop =
        GetComponent<PowerUpDrop>();

    if (powerUpDrop != null)
    {
        powerUpDrop.TryDrop();
    }

    Destroy(gameObject);
    AudioManager.Instance?.PlayExplosion();
}


}

