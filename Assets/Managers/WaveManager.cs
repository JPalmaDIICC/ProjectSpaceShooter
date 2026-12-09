
using UnityEngine;
using System.Collections;

public class WaveManager : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public string waveName;
        public int enemyCount = 5;
        public float spawnInterval = 2f;
        public int availableEnemyTypes = 1;
    }

    [Header("References")]
    [SerializeField] private EnemyInstanteator spawner;
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Wave Settings")]
    [SerializeField] private Wave[] waves;
    [SerializeField] private float timeBetweenWaves = 3f;

    private int currentWave;
    private string waveStatus = "PREPARADO";
    private bool wavesCompleted;

    public int CurrentWave => currentWave;
    public int TotalWaves => waves.Length;
    public string WaveStatus => waveStatus;
    public bool WavesCompleted => wavesCompleted;

    private void Start()
    {
        StartCoroutine(WaveRoutine());
    }

    private bool PlayerAlive()
    {
        return playerHealth != null &&
            playerHealth.CurrentLives > 0;
    }

    private IEnumerator WaveRoutine()
    {
        for (int i = 0; i < waves.Length; i++)
        {
            if (!PlayerAlive())
                yield break;

            currentWave = i + 1;

            Wave wave = waves[i];

            waveStatus = wave.waveName;

            Debug.Log(
                "OLEADA " + currentWave +
                ": " + wave.waveName
            );

            yield return new WaitForSeconds(2f);

            for (int j = 0; j < wave.enemyCount; j++)
            {
                if (!PlayerAlive())
                    yield break;

                int enemyIndex = Random.Range(
                    0,
                    Mathf.Max(1, wave.availableEnemyTypes)
                );

                spawner.SpawnEnemy(enemyIndex);

                yield return new WaitForSeconds(
                    wave.spawnInterval
                );
            }

            while (FindObjectsByType<Enemy>(
                FindObjectsSortMode.None).Length > 0)
            {
                if (!PlayerAlive())
                    yield break;

                yield return new WaitForSeconds(0.25f);
            }

            if (!PlayerAlive())
                yield break;

            waveStatus = "OLEADA COMPLETADA";

            Debug.Log(
                "Oleada " + currentWave + " completada"
            );

            if (i < waves.Length - 1)
            {
                yield return new WaitForSeconds(
                    timeBetweenWaves
                );
            }
        }

        if (!PlayerAlive())
            yield break;

        wavesCompleted = true;

        waveStatus = "OLEADAS COMPLETADAS";

        Debug.Log("TODAS LAS OLEADAS COMPLETADAS");
    }
}
