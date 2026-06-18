using UnityEngine;

public class BossMusicTrigger : MonoBehaviour
{
    [Header("Music Settings")]
    public AudioClip bossMusic;
    public float triggerRadius = 30f;
    
    [Header("Visual")]
    public bool showGizmo = true;
    public Color gizmoColor = Color.red;
    
    private MusicPlayer musicPlayer;
    private bool isInBossArea = false;
    private AudioClip originalMusic;
    private bool hasOriginalMusic = false;
    
    void Start()
    {
        // Find the MusicPlayer
        musicPlayer = FindAnyObjectByType<MusicPlayer>();
        
        if (musicPlayer == null)
        {
            Debug.LogError("No MusicPlayer found in scene! Please add a MusicPlayer GameObject.");
        }
    }
    
    void Update()
    {
        if (musicPlayer == null) return;
        
        // Check distance to player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
            
            if (distanceToPlayer < triggerRadius && !isInBossArea)
            {
                // Player entered boss area
                EnterBossArea();
            }
            else if (distanceToPlayer >= triggerRadius && isInBossArea)
            {
                // Player left boss area
                ExitBossArea();
            }
        }
    }
    
    void EnterBossArea()
    {
        isInBossArea = true;
        Debug.Log("Entered boss area! Playing boss music...");
        
        // Store original music if we haven't already
        if (!hasOriginalMusic)
        {
            // Try to get current music from MusicPlayer
            hasOriginalMusic = true;
        }
        
        // Play boss music
        if (bossMusic != null)
        {
            musicPlayer.PlayMusicWithFade(bossMusic);
        }
        else
        {
            Debug.LogWarning("No boss music assigned to BossMusicTrigger!");
        }
    }
    
    void ExitBossArea()
    {
        isInBossArea = false;
        Debug.Log("Left boss area! Returning to normal music...");
        
        // Find the default music from MusicPlayer
        MusicPlayer mp = musicPlayer;
        if (mp != null && mp.defaultMusic != null)
        {
            musicPlayer.PlayMusicWithFade(mp.defaultMusic);
        }
    }
    
    void OnDrawGizmosSelected()
    {
        if (showGizmo)
        {
            Gizmos.color = gizmoColor;
            Gizmos.DrawWireSphere(transform.position, triggerRadius);
        }
    }
}