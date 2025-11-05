using UnityEngine;

/// <summary>
/// Optimizations specifically for WebGL builds
/// </summary>
public class WebOptimizer : MonoBehaviour
{
    [Header("Performance Settings")]
    [SerializeField] private int targetFrameRate = 60;
    [SerializeField] private bool useFixedDeltaTime = true;
    [SerializeField] private float fixedDeltaTime = 0.02f;

    [Header("Quality Settings")]
    [SerializeField] private bool optimizeForWebGL = true;
    [SerializeField] private int pixelLightCount = 1;
    [SerializeField] private ShadowQuality shadowQuality = ShadowQuality.Disable;
    [SerializeField] private AnisotropicFiltering anisotropicFiltering = AnisotropicFiltering.Disable;

    [Header("Memory Management")]
    [SerializeField] private bool enableObjectPooling = true;
    [SerializeField] private int maxActiveBalls = 10;

    private void Awake()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        ApplyWebOptimizations();
#endif
    }

    private void ApplyWebOptimizations()
    {
        // Frame rate
        Application.targetFrameRate = targetFrameRate;

        if (useFixedDeltaTime)
        {
            Time.fixedDeltaTime = fixedDeltaTime;
        }

        if (optimizeForWebGL)
        {
            // Quality settings
            QualitySettings.pixelLightCount = pixelLightCount;
            QualitySettings.shadows = shadowQuality;
            QualitySettings.anisotropicFiltering = anisotropicFiltering;
            QualitySettings.vSyncCount = 0;

            // Disable unnecessary features
            QualitySettings.softParticles = false;
            QualitySettings.realtimeReflectionProbes = false;
        }

        Debug.Log("Web optimizations applied");
    }

    private void Update()
    {
        // Memory management - limit active balls
        if (enableObjectPooling)
        {
            GameObject[] balls = GameObject.FindGameObjectsWithTag("Ball");

            if (balls.Length > maxActiveBalls)
            {
                // Destroy oldest balls
                for (int i = 0; i < balls.Length - maxActiveBalls; i++)
                {
                    if (balls[i] != null)
                    {
                        Destroy(balls[i]);
                    }
                }
            }
        }
    }
}