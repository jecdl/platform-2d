using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] protected int health = 2;
    [SerializeField] protected float moveSpeed = 2f;
    [SerializeField] protected int damage = 1;
    [SerializeField] protected int scoreValue = 100;

    [Header("Patrol")]
    [SerializeField] protected float patrolDistance = 5f;
    [SerializeField] protected bool patrolEnabled = true;

    [Header("Detection")]
    [SerializeField] protected Transform groundCheck;
    [SerializeField] protected Transform wallCheck;
    [SerializeField] protected float checkRadius = 0.2f;
    [SerializeField] protected LayerMask groundLayer;

    [Header("Stomp Detection")]
    [SerializeField] protected Transform stompCheck;
    [SerializeField] protected float stompCheckRadius = 0.3f;
    [SerializeField] protected LayerMask playerLayer;

    protected Rigidbody2D rb;
    protected Animator animator;
    protected SpriteRenderer spriteRenderer;
    protected bool facingRight = true;
    protected Vector3 startPosition;
    protected bool isDead = false;

    // Animation hashes
    protected static readonly int Speed = Animator.StringToHash("Speed");
    protected static readonly int Death = Animator.StringToHash("Death");
    protected static readonly int Hurt = Animator.StringToHash("Hurt");

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        startPosition = transform.position;
    }

    protected virtual void Update()
    {
        if (isDead) return;

        CheckStompedByPlayer();
    }

    protected virtual void FixedUpdate()
    {
        if (isDead) return;

        if (patrolEnabled)
        {
            Patrol();
        }
    }

    protected virtual void Patrol()
    {
        // Move enemy
        rb.linearVelocity = new Vector2(facingRight ? moveSpeed : -moveSpeed, rb.linearVelocity.y);

        // Check for wall or edge
        bool hitWall = Physics2D.OverlapCircle(wallCheck.position, checkRadius, groundLayer);
        bool atEdge = !Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);

        if (hitWall || atEdge)
        {
            Flip();
        }

        // Update animation
        if (animator != null)
        {
            animator.SetFloat(Speed, Mathf.Abs(rb.linearVelocity.x));
        }
    }

    protected virtual void Flip()
    {
        facingRight = !facingRight;
        spriteRenderer.flipX = !spriteRenderer.flipX;
    }

    protected virtual void CheckStompedByPlayer()
    {
        if (stompCheck == null) return;

        Collider2D player = Physics2D.OverlapCircle(stompCheck.position, stompCheckRadius, playerLayer);

        if (player != null)
        {
            PlayerController playerController = player.GetComponent<PlayerController>();
            if (playerController != null)
            {
                // Player stomped on enemy
                playerController.BounceOffEnemy();
                TakeDamage(1);
            }
        }
    }

    public virtual void TakeDamage(int damageAmount)
    {
        if (isDead) return;

        health -= damageAmount;

        if (health <= 0)
        {
            Die();
        }
        else
        {
            if (animator != null)
            {
                animator.SetTrigger(Hurt);
            }
        }
    }

    protected virtual void Die()
    {
        if (isDead) return;

        isDead = true;

        // Add score
        ScoreManager.Instance?.AddScore(scoreValue);

        // Play death animation
        if (animator != null)
        {
            animator.SetTrigger(Death);
        }

        // Disable components
        rb.linearVelocity = Vector2.zero;
        rb.isKinematic = true;
        GetComponent<Collider2D>().enabled = false;

        // Play sound
        AudioManager.Instance?.PlaySFX("EnemyDeath");

        // Destroy after animation
        Destroy(gameObject, 1f);
    }

    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            // Check if player is above enemy (stomp check handles this)
            // If not, damage the player
            PlayerController player = collision.gameObject.GetComponent<PlayerController>();
            if (player != null && collision.contacts[0].normal.y < 0.5f)
            {
                player.TakeDamage();
            }
        }
    }

    protected virtual void OnDrawGizmosSelected()
    {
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

        if (stompCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(stompCheck.position, stompCheckRadius);
        }
    }
}
