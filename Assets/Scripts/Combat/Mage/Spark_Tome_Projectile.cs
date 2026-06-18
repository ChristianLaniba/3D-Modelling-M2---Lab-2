using UnityEngine;

public class Spark_Tome_Projectile : MonoBehaviour
{
    private float damage;
    private bool is_Empowered;
    private int chain_Jumps;
    private bool has_Hit = false;
    
    [Header("Audio")]
    public AudioClip hitSound;
    public AudioClip chainSound;
    
    public void Initialize(float dmg, bool empowered, int jumps)
    {
        damage = dmg;
        is_Empowered = empowered;
        chain_Jumps = jumps;
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (has_Hit) return;
        
        Titanhorn_AI boss = other.GetComponent<Titanhorn_AI>();
        if (boss != null)
        {
            boss.TakeDamage((int)damage);
            Debug.Log($"Spark Tome hit Titanhorn for {damage} damage! (Empowered: {is_Empowered})");
            
            // Play hit sound
            if (SoundManager.Instance != null && hitSound != null)
            {
                SoundManager.Instance.PlayRandomizedSound(hitSound, 0.8f, 1.2f);
            }
            
            if (is_Empowered && chain_Jumps > 0)
            {
                Debug.Log("Chain lightning effect triggered!");
                
                // Play chain sound
                if (SoundManager.Instance != null && chainSound != null)
                {
                    SoundManager.Instance.PlayRandomizedSound(chainSound, 0.9f, 1.1f);
                }
            }
            
            Crosshair crosshair = FindAnyObjectByType<Crosshair>();
            if (crosshair != null) crosshair.ShowHitMarker();
            
            has_Hit = true;
            Destroy(gameObject);
            return;
        }
        
        if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}