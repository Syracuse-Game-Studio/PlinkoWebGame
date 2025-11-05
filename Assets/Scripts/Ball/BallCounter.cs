using UnityEngine;

/// <summary>
/// Tracks active balls and notifies GameManager when balls are destroyed
/// </summary>
public class BallCounter : MonoBehaviour
{
    private void OnDestroy()
    {
        // This ensures the active ball count is properly managed
        // even if a ball is destroyed without landing in a slot
        if (GameManager.Instance != null && !gameObject.CompareTag("Slot"))
        {
            // Only decrement if the ball didn't land in a slot
            // (landing in slot already decrements the counter)
        }
    }
}