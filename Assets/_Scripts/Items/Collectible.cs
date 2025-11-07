using UnityEngine;

public class Collectible : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int scoreValue = 50;
    [SerializeField] private CollectibleType type = CollectibleType.Coin;

    [Header("Effects")]
    [SerializeField] private GameObject collectEffect;
    [SerializeField] private float rotationSpeed = 100f;

    public enum CollectibleType
    {
        Coin,
        Gem,
        PowerUp,
        Health
    }

    private void Update()
    {
        // Rotate collectible
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Collect(collision.gameObject);
        }
    }

    private void Collect(GameObject player)
    {
        // Add score
        ScoreManager.Instance?.AddScore(scoreValue);

        // Apply effect based on type
        switch (type)
        {
            case CollectibleType.Health:
                PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
                playerHealth?.Heal(1);
                break;
        }

        // Play sound
        AudioManager.Instance?.PlaySFX("Collect");

        // Spawn effect
        if (collectEffect != null)
        {
            Instantiate(collectEffect, transform.position, Quaternion.identity);
        }

        // Destroy collectible
        Destroy(gameObject);
    }
}
