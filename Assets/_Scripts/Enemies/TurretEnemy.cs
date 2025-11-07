using UnityEngine;

// Stationary enemy that rotates and shoots in multiple directions
public class TurretEnemy : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private int health = 3;
    [SerializeField] private int scoreValue = 150;

    [Header("Shooting")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform[] firePoints;
    [SerializeField] private float shootInterval = 2f;
    [SerializeField] private float projectileSpeed = 6f;

    [Header("Stomp Check")]
    [SerializeField] private Transform stompCheck;
    [SerializeField] private float stompCheckRadius = 0.3f;
    [SerializeField] private LayerMask playerLayer;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private float shootTimer;
    private bool isDead = false;

    private static readonly int Attack = Animator.StringToHash("Attack");
    private static readonly int Death = Animator.StringToHash("Death");

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        shootTimer = shootInterval;
    }

    private void Update()
    {
        if (isDead) return;

        CheckStompedByPlayer();

        shootTimer -= Time.deltaTime;

        if (shootTimer <= 0)
        {
            Shoot();
            shootTimer = shootInterval;
        }
    }

    private void Shoot()
    {
        if (projectilePrefab == null || firePoints == null || firePoints.Length == 0) return;

        animator?.SetTrigger(Attack);
        AudioManager.Instance?.PlaySFX("EnemyShoot");

        // Shoot from all fire points
        foreach (Transform firePoint in firePoints)
        {
            if (firePoint == null) continue;

            GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
            Rigidbody2D projRb = projectile.GetComponent<Rigidbody2D>();

            if (projRb != null)
            {
                Vector2 direction = (firePoint.position - transform.position).normalized;
                projRb.linearVelocity = direction * projectileSpeed;
            }
        }
    }

    private void CheckStompedByPlayer()
    {
        if (stompCheck == null) return;

        Collider2D player = Physics2D.OverlapCircle(stompCheck.position, stompCheckRadius, playerLayer);

        if (player != null)
        {
            PlayerController playerController = player.GetComponent<PlayerController>();
            if (playerController != null)
            {
                playerController.BounceOffEnemy();
                TakeDamage(1);
            }
        }
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead) return;

        health -= damageAmount;

        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead) return;

        isDead = true;

        ScoreManager.Instance?.AddScore(scoreValue);

        animator?.SetTrigger(Death);
        GetComponent<Collider2D>().enabled = false;

        AudioManager.Instance?.PlaySFX("EnemyDeath");

        Destroy(gameObject, 1f);
    }

    private void OnDrawGizmosSelected()
    {
        if (stompCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(stompCheck.position, stompCheckRadius);
        }
    }
}
