
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBomb : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference bombAction;

    [Header("Bomb Settings")]
    [SerializeField] private int maxBombs = 3;
    [SerializeField] private int bombDamage = 3;
    [SerializeField] private float cooldown = 1f;

    [Header("Effects")]
    [SerializeField] private GameObject bombEffectPrefab;

    private int currentBombs;
    private float nextBombTime;

    public int CurrentBombs => currentBombs;

    private void Awake()
    {
        currentBombs = maxBombs;
    }

    private void OnEnable()
    {
        if (bombAction != null)
        {
            bombAction.action.Enable();
            bombAction.action.started += OnBomb;
        }
    }

    private void OnDisable()
    {
        if (bombAction != null)
        {
            bombAction.action.started -= OnBomb;
        }
    }

    private void OnBomb(InputAction.CallbackContext ctx)
    {
        UseBomb();
    }

    private void UseBomb()
    {
        if (currentBombs <= 0)
            return;

        if (Time.time < nextBombTime)
            return;

        if (Time.timeScale == 0f)
            return;

        currentBombs--;
        AudioManager.Instance?.PlayBomb();

        if (bombEffectPrefab != null)
{
    Instantiate(
        bombEffectPrefab,
        transform.position,
        Quaternion.identity
    );
}

        nextBombTime = Time.time + cooldown;

        Enemy[] enemies =
            FindObjectsByType<Enemy>(
                FindObjectsSortMode.None);

        foreach (Enemy enemy in enemies)
        {
            enemy.TakeDamage(bombDamage);
        }

        EnemyShot[] enemyShots =
            FindObjectsByType<EnemyShot>(
                FindObjectsSortMode.None);

        foreach (EnemyShot enemyShot in enemyShots)
        {
            Destroy(enemyShot.gameObject);
        }

        BossEnemy[] bosses =
        FindObjectsByType<BossEnemy>(
        FindObjectsSortMode.None);

        foreach (BossEnemy boss in bosses)
{
        boss.TakeDamage(bombDamage);
}

        Debug.Log("BOMBA ACTIVADA");
        Debug.Log("Bombas restantes: " + currentBombs);
    }

    public void AddBomb(int amount)
    {
        currentBombs = Mathf.Clamp(
            currentBombs + amount,
            0,
            maxBombs
        );
    }
}

