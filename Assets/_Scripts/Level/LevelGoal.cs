using UnityEngine;

public class LevelGoal : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private bool isBossLevel = false;

    [Header("Visual")]
    [SerializeField] private GameObject completionEffect;

    private bool isActivated = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isActivated) return;

        if (collision.CompareTag("Player"))
        {
            CompleteLevel();
        }
    }

    private void CompleteLevel()
    {
        isActivated = true;

        // Play sound
        AudioManager.Instance?.PlaySFX("LevelComplete");

        // Spawn effect
        if (completionEffect != null)
        {
            Instantiate(completionEffect, transform.position, Quaternion.identity);
        }

        // Complete level
        GameManager.Instance?.CompleteLevel();
    }
}
