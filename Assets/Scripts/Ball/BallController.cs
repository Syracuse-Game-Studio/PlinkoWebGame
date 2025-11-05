using UnityEngine;

/// <summary>
/// Controls the behavior of the Plinko ball
/// </summary>
public class BallController : MonoBehaviour
{
    [Header("Ball Settings")]
    [SerializeField] private float ballLifetime = 10f;
    [SerializeField] private PhysicsMaterial2D ballPhysicsMaterial;

    private Rigidbody2D rb;
    private bool hasLanded = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Auto-destroy after lifetime to prevent clutter
        Destroy(gameObject, ballLifetime);
    }

    private void Start()
    {
        // Apply slight random horizontal velocity for variation
        float randomForce = Random.Range(-0.5f, 0.5f);
        rb.AddForce(Vector2.right * randomForce, ForceMode2D.Impulse);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Slot") && !hasLanded)
        {
            hasLanded = true;
            SlotController slot = collision.GetComponent<SlotController>();
            if (slot != null)
            {
                slot.OnBallLanded(this);
            }

            // Destroy ball after landing
            Destroy(gameObject, 1f);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Peg"))
        {
            // Optional: Add sound effect or visual feedback here
        }
    }
}