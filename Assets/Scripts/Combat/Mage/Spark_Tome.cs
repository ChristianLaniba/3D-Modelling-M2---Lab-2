using UnityEngine;

public class Spark_Tome : MonoBehaviour
{
    [Header("Weapon Data")]
    public Weapon_Data weaponData;
    
    [Header("References")]
    public Transform fire_Point;
    public GameObject projectile_Prefab;
    public Player_Mana player_Mana;
    
    private float next_Fire_Time = 0f;
    private bool can_Fire = true;
    
    // Backward compatibility properties
    public string weapon_Name 
    { 
        get { return weaponData != null ? weaponData.weapon_Name : "Spark Tome"; }
        set { if (weaponData != null) weaponData.weapon_Name = value; }
    }
    
    public Sprite weaponIcon 
    { 
        get { return weaponData != null ? weaponData.weapon_Icon : null; }
        set { if (weaponData != null) weaponData.weapon_Icon = value; }
    }
    
    void Start()
    {
        if (player_Mana == null)
        {
            player_Mana = GetComponentInParent<Player_Mana>();
        }
        
        if (weaponData == null)
        {
            Debug.LogError("Weapon_Data not assigned to Spark_Tome!");
        }
    }
    
    void Update()
    {
        if (weaponData == null) return;
        
        if (Input_Manager.Instance != null && Input_Manager.Instance.GetMouseButton(0) && Time.time >= next_Fire_Time)
        {
            Fire();
            next_Fire_Time = Time.time + weaponData.attack_Speed;
        }
    }
    
    void Fire()
{
    if (!can_Fire) return;
    if (player_Mana == null) return;
    if (weaponData == null) return;
    
    bool is_Empowered = player_Mana.IsInSecondHalf();
    float mana_Cost = is_Empowered ? weaponData.empowered_Mana_Cost : weaponData.normal_Mana_Cost;
    float damage = is_Empowered ? weaponData.empowered_Damage : weaponData.base_Damage;
    
    if (!player_Mana.SpendManaRaw(mana_Cost))
    {
        Debug.Log("Not enough mana!");
        return;
    }
    
    // Play cast sound
    if (SoundManager.Instance != null)
    {
        if (is_Empowered && weaponData.empowered_Cast_Sound != null)
        {
            SoundManager.Instance.PlayRandomizedSound(weaponData.empowered_Cast_Sound, 0.8f, 1.2f);
        }
        else if (weaponData.normal_Cast_Sound != null)
        {
            SoundManager.Instance.PlayRandomizedSound(weaponData.normal_Cast_Sound, 0.9f, 1.1f);
        }
    }
    
    Crosshair crosshair = FindAnyObjectByType<Crosshair>();
    if (crosshair != null) crosshair.OnShoot();
    
    GameObject projectile = Instantiate(projectile_Prefab, fire_Point.position, fire_Point.rotation);
    Spark_Tome_Projectile proj_Script = projectile.GetComponent<Spark_Tome_Projectile>();
    
    if (proj_Script != null)
    {
        float final_Damage = is_Empowered ? 
            weaponData.Get_Randomized_Mage_Empowered_Damage() : 
            weaponData.Get_Randomized_Base_Damage();
        proj_Script.Initialize(final_Damage, is_Empowered, weaponData.chain_Jumps);
        
        Debug.Log($"Cast Spark Tome! Damage: {final_Damage}, Empowered: {is_Empowered}, Mana: {player_Mana.GetCurrentMana()}/{player_Mana.GetMaxMana()}");
    }
    
    Rigidbody rb = projectile.GetComponent<Rigidbody>();
    if (rb != null)
    {
        rb.linearVelocity = Camera.main.transform.forward * weaponData.normal_Projectile_Speed;
    }
}
    
    float GetRandomizedDamage(float base_Damage_Value)
    {
        float multiplier = Random.Range(weaponData.min_Damage_Multiplier, weaponData.max_Damage_Multiplier);
        float randomized_Damage = base_Damage_Value * multiplier;
        return Mathf.Round(randomized_Damage);
    }
}