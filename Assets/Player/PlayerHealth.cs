
using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxLives = 3;
    [SerializeField] private float invulnerabilityTime = 2f;

    private int currentLives;
    private bool isInvulnerable;
    private SpriteRenderer spriteRenderer;

    private float shieldEndTime;

    public int CurrentLives => currentLives;

    public bool ShieldActive =>
        Time.time < shieldEndTime;

    private void Awake()
    {
        currentLives = maxLives;
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    public void TakeDamage(int damage)
    {
        if (isInvulnerable ||
            ShieldActive ||
            currentLives <= 0)
            return;

        currentLives = Mathf.Max(
            0, currentLives - damage);
        AudioManager.Instance?.PlayDamage();

        Debug.Log("Vidas restantes: " + currentLives);

        if (currentLives <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(Invulnerability());
        }
    }

    public void Heal(int amount)
    {
        if (currentLives <= 0)
            return;

        currentLives = Mathf.Clamp(
            currentLives + amount,
            0,
            maxLives
        );

        Debug.Log("Vida recuperada: " + currentLives);
    }

    public void ActivateShield(float duration)
    {
        shieldEndTime = Time.time + duration;

        Debug.Log("ESCUDO ACTIVADO");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            TakeDamage(1);
            Destroy(collision.gameObject);
        }
    }

    private IEnumerator Invulnerability()
    {
        isInvulnerable = true;

        float elapsed = 0f;

        while (elapsed < invulnerabilityTime)
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled =
                    !spriteRenderer.enabled;
            }

            yield return new WaitForSeconds(0.1f);

            elapsed += 0.1f;
        }

        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        isInvulnerable = false;
    }

    private void Die()
    {
        Debug.Log("GAME OVER");
        gameObject.SetActive(false);
    }
}
