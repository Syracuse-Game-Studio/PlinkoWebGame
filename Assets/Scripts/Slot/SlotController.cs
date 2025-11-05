using UnityEngine;
using TMPro;

/// <summary>
/// Enhanced slot controller with better visuals and feedback
/// </summary>
public class SlotController : MonoBehaviour
{
    [Header("Slot Settings")]
    [SerializeField] private float multiplier = 1f;
    [SerializeField] private Color slotColor = Color.white;

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI multiplierText;
    [SerializeField] private SpriteRenderer slotRenderer;

    [Header("Visual Feedback")]
    [SerializeField] private float flashDuration = 0.3f;
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private ParticleSystem landingParticles;

    private Color originalColor;
    private int ballsLanded = 0;

    private void Start()
    {
        originalColor = slotColor;
        UpdateVisuals();
    }

    public void SetMultiplier(float value)
    {
        multiplier = value;
        UpdateVisuals();
    }

    public void SetColor(Color color)
    {
        slotColor = color;
        originalColor = color;
        UpdateVisuals();
    }

    public float GetMultiplier()
    {
        return multiplier;
    }

    private void UpdateVisuals()
    {
        if (multiplierText != null)
        {
            multiplierText.text = multiplier.ToString("F1") + "x";

            // Change text color based on multiplier value
            if (multiplier >= 10f)
                multiplierText.color = Color.yellow;
            else if (multiplier >= 5f)
                multiplierText.color = Color.green;
            else if (multiplier < 1f)
                multiplierText.color = Color.red;
            else
                multiplierText.color = Color.white;
        }

        if (slotRenderer != null)
        {
            slotRenderer.color = slotColor;
        }
    }

    public void OnBallLanded(BallController ball)
    {
        ballsLanded++;

        // Notify game manager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnBallLandedInSlot(multiplier);
        }

        // Visual feedback
        StartCoroutine(FlashSlot());

        // Particle effect
        if (landingParticles != null)
        {
            landingParticles.Play();
        }

        Debug.Log($"Ball landed in slot with {multiplier}x multiplier! Total balls: {ballsLanded}");
    }

    private System.Collections.IEnumerator FlashSlot()
    {
        if (slotRenderer != null)
        {
            slotRenderer.color = flashColor;

            float elapsed = 0f;
            while (elapsed < flashDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / flashDuration;
                slotRenderer.color = Color.Lerp(flashColor, originalColor, t);
                yield return null;
            }

            slotRenderer.color = originalColor;
        }
    }

    private void OnValidate()
    {
        UpdateVisuals();
    }
}