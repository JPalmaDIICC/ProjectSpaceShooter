
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EndGameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private BossManager bossManager;

    [Header("UI")]
    [SerializeField] private GameObject panelEndGame;
    [SerializeField] private TMP_Text txtResult;
    [SerializeField] private TMP_Text txtResultMessage;
    [SerializeField] private TMP_Text txtFinalScore;

    private bool gameEnded;

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    private void Start()
    {
        panelEndGame.SetActive(false);
    }

    private void Update()
    {
        if (gameEnded)
            return;

        if (playerHealth != null &&
            playerHealth.CurrentLives <= 0)
        {
            EndGame(false);
        }
        else if (bossManager != null &&
                 bossManager.BossDefeated)
        {
            EndGame(true);
        }
    }

    private void EndGame(bool victory)
    {
        gameEnded = true;

        panelEndGame.SetActive(true);

        if (victory)
        {
            txtResult.text = "VICTORIA";
            AudioManager.Instance?.PlayVictory();
            txtResult.color =
                new Color32(101, 232, 178, 255);

            txtResultMessage.text =
                "La galaxia esta a salvo";
        }
        else
        {
            txtResult.text = "GAME OVER";
            AudioManager.Instance?.PlayGameOver();

            txtResult.color =
                new Color32(255, 103, 117, 255);

            txtResultMessage.text =
                "La mision ha fracasado";
        }

        int finalScore = 0;

        if (GameManager.Instance != null)
        {
            finalScore = GameManager.Instance.Score;
        }

        txtFinalScore.text =
            "PUNTUACION FINAL: " +
            finalScore.ToString("D6");

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}
