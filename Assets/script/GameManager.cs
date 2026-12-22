
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("References")]
    public Blade blade;
    public Spawner spawner;

    [Header("UI")]
    public Text scoreText;
    public GameObject gameOverPanel;
    public Text finalScoreText;

    public int Score { get; private set; }
    public bool IsGameOver { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        NewGame();
    }

    public void AddScore(int points)
    {
        if (IsGameOver) return;

        Score += points;

        if (scoreText != null)
            scoreText.text = "Score: " + Score;
    }

    public void GameOver()
    {
        if (IsGameOver) return;

        IsGameOver = true;

        blade.enabled = false;
        spawner.enabled = false;

        if (finalScoreText != null)
            finalScoreText.text = "Final Score: " + Score;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        NewGame();
    }

    private void NewGame()
    {
        Time.timeScale = 1f;

        ClearScene();

        Score = 0;
        IsGameOver = false;

        if (scoreText != null)
            scoreText.text = "Score: 0";

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        blade.enabled = true;
        spawner.enabled = true;
    }

    private void ClearScene()
    {
        Fruit[] fruits = FindObjectsByType<Fruit>(FindObjectsSortMode.None);

        foreach (Fruit fruit in fruits)
            Destroy(fruit.gameObject);

        Plate[] plates = FindObjectsByType<Plate>(FindObjectsSortMode.None);

        foreach (Plate plate in plates)
            Destroy(plate.gameObject);
    }
}
