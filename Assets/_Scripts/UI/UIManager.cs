using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private Image[] healthImages;

    [Header("Menus")]
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject victoryPanel;

    [Header("Game Over")]
    [SerializeField] private TextMeshProUGUI gameOverText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Subscribe to events
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged.AddListener(UpdateScore);
        }

        if (PlayerHealth.Instance != null)
        {
            PlayerHealth.Instance.OnHealthChanged.AddListener(UpdateHealth);
        }

        // Initialize UI
        HidePauseMenu();
        HideGameOver();
        HideVictory();
        UpdateLevel();
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score.ToString();
        }
    }

    public void UpdateHealth(int health)
    {
        if (healthImages == null || healthImages.Length == 0) return;

        for (int i = 0; i < healthImages.Length; i++)
        {
            if (healthImages[i] != null)
            {
                healthImages[i].enabled = i < health;
            }
        }
    }

    public void UpdateLevel()
    {
        if (levelText != null && GameManager.Instance != null)
        {
            levelText.text = "Level: " + GameManager.Instance.CurrentLevel + "/" + GameManager.Instance.TotalLevels;
        }
    }

    public void ShowPauseMenu()
    {
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(true);
        }
    }

    public void HidePauseMenu()
    {
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(false);
        }
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (gameOverText != null)
        {
            gameOverText.text = "¡EL PERSONAJE HA MUERTO!\n\nRegresando al checkpoint...";
        }
    }

    public void HideGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    public void ShowVictory()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }
    }

    public void HideVictory()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }
    }

    // Button callbacks
    public void OnResumeClicked()
    {
        GameManager.Instance?.ResumeGame();
    }

    public void OnRestartClicked()
    {
        GameManager.Instance?.StartGame();
    }

    public void OnMainMenuClicked()
    {
        GameManager.Instance?.ReturnToMainMenu();
    }

    public void OnQuitClicked()
    {
        GameManager.Instance?.QuitGame();
    }
}
