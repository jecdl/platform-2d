using UnityEngine;

// Enemy that charges at the player when detected
public class ChargerEnemy : EnemyBase
{
    [Header("Charge Settings")]
    [SerializeField] private float detectionRange = 6f;
    [SerializeField] private float chargeSpeed = 8f;
    [SerializeField] private float chargeDuration = 1.5f;
    [SerializeField] private float chargeCooldown = 2f;

    private bool isCharging = false;
    private float chargeTimer;
    private float cooldownTimer;
    private Transform player;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    protected override void Update()
    {
        base.Update();

        if (isDead || player == null) return;

        if (isCharging)
        {
            chargeTimer -= Time.deltaTime;
            if (chargeTimer <= 0)
            {
                isCharging = false;
                cooldownTimer = chargeCooldown;
                patrolEnabled = true;
            }
        }
        else
        {
            cooldownTimer -= Time.deltaTime;

            float distanceToPlayer = Vector2.Distance(transform.position, player.position);

            if (distanceToPlayer <= detectionRange && cooldownTimer <= 0)
            {
                StartCharge();
            }
        }
    }

    protected override void FixedUpdate()
    {
        if (isDead) return;

        if (isCharging)
        {
            rb.linearVelocity = new Vector2(facingRight ? chargeSpeed : -chargeSpeed, rb.linearVelocity.y);

            // Check for wall
            bool hitWall = Physics2D.OverlapCircle(wallCheck.position, checkRadius, groundLayer);
            if (hitWall)
            {
                isCharging = false;
                patrolEnabled = true;
                Flip();
            }
        }
        else
        {
            base.FixedUpdate();
        }
    }

    private void StartCharge()
    {
        isCharging = true;
        chargeTimer = chargeDuration;
        patrolEnabled = false;

        // Face player
        bool playerOnRight = player.position.x > transform.position.x;
        if (playerOnRight != facingRight)
        {
            Flip();
        }

        AudioManager.Instance?.PlaySFX("EnemyCharge");
    }
}
