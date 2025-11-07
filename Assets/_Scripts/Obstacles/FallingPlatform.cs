using UnityEngine;

public class FallingPlatform : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float fallDelay = 0.5f;
    [SerializeField] private float destroyDelay = 2f;

    private Rigidbody2D rb;
    private bool isFalling = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.isKinematic = true;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !isFalling)
        {
            Invoke(nameof(Fall), fallDelay);
        }
    }

    private void Fall()
    {
        isFalling = true;

        if (rb != null)
        {
            rb.isKinematic = false;
        }

        Destroy(gameObject, destroyDelay);
    }
}
