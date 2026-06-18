using UnityEngine;
using System.Collections;

public class Old_Fang : MonoBehaviour
{
    [Header("Weapon Data")]
    public Weapon_Data weaponData;
    
    [Header("References")]
    public Transform attack_Point;
    public LayerMask enemy_Layers;
    public Player_Health player_Health;
    
    [Header("Visual Effects")]
    public GameObject slash_Effect;
    public GameObject hit_Effect;
    
    private float next_Attack_Time = 0f;
    private bool is_Attacking = false;
    
    // Backward compatibility properties
    public string weapon_Name 
    { 
        get { return weaponData != null ? weaponData.weapon_Name : "Old Fang"; }
        set { if (weaponData != null) weaponData.weapon_Name = value; }
    }
    
    public Sprite weaponIcon 
    { 
        get { return weaponData != null ? weaponData.weapon_Icon : null; }
        set { if (weaponData != null) weaponData.weapon_Icon = value; }
    }
    
    void Start()
    {
        if (player_Health == null)
        {
            player_Health = GetComponentInParent<Player_Health>();
        }
        
        if (weaponData == null)
        {
            Debug.LogError("Weapon_Data not assigned to Old_Fang!");
        }
    }
    
    void Update()
    {
        if (weaponData == null) return;
        
        if (Input_Manager.Instance != null && Input_Manager.Instance.GetMouseButton(0) && Time.time >= next_Attack_Time && !is_Attacking)
        {
            Attack();
            next_Attack_Time = Time.time + weaponData.attack_Speed;
        }
    }
    
    float GetRandomizedDamage()
    {
        float multiplier = Random.Range(weaponData.min_Damage_Multiplier, weaponData.max_Damage_Multiplier);
        float randomized_Damage = weaponData.base_Damage * multiplier;
        return Mathf.Round(randomized_Damage);
    }
    
    void Attack()
    {
        if (player_Health != null && player_Health.current_Health <= weaponData.health_Cost)
        {
            Debug.Log("Not enough health to use Old Fang!");
            return;
        }
        
        StartCoroutine(PerformAttack());
    }
    
    IEnumerator PerformAttack()
    {
        is_Attacking = true;
        
        if (player_Health != null)
        {
            player_Health.TakeDamage(weaponData.health_Cost);
            Debug.Log($"Old Fang cost {weaponData.health_Cost} health!");
        }
        
        // Play swing sound
        if (SoundManager.Instance != null && weaponData.attack_Sound != null)
        {
            SoundManager.Instance.PlayRandomizedSound(weaponData.attack_Sound, 0.9f, 1.1f);
        }
        
        if (slash_Effect != null && attack_Point != null)
        {
            GameObject effect = Instantiate(slash_Effect, attack_Point.position, attack_Point.rotation);
            Destroy(effect, 0.2f);
        }
        
        yield return new WaitForSeconds(0.1f);
        
        Collider[] hit_Enemies = Physics.OverlapBox(attack_Point.position, 
            new Vector3(weaponData.leech_Attack_Width, weaponData.leech_Attack_Height, weaponData.leech_Attack_Range), 
            attack_Point.rotation, enemy_Layers);
        
        bool hit_Something = false;
        float final_Damage = GetRandomizedDamage();
        
        foreach (Collider enemy in hit_Enemies)
        {
            Titanhorn_AI boss = enemy.GetComponent<Titanhorn_AI>();
            if (boss != null)
            {
                boss.TakeDamage((int)final_Damage);
                hit_Something = true;
                Debug.Log($"Old Fang hit Titanhorn for {final_Damage} damage!");
                
                // Play hit sound
                if (SoundManager.Instance != null && weaponData.hit_Sound != null)
                {
                    SoundManager.Instance.PlayRandomizedSound(weaponData.hit_Sound, 0.8f, 1.2f);
                }
                
                if (hit_Effect != null)
                {
                    GameObject effect = Instantiate(hit_Effect, enemy.transform.position, Quaternion.identity);
                    Destroy(effect, 0.2f);
                }
            }
        }
        
        if (hit_Something && player_Health != null)
        {
            player_Health.HealRaw(weaponData.heal_Amount);
            Debug.Log($"Old Fang healed for {weaponData.heal_Amount} health!");
            
            // Play heal sound
            if (SoundManager.Instance != null && weaponData.empowered_Attack_Sound != null)
            {
                SoundManager.Instance.PlaySound(weaponData.empowered_Attack_Sound);
            }
        }
        else if (!hit_Something)
        {
            Debug.Log("Old Fang missed! No heal received.");
            
            // Play miss sound
            if (SoundManager.Instance != null && weaponData.miss_Sound != null)
            {
                SoundManager.Instance.PlaySound(weaponData.miss_Sound);
            }
        }
        
        yield return new WaitForSeconds(0.1f);
        
        is_Attacking = false;
    }
    
    void OnDrawGizmosSelected()
    {
        if (attack_Point == null) return;
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(attack_Point.position, new Vector3(weaponData.leech_Attack_Width, weaponData.leech_Attack_Height, weaponData.leech_Attack_Range));
    }
}