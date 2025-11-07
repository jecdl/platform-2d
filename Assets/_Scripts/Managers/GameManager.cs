using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Level Settings")]
    [SerializeField] private int totalLevels = 10;
    [SerializeField] private string[] levelSceneNames;

    [Header("Checkpoint System")]
    private int currentCheckpoint = 0; // Level to return to on death

    private int currentLevel = 1;
    private bool isPaused = false;

    public int CurrentLevel => currentLevel;
    public int TotalLevels => totalLevels;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Start background music
        AudioManager.Instance?.PlayMusic("LevelMusic");
    }

    public void StartGame()
    {
        currentLevel = 1;
        currentCheckpoint = 0;
        LoadLevel(1);
    }

    public void LoadLevel(int levelNumber)
    {
        currentLevel = levelNumber;

        // If we have specific scene names, use them
        if (levelSceneNames != null && levelNumber - 1 < levelSceneNames.Length && !string.IsNullOrEmpty(levelSceneNames[levelNumber - 1]))
        {
            SceneManager.LoadScene(levelSceneNames[levelNumber - 1]);
        }
        else
        {
            // Generic level loading
            SceneManager.LoadScene("Level" + levelNumber);
        }

        Time.timeScale = 1f;
        isPaused = false;
    }

    public void CompleteLevel()
    {
        currentLevel++;

        if (currentLevel > totalLevels)
        {
            // Game completed!
            Victory();
        }
        else
        {
            LoadLevel(currentLevel);
        }
    }

    public void BossDefeated()
    {
        // Set checkpoint to next level after boss
        currentCheckpoint = currentLevel + 1;

        // Wait a bit then go to next level
        StartCoroutine(LoadNextLevelAfterDelay(2f));
    }

    private IEnumerator LoadNextLevelAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        CompleteLevel();
    }

    public void GameOver()
    {
        // Return to checkpoint level (or level 1 if no checkpoint)
        int levelToLoad = currentCheckpoint > 0 ? currentCheckpoint : 1;

        StartCoroutine(GameOverSequence(levelToLoad));
    }

    private IEnumerator GameOverSequence(int levelToLoad)
    {
        yield return new WaitForSeconds(2f);

        // Show Game Over UI
        UIManager.Instance?.ShowGameOver();

        yield return new WaitForSeconds(3f);

        // Reset and load checkpoint level
        currentLevel = levelToLoad;
        LoadLevel(levelToLoad);
    }

    public void Victory()
    {
        UIManager.Instance?.ShowVictory();
        AudioManager.Instance?.PlaySFX("Victory");
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        UIManager.Instance?.ShowPauseMenu();
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        UIManager.Instance?.HidePauseMenu();
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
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
