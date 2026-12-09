
using UnityEngine;
using TMPro;

public class HUDManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TMP_Text txtLives;
    [SerializeField] private TMP_Text txtScore;
    [SerializeField] private TMP_Text txtBombs;
    [SerializeField] private TMP_Text txtWave;
    [SerializeField] private TMP_Text txtWaveStatus;

    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerBomb playerBomb;
    [SerializeField] private WaveManager waveManager;

    private void Update()
    {
        UpdateLives();
        UpdateScore();
        UpdateBombs();
        UpdateWave();
    }

    private void UpdateLives()
    {
        if (playerHealth != null && txtLives != null)
        {
            txtLives.text =
                "VIDAS: " + playerHealth.CurrentLives;
        }
    }

    private void UpdateScore()
    {
        if (GameManager.Instance != null &&
            txtScore != null)
        {
            txtScore.text = "PUNTOS: " +
                GameManager.Instance.Score.ToString("D6");
        }
    }

    private void UpdateBombs()
    {
        if (playerBomb != null && txtBombs != null)
        {
            txtBombs.text =
                "BOMBAS: " + playerBomb.CurrentBombs;
        }
    }

    private void UpdateWave()
    {
        if (waveManager == null)
            return;

        if (txtWave != null)
        {
            txtWave.text =
                "OLEADA: " +
                waveManager.CurrentWave +
                "/" +
                waveManager.TotalWaves;
        }

        if (txtWaveStatus != null)
        {
            txtWaveStatus.text =
                waveManager.WaveStatus;
        }
    }
}
