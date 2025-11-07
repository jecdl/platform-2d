using UnityEngine;

/// <summary>
/// Helper script for debugging - Press keys to test functionality
/// Attach to any GameObject in the scene
/// </summary>
public class DebugHelper : MonoBehaviour
{
    [Header("Debug Keys")]
    [SerializeField] private bool enableDebug = true;

    [Header("Info")]
    [SerializeField] private bool showOnScreenInfo = true;

    private void Update()
    {
        if (!enableDebug) return;

        // God mode (invincibility)
        if (Input.GetKeyDown(KeyCode.G))
        {
            ToggleGodMode();
        }

        // Skip to next level
        if (Input.GetKeyDown(KeyCode.N))
        {
            GameManager.Instance?.CompleteLevel();
            Debug.Log("Skipping to next level");
        }

        // Restart current level
        if (Input.GetKeyDown(KeyCode.R))
        {
            GameManager.Instance?.LoadLevel(GameManager.Instance.CurrentLevel);
            Debug.Log("Restarting level");
        }

        // Add 1000 score
        if (Input.GetKeyDown(KeyCode.P))
        {
            ScoreManager.Instance?.AddScore(1000);
            Debug.Log("Added 1000 points");
        }

        // Kill all enemies
        if (Input.GetKeyDown(KeyCode.K))
        {
            KillAllEnemies();
        }

        // Heal player
        if (Input.GetKeyDown(KeyCode.H))
        {
            PlayerHealth.Instance?.Heal(1);
            Debug.Log("Healed player");
        }

        // Toggle time scale
        if (Input.GetKeyDown(KeyCode.T))
        {
            Time.timeScale = Time.timeScale == 1f ? 0.5f : 1f;
            Debug.Log($"Time scale: {Time.timeScale}");
        }
    }

    private void ToggleGodMode()
    {
        if (PlayerHealth.Instance != null)
        {
            // This is a simple example - you might need to add a proper god mode variable
            Debug.Log("God mode toggled (implement full functionality in PlayerHealth)");
        }
    }

    private void KillAllEnemies()
    {
        EnemyBase[] enemies = FindObjectsOfType<EnemyBase>();
        foreach (var enemy in enemies)
        {
            enemy.TakeDamage(999);
        }

        BossEnemy[] bosses = FindObjectsOfType<BossEnemy>();
        foreach (var boss in bosses)
        {
            boss.TakeDamage(999);
        }

        Debug.Log($"Killed {enemies.Length} enemies and {bosses.Length} bosses");
    }

    private void OnGUI()
    {
        if (!enableDebug || !showOnScreenInfo) return;

        GUIStyle style = new GUIStyle();
        style.normal.textColor = Color.white;
        style.fontSize = 14;

        int y = 10;
        int lineHeight = 20;

        GUI.Label(new Rect(10, y, 400, lineHeight), "=== DEBUG CONTROLS ===", style);
        y += lineHeight;

        GUI.Label(new Rect(10, y, 400, lineHeight), "G - God Mode (Toggle)", style);
        y += lineHeight;

        GUI.Label(new Rect(10, y, 400, lineHeight), "N - Skip to Next Level", style);
        y += lineHeight;

        GUI.Label(new Rect(10, y, 400, lineHeight), "R - Restart Level", style);
        y += lineHeight;

        GUI.Label(new Rect(10, y, 400, lineHeight), "P - Add 1000 Points", style);
        y += lineHeight;

        GUI.Label(new Rect(10, y, 400, lineHeight), "K - Kill All Enemies", style);
        y += lineHeight;

        GUI.Label(new Rect(10, y, 400, lineHeight), "H - Heal Player", style);
        y += lineHeight;

        GUI.Label(new Rect(10, y, 400, lineHeight), "T - Toggle Time Scale", style);
        y += lineHeight + 10;

        // Show current stats
        if (GameManager.Instance != null)
        {
            GUI.Label(new Rect(10, y, 400, lineHeight), $"Level: {GameManager.Instance.CurrentLevel}/{GameManager.Instance.TotalLevels}", style);
            y += lineHeight;
        }

        if (ScoreManager.Instance != null)
        {
            GUI.Label(new Rect(10, y, 400, lineHeight), $"Score: {ScoreManager.Instance.GetCurrentScore()}", style);
            y += lineHeight;
        }

        if (PlayerHealth.Instance != null)
        {
            GUI.Label(new Rect(10, y, 400, lineHeight), $"Health: {PlayerHealth.Instance.GetCurrentHealth()}/{PlayerHealth.Instance.GetMaxHealth()}", style);
            y += lineHeight;
        }

        GUI.Label(new Rect(10, y, 400, lineHeight), $"Time Scale: {Time.timeScale:F1}x", style);
        y += lineHeight;

        GUI.Label(new Rect(10, y, 400, lineHeight), $"FPS: {(int)(1f / Time.unscaledDeltaTime)}", style);
    }
}
