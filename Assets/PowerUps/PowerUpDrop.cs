
using UnityEngine;

public class PowerUpDrop : MonoBehaviour
{
    [Header("Drop Settings")]
    [SerializeField] private GameObject[] powerUpPrefabs;

    [Range(0f, 1f)]
    [SerializeField] private float dropChance = 0.25f;

    public void TryDrop()
    {
        if (powerUpPrefabs == null ||
            powerUpPrefabs.Length == 0)
            return;

        if (Random.value > dropChance)
            return;

        int randomIndex = Random.Range(
            0, powerUpPrefabs.Length);

        if (powerUpPrefabs[randomIndex] != null)
        {
            Instantiate(
                powerUpPrefabs[randomIndex],
                transform.position,
                Quaternion.identity
            );
        }
    }
}
