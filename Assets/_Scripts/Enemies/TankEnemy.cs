using UnityEngine;

// Tank enemy - slow but lots of health
public class TankEnemy : EnemyBase
{
    protected override void Awake()
    {
        base.Awake();

        // Override with slower speed but more health
        moveSpeed = 1f;
        health = 5;
        scoreValue = 200;
    }
}
