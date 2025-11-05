using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages all audio for the Plinko game
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Music")]
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] private float musicVolume = 0.5f;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip ballDropSound;
    [SerializeField] private AudioClip pegHitSound;
    [SerializeField] private AudioClip slotLandSound;
    [SerializeField] private AudioClip winSound;
    [SerializeField] private AudioClip bigWinSound;
    [SerializeField] private AudioClip loseSound;
    [SerializeField] private AudioClip buttonClickSound;
    [SerializeField] private float sfxVolume = 0.7f;

    private bool sfxEnabled = true;
    private bool musicEnabled = true;
    private Queue<float> recentSoundTimes = new Queue<float>();
    private float soundCooldown = 0.05f; // Prevent sound spam

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        SetupAudioSources();
    }

    private void Start()
    {
        PlayMusic();
    }

    private void SetupAudioSources()
    {
        if (musicSource == null)
        {
            GameObject musicObj = new GameObject("MusicSource");
            musicObj.transform.SetParent(transform);
            musicSource = musicObj.AddComponent<AudioSource>();
        }

        if (sfxSource == null)
        {
            GameObject sfxObj = new GameObject("SFXSource");
            sfxObj.transform.SetParent(transform);
            sfxSource = sfxObj.AddComponent<AudioSource>();
        }

        musicSource.loop = true;
        musicSource.volume = musicVolume;
        sfxSource.volume = sfxVolume;
    }

    private void PlayMusic()
    {
        if (backgroundMusic != null && musicEnabled && musicSource != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
        }
    }

    public void PlayBallDrop()
    {
        PlaySFX(ballDropSound, 0.4f);
    }

    public void PlayPegHit()
    {
        if (CanPlaySound())
        {
            PlaySFX(pegHitSound, 0.2f);
        }
    }

    public void PlaySlotLand()
    {
        PlaySFX(slotLandSound, 0.6f);
    }

    public void PlayWin(float multiplier)
    {
        if (multiplier >= 10f)
        {
            PlaySFX(bigWinSound, 0.8f);
        }
        else if (multiplier >= 1f)
        {
            PlaySFX(winSound, 0.5f);
        }
        else
        {
            PlaySFX(loseSound, 0.3f);
        }
    }

    public void PlayButtonClick()
    {
        PlaySFX(buttonClickSound, 0.3f);
    }

    private void PlaySFX(AudioClip clip, float volumeMultiplier = 1f)
    {
        if (clip != null && sfxEnabled && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip, sfxVolume * volumeMultiplier);
        }
    }

    private bool CanPlaySound()
    {
        float currentTime = Time.time;

        // Remove old entries
        while (recentSoundTimes.Count > 0 && currentTime - recentSoundTimes.Peek() > soundCooldown)
        {
            recentSoundTimes.Dequeue();
        }

        // Check if we can play
        if (recentSoundTimes.Count < 3)
        {
            recentSoundTimes.Enqueue(currentTime);
            return true;
        }

        return false;
    }

    public void SetSFXEnabled(bool enabled)
    {
        sfxEnabled = enabled;
    }

    public void SetMusicEnabled(bool enabled)
    {
        musicEnabled = enabled;

        if (musicSource != null)
        {
            if (enabled && !musicSource.isPlaying)
            {
                PlayMusic();
            }
            else if (!enabled && musicSource.isPlaying)
            {
                musicSource.Stop();
            }
        }
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (musicSource != null)
        {
            musicSource.volume = musicVolume;
        }
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume;
        }
    }
}