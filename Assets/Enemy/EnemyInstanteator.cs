
using UnityEngine;

public class EnemyInstanteator : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    [SerializeField] GameObject[] enemyPrefabs;

    [Header("Spawn Area")]
    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRight;

    public GameObject SpawnEnemy(int enemyIndex)
    {
        if (enemyPrefabs == null ||
            enemyPrefabs.Length == 0)
            return null;

        if (topLeft == null || bottomRight == null)
            return null;

        enemyIndex = Mathf.Clamp(
            enemyIndex,
            0,
            enemyPrefabs.Length - 1
        );

        float randX = Random.Range(
            topLeft.position.x,
            bottomRight.position.x
        );

        float randY = Random.Range(
            bottomRight.position.y,
            topLeft.position.y
        );

        Vector3 spawnPosition =
            new Vector3(randX, randY, 0f);

        return Instantiate(
            enemyPrefabs[enemyIndex],
            spawnPosition,
            Quaternion.identity
        );
    }
}
