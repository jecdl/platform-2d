using UnityEngine;
using System.Collections;

public class BossEnemy : MonoBehaviour
{
    [Header("Boss Stats")]
    [SerializeField] private int maxHealth = 10;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private int damage = 1;

    [Header("Attack Patterns")]
    [SerializeField] private float attackCooldown = 3f;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform[] firePoints;
    [SerializeField] private float projectileSpeed = 5f;

    [Header("Charge Attack")]
    [SerializeField] private float chargeSpeed = 10f;
    [SerializeField] private float chargeDuration = 2f;
    [SerializeField] private float chargeWarningTime = 1f;

    [Header("Detection")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private float checkRadius = 0.3f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Stomp Check")]
    [SerializeField] private Transform stompCheck;
    [SerializeField] private float stompCheckRadius = 0.5f;
    [SerializeField] private LayerMask playerLayer;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private int currentHealth;
    private bool isDead = false;
    private bool isCharging = false;
    private bool facingRight = true;
    private float lastAttackTime;

    private Transform player;

    // Animation hashes
    private static readonly int Speed = Animator.StringToHash("Speed");
    private static readonly int Attack = Animator.StringToHash("Attack");
    private static readonly int Death = Animator.StringToHash("Death");
    private static readonly int Hurt = Animator.StringToHash("Hurt");

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        currentHealth = maxHealth;
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        // Start boss music
        AudioManager.Instance?.PlayMusic("BossMusic");
    }

    private void Update()
    {
        if (isDead || isCharging) return;

        CheckStompedByPlayer();

        // Attack pattern
        if (Time.time > lastAttackTime + attackCooldown)
        {
            ChooseAttackPattern();
            lastAttackTime = Time.time;
        }
    }

    private void FixedUpdate()
    {
        if (isDead || isCharging) return;

        MoveTowardsPlayer();
    }

    private void MoveTowardsPlayer()
    {
        if (player == null) return;

        float direction = player.position.x > transform.position.x ? 1 : -1;
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);

        // Update facing direction
        if ((direction > 0 && !facingRight) || (direction < 0 && facingRight))
        {
            Flip();
        }

        // Check for walls
        bool hitWall = Physics2D.OverlapCircle(wallCheck.position, checkRadius, groundLayer);
        if (hitWall)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }

        animator?.SetFloat(Speed, Mathf.Abs(rb.linearVelocity.x));
    }

    private void ChooseAttackPattern()
    {
        int pattern = Random.Range(0, 3);

        switch (pattern)
        {
            case 0:
                StartCoroutine(ProjectileAttack());
                break;
            case 1:
                StartCoroutine(ChargeAttack());
                break;
            case 2:
                StartCoroutine(TripleProjectileAttack());
                break;
        }
    }

    private IEnumerator ProjectileAttack()
    {
        animator?.SetTrigger(Attack);
        AudioManager.Instance?.PlaySFX("BossAttack");

        yield return new WaitForSeconds(0.3f);

        if (firePoints.Length > 0 && projectilePrefab != null)
        {
            Transform firePoint = firePoints[Random.Range(0, firePoints.Length)];
            GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

            Rigidbody2D projRb = projectile.GetComponent<Rigidbody2D>();
            if (projRb != null)
            {
                Vector2 direction = (player.position - firePoint.position).normalized;
                projRb.linearVelocity = direction * projectileSpeed;
            }
        }
    }

    private IEnumerator TripleProjectileAttack()
    {
        animator?.SetTrigger(Attack);
        AudioManager.Instance?.PlaySFX("BossAttack");

        yield return new WaitForSeconds(0.3f);

        if (projectilePrefab != null && firePoints.Length > 0)
        {
            for (int i = 0; i < 3; i++)
            {
                Transform firePoint = firePoints[Random.Range(0, firePoints.Length)];
                GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

                Rigidbody2D projRb = projectile.GetComponent<Rigidbody2D>();
                if (projRb != null)
                {
                    Vector2 direction = (player.position - firePoint.position).normalized;
                    projRb.linearVelocity = direction * projectileSpeed;
                }

                yield return new WaitForSeconds(0.2f);
            }
        }
    }

    private IEnumerator ChargeAttack()
    {
        isCharging = true;

        // Warning phase
        AudioManager.Instance?.PlaySFX("BossCharge");
        yield return new WaitForSeconds(chargeWarningTime);

        // Charge!
        float chargeDirection = facingRight ? 1 : -1;
        float chargeTime = 0;

        while (chargeTime < chargeDuration)
        {
            rb.linearVelocity = new Vector2(chargeDirection * chargeSpeed, rb.linearVelocity.y);

            bool hitWall = Physics2D.OverlapCircle(wallCheck.position, checkRadius, groundLayer);
            if (hitWall)
            {
                Flip();
                chargeDirection *= -1;
            }

            chargeTime += Time.deltaTime;
            yield return null;
        }

        rb.linearVelocity = Vector2.zero;
        isCharging = false;
    }

    private void Flip()
    {
        facingRight = !facingRight;
        spriteRenderer.flipX = !spriteRenderer.flipX;
    }

    private void CheckStompedByPlayer()
    {
        if (stompCheck == null) return;

        Collider2D playerCollider = Physics2D.OverlapCircle(stompCheck.position, stompCheckRadius, playerLayer);

        if (playerCollider != null)
        {
            PlayerController playerController = playerCollider.GetComponent<PlayerController>();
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

        currentHealth -= damageAmount;
        animator?.SetTrigger(Hurt);
        AudioManager.Instance?.PlaySFX("BossHurt");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead) return;

        isDead = true;

        animator?.SetTrigger(Death);
        rb.linearVelocity = Vector2.zero;
        rb.isKinematic = true;
        GetComponent<Collider2D>().enabled = false;

        AudioManager.Instance?.PlaySFX("BossDefeat");
        AudioManager.Instance?.PlayMusic("LevelMusic");

        ScoreManager.Instance?.AddScore(1000);

        // Activate checkpoint and proceed
        GameManager.Instance?.BossDefeated();

        Destroy(gameObject, 2f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController player = collision.gameObject.GetComponent<PlayerController>();
            if (player != null && collision.contacts[0].normal.y < 0.5f)
            {
                player.TakeDamage();
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (stompCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(stompCheck.position, stompCheckRadius);
        }

        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
        }

        if (wallCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(wallCheck.position, checkRadius);
        }
    }
}
