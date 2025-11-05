using UnityEngine;

/// <summary>
/// Adds a visual trail effect to the ball
/// </summary>
[RequireComponent(typeof(TrailRenderer))]
public class BallTrail : MonoBehaviour
{
    [Header("Trail Settings")]
    [SerializeField] private Gradient trailGradient;
    [SerializeField] private float trailTime = 0.5f;
    [SerializeField] private float trailWidth = 0.2f;
    [SerializeField] private Material trailMaterial;

    private TrailRenderer trailRenderer;

    private void Awake()
    {
        trailRenderer = GetComponent<TrailRenderer>();
        SetupTrail();
    }

    private void SetupTrail()
    {
        if (trailRenderer != null)
        {
            trailRenderer.time = trailTime;
            trailRenderer.startWidth = trailWidth;
            trailRenderer.endWidth = 0f;

            if (trailGradient != null)
            {
                trailRenderer.colorGradient = trailGradient;
            }

            if (trailMaterial != null)
            {
                trailRenderer.material = trailMaterial;
            }
        }
    }
}