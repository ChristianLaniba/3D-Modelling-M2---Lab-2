using UnityEngine;

public class Slingshot : MonoBehaviour
{
    [Header("Weapon Data")]
    public Weapon_Data weaponData;
    
    [Header("References")]
    public Transform firePoint;
    public GameObject projectilePrefab;
    
    private float nextFireTime = 0f;
    private bool canFire = true;
    private AudioSource audioSource;
    private int currentEnhancedAmmo = 0;
    
    // Backward compatibility properties
    public string weaponName 
    { 
        get { return weaponData != null ? weaponData.weapon_Name : "Slingshot"; }
        set { if (weaponData != null) weaponData.weapon_Name = value; }
    }
    
    public Sprite weaponIcon 
    { 
        get { return weaponData != null ? weaponData.weapon_Icon : null; }
        set { if (weaponData != null) weaponData.weapon_Icon = value; }
    }
    
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f;
            audioSource.minDistance = 3f;
            audioSource.maxDistance = 25f;
        }
        
        if (weaponData != null)
        {
            // Start with 0 ammo, max is just a limiter
            currentEnhancedAmmo = 0;
        }
        else
        {
            Debug.LogError("Weapon_Data not assigned to Slingshot!");
        }
    }
    
    void Update()
    {
        if (weaponData == null) return;
        
        if (Input_Manager.Instance != null && Input_Manager.Instance.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Fire();
            nextFireTime = Time.time + weaponData.attack_Speed;
        }
    }
    
    float GetRandomizedDamage(float baseDamageValue)
    {
        float multiplier = Random.Range(weaponData.min_Damage_Multiplier, weaponData.max_Damage_Multiplier);
        float randomizedDamage = baseDamageValue * multiplier;
        return Mathf.Round(randomizedDamage);
    }
    
    void Fire()
    {
        if (!canFire) return;
        if (weaponData == null) return;
        
        Crosshair crosshair = FindAnyObjectByType<Crosshair>();
        if (crosshair != null) 
        {
            crosshair.OnShoot();
        }
        
        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
        Slingshot_Projectile projScript = projectile.GetComponent<Slingshot_Projectile>();
        
        if (projScript != null)
        {
            float projectileSpeed;
            float finalDamage;
            
            if (currentEnhancedAmmo > 0)
            {
                finalDamage = weaponData.Get_Randomized_Empowered_Damage();
                projScript.damage = finalDamage;
                currentEnhancedAmmo--;
                projectileSpeed = weaponData.enhanced_Projectile_Speed;
                Debug.Log($"Enhanced shot! {currentEnhancedAmmo}/{weaponData.max_Enhanced_Ammo} ammo left. Damage: {finalDamage}");
                
                if (audioSource != null && weaponData.enhanced_Shoot_Sound != null)
                {
                    audioSource.pitch = Random.Range(0.8f, 1.2f);
                    audioSource.PlayOneShot(weaponData.enhanced_Shoot_Sound);
                    audioSource.pitch = 1f;
                }
                else if (audioSource != null && weaponData.attack_Sound != null)
                {
                    audioSource.pitch = Random.Range(0.9f, 1.1f);
                    audioSource.PlayOneShot(weaponData.attack_Sound);
                    audioSource.pitch = 1f;
                }
            }
            else
            {
                finalDamage = weaponData.Get_Randomized_Base_Damage();
                projScript.damage = finalDamage;
                projectileSpeed = weaponData.projectile_Speed;
                Debug.Log($"Basic shot! Damage: {finalDamage}");
                
                if (audioSource != null && weaponData.attack_Sound != null)
                {
                    audioSource.pitch = Random.Range(0.9f, 1.1f);
                    audioSource.PlayOneShot(weaponData.attack_Sound);
                    audioSource.pitch = 1f;
                }
            }
            
            projScript.hitSound = weaponData.projectile_Hit_Sound;
            
            Rigidbody rb = projectile.GetComponent<Rigidbody>();
            if (rb != null)
                rb.linearVelocity = Camera.main.transform.forward * projectileSpeed;
        }
    }
    
    public void AddEnhancedAmmo(int amount)
    {
        if (weaponData == null) return;
        currentEnhancedAmmo = Mathf.Min(currentEnhancedAmmo + amount, weaponData.max_Enhanced_Ammo);
        Debug.Log($"Picked up {amount} enhanced ammo! Total: {currentEnhancedAmmo}/{weaponData.max_Enhanced_Ammo}");
        
        if (audioSource != null && weaponData.ammo_Pickup_Sound != null)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(weaponData.ammo_Pickup_Sound);
            audioSource.pitch = 1f;
        }
    }
    
    public void SetCurrentAmmo(int ammo)
    {
        if (weaponData == null) return;
        currentEnhancedAmmo = Mathf.Clamp(ammo, 0, weaponData.max_Enhanced_Ammo);
        Debug.Log($"Set ammo to: {currentEnhancedAmmo}/{weaponData.max_Enhanced_Ammo}");
    }
    
    public int GetCurrentAmmo() => currentEnhancedAmmo;
    public int GetMaxAmmo() => weaponData != null ? weaponData.max_Enhanced_Ammo : 0;
}