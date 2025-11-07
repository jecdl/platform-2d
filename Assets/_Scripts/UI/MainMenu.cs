using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Menu Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject creditsPanel;

    [Header("Audio")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button quitButton;

    private void Start()
    {
        // Show main panel
        if (mainPanel != null)
            mainPanel.SetActive(true);

        if (creditsPanel != null)
            creditsPanel.SetActive(false);

        // Play menu music
        AudioManager.Instance?.PlayMusic("MenuMusic");
    }

    public void OnPlayClicked()
    {
        AudioManager.Instance?.PlaySFX("ButtonClick");
        GameManager.Instance?.StartGame();
    }

    public void OnCreditsClicked()
    {
        AudioManager.Instance?.PlaySFX("ButtonClick");

        if (mainPanel != null)
            mainPanel.SetActive(false);

        if (creditsPanel != null)
            creditsPanel.SetActive(true);
    }

    public void OnBackClicked()
    {
        AudioManager.Instance?.PlaySFX("ButtonClick");

        if (mainPanel != null)
            mainPanel.SetActive(true);

        if (creditsPanel != null)
            creditsPanel.SetActive(false);
    }

    public void OnQuitClicked()
    {
        AudioManager.Instance?.PlaySFX("ButtonClick");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
