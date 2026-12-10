
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject panelMainMenu;
    [SerializeField] private GameObject panelControls;
    [SerializeField] private GameObject panelPause;
    [SerializeField] private GameObject panelEndGame;

    private bool gameStarted;
    private bool isPaused;

    private static bool restartDirectly;

    private void Start()
    {
        panelControls.SetActive(false);
        panelPause.SetActive(false);

        if (restartDirectly)
        {
            restartDirectly = false;
            PlayGame();
        }
        else
        {
            panelMainMenu.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    private void Update()
    {
        if (!gameStarted)
            return;

        if (panelEndGame.activeSelf)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PlayGame()
    {
        gameStarted = true;
        isPaused = false;

        panelMainMenu.SetActive(false);
        panelControls.SetActive(false);
        panelPause.SetActive(false);

        Time.timeScale = 1f;
    }

    public void ShowControls()
    {
        panelMainMenu.SetActive(false);
        panelControls.SetActive(true);
    }

    public void HideControls()
    {
        panelControls.SetActive(false);
        panelMainMenu.SetActive(true);
    }

    public void PauseGame()
    {
        isPaused = true;

        panelPause.SetActive(true);

        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;

        panelPause.SetActive(false);

        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        restartDirectly = true;

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        restartDirectly = false;

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
