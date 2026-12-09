
using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [Header("Shooting")]
    [SerializeField] private GameObject enemyShotPrefab;
    [SerializeField] private float fireInterval = 2f;
    [SerializeField] private float initialDelay = 0.8f;
    [SerializeField] private float shotOffset = 0.5f;

    private Transform player;
    private float nextFireTime;

    private void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        nextFireTime = Time.time + initialDelay;
    }

    private void Update()
    {
        if (player == null ||
            !player.gameObject.activeInHierarchy)
            return;

        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireInterval;
        }
    }

    private void Shoot()
    {
        if (enemyShotPrefab == null)
            return;

        Vector2 direction =
            (player.position - transform.position).normalized;

        Vector3 spawnPosition =
            transform.position +
            (Vector3)direction * shotOffset;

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
}
