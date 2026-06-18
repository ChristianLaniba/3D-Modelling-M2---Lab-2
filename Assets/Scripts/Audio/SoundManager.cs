using UnityEngine;
using System.Collections.Generic;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    
    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    
    [Header("Volume Settings")]
    [Range(0f, 1f)] public float masterVolume = 1f;
    [Range(0f, 1f)] public float musicVolume = 0.5f;
    [Range(0f, 1f)] public float sfxVolume = 0.8f;
    
    [Header("3D Audio Sources")]
    private List<AudioSource> registered3DSources = new List<AudioSource>();
    
    void Awake()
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
    
    void SetupAudioSources()
    {
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
        }
        
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
        }
        
        UpdateAllVolumes();
    }
    
    void Update()
    {
        UpdateAllVolumes();
    }
    
    void UpdateAllVolumes()
    {
        if (musicSource != null)
            musicSource.volume = musicVolume * masterVolume;
        
        if (sfxSource != null)
            sfxSource.volume = sfxVolume * masterVolume;
        
        foreach (AudioSource source in registered3DSources)
        {
            if (source != null)
                source.volume = sfxVolume * masterVolume;
        }
    }
    
    // ===== 2D SOUNDS (UI, global effects) =====
    
    public void PlaySound(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
    
    public void PlayRandomizedSound(AudioClip clip, float pitchMin = 0.9f, float pitchMax = 1.1f)
    {
        if (clip != null && sfxSource != null)
        {
            float originalPitch = sfxSource.pitch;
            sfxSource.pitch = Random.Range(pitchMin, pitchMax);
            sfxSource.PlayOneShot(clip);
            sfxSource.pitch = originalPitch;
        }
    }
    
    // ===== 3D SOUNDS (positional audio) =====
    
    public void Play3DSound(AudioClip clip, Vector3 position, float volume = 1f, float pitchMin = 0.9f, float pitchMax = 1.1f)
    {
        if (clip != null)
        {
            float finalVolume = volume * sfxVolume * masterVolume;
            float pitch = Random.Range(pitchMin, pitchMax);
            AudioSource.PlayClipAtPoint(clip, position, finalVolume);
        }
    }
    
    // ===== 3D SOURCE REGISTRATION =====
    
    public void Register3DSource(AudioSource source)
    {
        if (source != null && !registered3DSources.Contains(source))
        {
            registered3DSources.Add(source);
            source.volume = sfxVolume * masterVolume;
        }
    }
    
    public void Unregister3DSource(AudioSource source)
    {
        if (registered3DSources.Contains(source))
            registered3DSources.Remove(source);
    }
    
    // ===== MUSIC =====
    
    public void PlayMusic(AudioClip music)
    {
        if (music != null && musicSource != null)
        {
            musicSource.clip = music;
            musicSource.Play();
        }
    }
    
    public void StopMusic()
    {
        if (musicSource != null)
            musicSource.Stop();
    }
    
    // ===== VOLUME CONTROLS FOR SETTINGS MENU =====
    
    public void SetMasterVolume(float value)
    {
        masterVolume = Mathf.Clamp01(value);
        UpdateAllVolumes();
    }
    
    public void SetMusicVolume(float value)
    {
        musicVolume = Mathf.Clamp01(value);
        UpdateAllVolumes();
    }
    
    public void SetSFXVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);
        UpdateAllVolumes();
    }
    
    public float GetMasterVolume() => masterVolume;
    public float GetMusicVolume() => musicVolume;
    public float GetSFXVolume() => sfxVolume;
}