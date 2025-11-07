using UnityEngine;

// Enemy that shoots projectiles at intervals
public class ShooterEnemy : EnemyBase
{
    [Header("Shooting")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float shootInterval = 2f;
    [SerializeField] private float projectileSpeed = 5f;
    [SerializeField] private float detectionRange = 8f;

    private float shootTimer;
    private Transform player;

    protected override void Awake()
    {
        base.Awake();
        shootTimer = shootInterval;
    }

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    protected override void Update()
    {
        base.Update();

        if (isDead || player == null) return;

        // Check if player is in range
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRange)
        {
            shootTimer -= Time.deltaTime;

            if (shootTimer <= 0)
            {
                Shoot();
                shootTimer = shootInterval;
            }
        }
    }

    private void Shoot()
    {
        if (projectilePrefab == null || firePoint == null) return;

        animator?.SetTrigger("Attack");
        AudioManager.Instance?.PlaySFX("EnemyShoot");

        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        Rigidbody2D projRb = projectile.GetComponent<Rigidbody2D>();

        if (projRb != null)
        {
            Vector2 direction = (player.position - firePoint.position).normalized;
            projRb.linearVelocity = direction * projectileSpeed;
        }
    }
}
