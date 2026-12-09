
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Score")]
    [SerializeField] private int score = 0;

    public int Score => score;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        score = 0;
    }

    public void AddScore(int points)
    {
        score += points;

        Debug.Log("Puntuacion: " + score);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
