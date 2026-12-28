
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("Assign only the Pause Panel")]
    [SerializeField] private GameObject pausePanel;

    private Button[] buttons;

    private void Start()
    {
        if (pausePanel == null)
        {
            Debug.LogError("Pause Panel is not assigned!");
            return;
        }

        // Find all buttons inside the Pause Panel
        buttons = pausePanel.GetComponentsInChildren<Button>(true);

        foreach (Button button in buttons)
        {
            switch (button.name)
            {
                case "PauseButton":
                    button.onClick.AddListener(PauseGame);
                    break;

                case "ResumeButton":
                    button.onClick.AddListener(ResumeGame);
                    break;

                case "RestartButton":
                    button.onClick.AddListener(RestartGame);
                    break;

                case "LeaveButton":
                    button.onClick.AddListener(LeaveGame);
                    break;
            }
        }

        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pausePanel.activeSelf)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LeaveGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
