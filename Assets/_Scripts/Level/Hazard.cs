using UnityEngine;

public class Hazard : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int damage = 1;
    [SerializeField] private bool instantKill = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerController player = collision.GetComponent<PlayerController>();

            if (player != null)
            {
                if (instantKill)
                {
                    player.Die();
                }
                else
                {
                    player.TakeDamage();
                }
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController player = collision.gameObject.GetComponent<PlayerController>();

            if (player != null)
            {
                if (instantKill)
                {
                    player.Die();
                }
                else
                {
                    player.TakeDamage();
                }
            }
        }
    }
}
