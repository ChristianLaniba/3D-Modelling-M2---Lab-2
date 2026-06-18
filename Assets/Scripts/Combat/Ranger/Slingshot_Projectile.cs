using UnityEngine;

public class Slingshot_Projectile : MonoBehaviour
{
    public float damage = 2f;
    public float lifetime = 5f;
    public GameObject hitEffect;
    public AudioClip hitSound;
    
    void Start()
    {
        Destroy(gameObject, lifetime);
    }
    
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Slingshot projectile hit: " + other.gameObject.name);
        
        Titanhorn_AI boss = other.GetComponent<Titanhorn_AI>();
        if (boss != null)
        {
            boss.TakeDamage((int)damage);
            
            Crosshair crosshair = FindAnyObjectByType<Crosshair>();
            if (crosshair != null) 
            {
                crosshair.ShowHitMarker();
            }
            
            // Play hit sound
            if (SoundManager.Instance != null && hitSound != null)
            {
                SoundManager.Instance.PlayRandomizedSound(hitSound, 0.8f, 1.2f);
            }
            
            if (hitEffect != null)
                Instantiate(hitEffect, transform.position, Quaternion.identity);
            
            Destroy(gameObject);
            return;
        }
        
        if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}