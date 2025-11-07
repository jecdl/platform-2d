using UnityEngine;

public class FlyingEnemy : EnemyBase
{
    [Header("Flying Settings")]
    [SerializeField] private float verticalSpeed = 2f;
    [SerializeField] private float verticalRange = 3f;

    private float startY;
    private bool movingUp = true;

    protected override void Awake()
    {
        base.Awake();
        startY = transform.position.y;
    }

    protected override void FixedUpdate()
    {
        if (isDead) return;

        // Horizontal patrol
        rb.linearVelocity = new Vector2(facingRight ? moveSpeed : -moveSpeed, rb.linearVelocity.y);

        // Vertical movement
        float targetY = startY + (movingUp ? verticalRange : -verticalRange);

        if (Mathf.Abs(transform.position.y - targetY) < 0.1f)
        {
            movingUp = !movingUp;
        }

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, movingUp ? verticalSpeed : -verticalSpeed);

        // Check for wall
        bool hitWall = Physics2D.OverlapCircle(wallCheck.position, checkRadius, groundLayer);
        if (hitWall)
        {
            Flip();
        }
    }
}
