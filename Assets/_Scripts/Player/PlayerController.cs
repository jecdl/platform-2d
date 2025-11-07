using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float jumpForce = 15f;
    [SerializeField] private float doubleJumpForce = 12f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Enemy Bounce")]
    [SerializeField] private float enemyBounceForce = 10f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private float moveInput;
    private bool isGrounded;
    private bool canDoubleJump;
    private bool isDead = false;

    // Animation parameters
    private static readonly int Speed = Animator.StringToHash("Speed");
    private static readonly int IsGrounded = Animator.StringToHash("IsGrounded");
    private static readonly int Jump = Animator.StringToHash("Jump");
    private static readonly int Death = Animator.StringToHash("Death");
    private static readonly int Hurt = Animator.StringToHash("Hurt");

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (isDead) return;

        CheckGroundStatus();
        UpdateAnimations();
    }

    private void FixedUpdate()
    {
        if (isDead) return;

        Move();
    }

    private void Move()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        // Flip sprite based on direction
        if (moveInput > 0)
            spriteRenderer.flipX = false;
        else if (moveInput < 0)
            spriteRenderer.flipX = true;
    }

    private void CheckGroundStatus()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (isGrounded)
        {
            canDoubleJump = true;
        }
    }

    private void UpdateAnimations()
    {
        animator.SetFloat(Speed, Mathf.Abs(moveInput));
        animator.SetBool(IsGrounded, isGrounded);
    }

    // Input System callbacks
    public void OnMove(InputAction.CallbackContext context)
    {
        if (isDead) return;
        moveInput = context.ReadValue<Vector2>().x;
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (isDead) return;

        if (context.performed)
        {
            if (isGrounded)
            {
                // Normal jump
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                animator.SetTrigger(Jump);
                AudioManager.Instance?.PlaySFX("Jump");
            }
            else if (canDoubleJump)
            {
                // Double jump
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, doubleJumpForce);
                canDoubleJump = false;
                animator.SetTrigger(Jump);
                AudioManager.Instance?.PlaySFX("Jump");
            }
        }
    }

    public void BounceOffEnemy()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, enemyBounceForce);
        AudioManager.Instance?.PlaySFX("EnemyKill");
    }

    public void TakeDamage()
    {
        if (isDead) return;

        animator.SetTrigger(Hurt);
        AudioManager.Instance?.PlaySFX("Hurt");
        PlayerHealth.Instance?.TakeDamage(1);
    }

    public void Die()
    {
        if (isDead) return;

        isDead = true;
        animator.SetTrigger(Death);
        rb.linearVelocity = Vector2.zero;
        rb.isKinematic = true;
        AudioManager.Instance?.PlaySFX("Death");

        // Trigger game over after animation
        Invoke(nameof(TriggerGameOver), 1.5f);
    }

    private void TriggerGameOver()
    {
        GameManager.Instance?.GameOver();
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
