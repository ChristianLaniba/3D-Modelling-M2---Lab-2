using UnityEngine;

public class Titanhorn_Projectile_1 : MonoBehaviour
{
    public float baseDamage = 20f;
    public float speed = 15f;
    public float lifetime = 5f;
    public float minDamageMultiplier = 0.9f;
    public float maxDamageMultiplier = 1.2f;
    
    private Vector3 direction;
    private float finalDamage;
    
    public void Initialize(Vector3 dir, float spd)
    {
        direction = dir;
        speed = spd;
        
        float multiplier = Random.Range(minDamageMultiplier, maxDamageMultiplier);
        finalDamage = Mathf.Round(baseDamage * multiplier);
        
        Debug.Log($"Titanhorn projectile spawned! Damage: {finalDamage}");
        
        Destroy(gameObject, lifetime);
    }
    
    void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Player_Health player = other.GetComponent<Player_Health>();
            if (player != null)
                player.TakeDamage((int)finalDamage);
            
            Destroy(gameObject);
        }
        else if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}