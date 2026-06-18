using UnityEngine;
using System.Collections;

public class MusicPlayer : MonoBehaviour
{
    [Header("Music Settings")]
    public AudioClip defaultMusic;
    public AudioClip bossMusic;
    public float fadeSpeed = 0.5f;
    public float musicVolume = 0.5f;
    
    private AudioSource musicSource;
    private bool isFading = false;
    private AudioClip currentMusic;
    
    void Start()
    {
        // Create audio source for music
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.volume = musicVolume;
        musicSource.playOnAwake = false;
        
        // Play default music if assigned
        if (defaultMusic != null)
        {
            PlayMusic(defaultMusic);
        }
        else
        {
            Debug.LogWarning("No default music assigned to MusicPlayer!");
        }
    }
    
    public void PlayMusic(AudioClip music)
    {
        if (music == null) return;
        
        // Don't restart same music
        if (musicSource.clip == music && musicSource.isPlaying)
            return;
        
        musicSource.clip = music;
        musicSource.Play();
        currentMusic = music;
        Debug.Log("Playing music: " + music.name);
    }
    
    public void PlayMusicWithFade(AudioClip newMusic)
    {
        if (newMusic == null) return;
        
        // Don't fade to same music
        if (currentMusic == newMusic) return;
        
        StartCoroutine(FadeMusic(newMusic));
    }
    
    IEnumerator FadeMusic(AudioClip newMusic)
    {
        if (isFading) yield break;
        isFading = true;
        
        Debug.Log("Fading from " + (currentMusic != null ? currentMusic.name : "none") + " to " + newMusic.name);
        
        // Fade out current music
        float startVolume = musicSource.volume;
        float fadeTimer = 0;
        
        while (fadeTimer < fadeSpeed)
        {
            fadeTimer += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(startVolume, 0, fadeTimer / fadeSpeed);
            yield return null;
        }
        
        musicSource.Stop();
        
        // Switch to new music
        musicSource.clip = newMusic;
        musicSource.Play();
        currentMusic = newMusic;
        
        // Fade in new music
        fadeTimer = 0;
        while (fadeTimer < fadeSpeed)
        {
            fadeTimer += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(0, startVolume, fadeTimer / fadeSpeed);
            yield return null;
        }
        
        musicSource.volume = startVolume;
        isFading = false;
        Debug.Log("Fade complete! Now playing: " + newMusic.name);
    }
    
    public void StopMusic()
    {
        StartCoroutine(FadeOutStop());
    }
    
    IEnumerator FadeOutStop()
    {
        if (isFading) yield break;
        isFading = true;
        
        float startVolume = musicSource.volume;
        float fadeTimer = 0;
        
        while (fadeTimer < fadeSpeed)
        {
            fadeTimer += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(startVolume, 0, fadeTimer / fadeSpeed);
            yield return null;
        }
        
        musicSource.Stop();
        musicSource.volume = startVolume;
        isFading = false;
        currentMusic = null;
    }
    
    public void SetVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (!isFading)
        {
            musicSource.volume = musicVolume;
        }
    }
}