
using UnityEngine;

public class BossManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Boss Settings")]
    [SerializeField] private GameObject bossPrefab;
    [SerializeField] private Transform bossSpawnPoint;

    private BossEnemy activeBoss;

    private bool bossSpawned;
    private bool bossDefeated;

    public BossEnemy ActiveBoss => activeBoss;

    public bool BossSpawned => bossSpawned;
    public bool BossDefeated => bossDefeated;

    private void Update()
    {
        if (playerHealth == null ||
            playerHealth.CurrentLives <= 0)
            return;

        if (!bossSpawned &&
            waveManager != null &&
            waveManager.WavesCompleted)
        {
            SpawnBoss();
        }

        if (bossSpawned &&
            !bossDefeated &&
            activeBoss == null)
        {
            bossDefeated = true;

            Debug.Log("VICTORIA");
        }
    }

    private void SpawnBoss()
    {
        if (bossPrefab == null ||
            bossSpawnPoint == null)
            return;

        GameObject boss = Instantiate(
            bossPrefab,
            bossSpawnPoint.position,
            Quaternion.identity
        );

        activeBoss = boss.GetComponent<BossEnemy>();

        if (activeBoss == null)
        {
            Debug.LogError(
                "El prefab no tiene BossEnemy");

            Destroy(boss);
            return;
        }

        bossSpawned = true;

        AudioManager.Instance?.PlayBossMusic();

        Debug.Log("JEFE FINAL EN COMBATE");
    }
}
