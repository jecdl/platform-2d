using UnityEngine;

// Fast enemy with less health
public class SpeedyEnemy : EnemyBase
{
    protected override void Awake()
    {
        base.Awake();

        // Override with faster speed
        moveSpeed = 5f;
        health = 1;
    }
}
