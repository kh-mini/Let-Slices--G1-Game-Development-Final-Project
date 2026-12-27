using System.Collections;
using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("References")]
    public Blade blade;
    public Spawner spawner;

    [Header("Knives (lives)")]
    public int maxKnives = 3;
    public GameObject[] knifeIcons;        // knife icons on screen
    public GameObject knifeLostPopup;      // "You lost one knife!"
    public float popupDuration = 1.5f;

    [Header("Missed snacks")]
    public int missesPerKnife = 5;         // misses allowed before losing a knife
    public TMP_Text missText;              // shows "Misses left: 5"

    [Header("UI")]
    public TMP_Text scoreText;
    public TMP_Text highScoreText;
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;
    public TMP_Text gameOverHighScoreText;

    [Header("Floating text")]
    public FloatingText floatingTextPrefab;

    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public int Knives { get; private set; }
    public int MissesLeft { get; private set; }
    public bool IsGameOver { get; private set; }

    private bool isRecovering;
    private const string HighScoreKey = "HighScore";
    
    public AudioSource audioSource;
    public AudioClip cutSound;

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
        HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        NewGame();
    }

    public void AddScore(int points)
    {
        if (IsGameOver) return;

        Score += points;

        if (Score > HighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt(HighScoreKey, HighScore);
            PlayerPrefs.Save();
        }

        UpdateScoreUI();
    }

    // Called by Fruit.cs when a snack falls off the screen without being sliced
    public void MissSnack()
    {
        if (IsGameOver || isRecovering) return;

        MissesLeft--;
        UpdateMissUI();

        if (MissesLeft <= 0)
            LoseKnife();
    }

    // Called by Plate.cs when a boom object is sliced, and by MissSnack()
    public void LoseKnife()
    {
        if (IsGameOver || isRecovering) return;

        Knives--;
        UpdateKnifeUI();
        ClearScene();

        // Reset the miss counter back to full after any lost knife
        MissesLeft = missesPerKnife;
        UpdateMissUI();

        if (Knives <= 0)
        {
            GameOver();
            return;
        }

        StartCoroutine(RecoverRoutine());
    }

    private IEnumerator RecoverRoutine()
    {
        isRecovering = true;
        spawner.enabled = false;

        if (knifeLostPopup != null)
            knifeLostPopup.SetActive(true);

        yield return new WaitForSeconds(popupDuration);

        if (knifeLostPopup != null)
            knifeLostPopup.SetActive(false);

        if (!IsGameOver)
            spawner.enabled = true;   // spawner waits 1 s, then continues

        isRecovering = false;
    }

    public void GameOver()
    {
        if (IsGameOver) return;

        IsGameOver = true;
        SetHudVisible(false);

        blade.enabled = false;
        spawner.enabled = false;

        if (finalScoreText != null)
            finalScoreText.text = Score.ToString();

        if (gameOverHighScoreText != null)
            gameOverHighScoreText.text = HighScore.ToString();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
       
        scoreText.enabled = false; 
        highScoreText.enabled = false;
    

    }
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void NewGame()
    {
        StopAllCoroutines();

        Time.timeScale = 1f;

        ClearScene();

        Score = 0;
        Knives = maxKnives;
        MissesLeft = missesPerKnife;
        IsGameOver = false;
        isRecovering = false;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
            SetHudVisible(true);
        }
        if (knifeLostPopup != null) knifeLostPopup.SetActive(false);

        UpdateScoreUI();
        UpdateKnifeUI();
        UpdateMissUI();
       

        blade.enabled = true;
        spawner.enabled = true;
    }
    public void PlayCutSound()
    {
        if (audioSource != null && cutSound != null)
        {
            audioSource.PlayOneShot(cutSound);
        }
    }

    private void ClearScene()
    {
        foreach (Fruit fruit in FindObjectsByType<Fruit>(FindObjectsSortMode.None))
            Destroy(fruit.gameObject);

        foreach (Plate plate in FindObjectsByType<Plate>(FindObjectsSortMode.None))
            Destroy(plate.gameObject);
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + Score;

        if (highScoreText != null)
            highScoreText.text = "Best: " + HighScore;
    }

    private void UpdateKnifeUI()
    {
        for (int i = 0; i < knifeIcons.Length; i++)
        {
            if (knifeIcons[i] != null)
                knifeIcons[i].SetActive(i < Knives);
        }
    }

    private void UpdateMissUI()
    {
        if (missText != null)
            missText.text = "Misses left: " + MissesLeft;
    }
    private void SetHudVisible(bool visible)
    {
        if (scoreText != null) scoreText.gameObject.SetActive(visible);
        if (highScoreText != null) highScoreText.gameObject.SetActive(visible);
        if (missText != null) missText.gameObject.SetActive(visible);
    }
    public void ShowFloatingText(Vector3 position, string message, Color color, float scale = 1f)
    {
        if (floatingTextPrefab == null) return;

        // Slightly toward the camera so it draws in front of the snacks
        FloatingText text = Instantiate(
            floatingTextPrefab,
            position + Vector3.back,
            Quaternion.identity
        );

        text.transform.localScale *= scale;
        text.Setup(message, color);
    }

    public void Gohome()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

}

