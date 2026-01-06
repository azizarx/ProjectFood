using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// Displays level information and handles common UI actions
/// </summary>
public class LevelUI : MonoBehaviour
{
    [Header("Level Info Display")]
    public TextMeshProUGUI levelNameText;
    public TextMeshProUGUI stageTypeText;

    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject levelCompletePanel;

    [Header("Buttons")]
    public Button pauseButton;
    public Button resumeButton;
    public Button restartButton;
    public Button nextLevelButton;
    public Button mainMenuButton;

    private bool isPaused = false;

    private void Start()
    {
        SetupUI();
        SetupButtons();
        HideAllPanels();
    }

    private void SetupUI()
    {
        if (GameManager.Instance != null)
        {
            if (levelNameText != null)
            {
                levelNameText.text = $"Level {GameManager.Instance.GetCurrentLevel()}";
            }

            if (stageTypeText != null)
            {
                stageTypeText.text = GameManager.Instance.IsCollectionStage() ? "Collect!" : "Form!";
            }
        }
    }

    private void SetupButtons()
    {
        if (pauseButton != null)
            pauseButton.onClick.AddListener(TogglePause);

        if (resumeButton != null)
            resumeButton.onClick.AddListener(TogglePause);

        if (restartButton != null)
            restartButton.onClick.AddListener(RestartLevel);

        if (nextLevelButton != null)
            nextLevelButton.onClick.AddListener(NextLevel);

        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(GoToMainMenu);
    }

    private void HideAllPanels()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (levelCompletePanel != null) levelCompletePanel.SetActive(false);
    }

    private void Update()
    {
        // ESC key to pause
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (pausePanel != null)
            pausePanel.SetActive(isPaused);

        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void ShowLevelComplete()
    {
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartCurrentScene();
        }
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoadNextScene();
        }
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}
