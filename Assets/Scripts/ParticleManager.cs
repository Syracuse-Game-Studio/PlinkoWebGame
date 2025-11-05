using UnityEngine;

/// <summary>
/// Manages particle effects for the Plinko game
/// </summary>
public class ParticleManager : MonoBehaviour
{
    public static ParticleManager Instance { get; private set; }

    [Header("Particle Prefabs")]
    [SerializeField] private ParticleSystem ballSpawnParticles;
    [SerializeField] private ParticleSystem pegHitParticles;
    [SerializeField] private ParticleSystem slotLandParticles;
    [SerializeField] private ParticleSystem bigWinParticles;

    [Header("Settings")]
    [SerializeField] private bool enableParticles = true;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayBallSpawnEffect(Vector3 position)
    {
        if (enableParticles && ballSpawnParticles != null)
        {
            PlayParticleAt(ballSpawnParticles, position);
        }
    }

    public void PlayPegHitEffect(Vector3 position, Color color)
    {
        if (enableParticles && pegHitParticles != null)
        {
            ParticleSystem particles = PlayParticleAt(pegHitParticles, position);

            if (particles != null)
            {
                var main = particles.main;
                main.startColor = color;
            }
        }
    }

    public void PlaySlotLandEffect(Vector3 position, Color color)
    {
        if (enableParticles && slotLandParticles != null)
        {
            ParticleSystem particles = PlayParticleAt(slotLandParticles, position);

            if (particles != null)
            {
                var main = particles.main;
                main.startColor = color;
            }
        }
    }

    public void PlayBigWinEffect(Vector3 position)
    {
        if (enableParticles && bigWinParticles != null)
        {
            PlayParticleAt(bigWinParticles, position);
        }
    }

    private ParticleSystem PlayParticleAt(ParticleSystem prefab, Vector3 position)
    {
        ParticleSystem particles = Instantiate(prefab, position, Quaternion.identity);
        particles.Play();
        Destroy(particles.gameObject, particles.main.duration + particles.main.startLifetime.constantMax);
        return particles;
    }

    public void SetParticlesEnabled(bool enabled)
    {
        enableParticles = enabled;
    }
}