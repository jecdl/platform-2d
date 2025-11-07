using UnityEngine;

// Enemy that jumps periodically
public class JumperEnemy : EnemyBase
{
    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float jumpInterval = 2f;

    private float jumpTimer;
    private bool isGroundedEnemy;

    protected override void Awake()
    {
        base.Awake();
        jumpTimer = jumpInterval;
    }

    protected override void Update()
    {
        base.Update();

        if (isDead) return;

        // Check if grounded
        isGroundedEnemy = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);

        if (isGroundedEnemy)
        {
            jumpTimer -= Time.deltaTime;

            if (jumpTimer <= 0)
            {
                Jump();
                jumpTimer = jumpInterval;
            }
        }
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        animator?.SetTrigger("Jump");
    }
}
