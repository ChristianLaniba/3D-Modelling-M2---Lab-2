using UnityEngine;
using System.Collections;

public class Parry_System : MonoBehaviour
{
    [Header("Parry Settings")]
    public float parry_Duration = 0.3f;
    public float parry_Cooldown = 2f;
    public int parry_Heal_Amount = 50;
    public int max_Overheal = 150;
    
    [Header("Invincibility")]
    public float invincibility_Duration = 0.5f;  // How long you're invincible after successful parry
    
    [Header("Visual Effects")]
    public GameObject parry_Effect;
    public AudioClip parry_Success_Sound;
    public AudioClip parry_Fail_Sound;
    
    [Header("References")]
    public Player_Health player_Health;
    
    private bool is_Parrying = false;
    private bool can_Parry = true;
    private float parry_End_Time = 0f;
    private float last_Parry_Time = -999f;
    private int current_Shield = 0;
    private bool has_Played_Fail_Sound = false;
    private bool has_Successfully_Parried = false;
    
    // Invincibility variables
    private bool is_Invincible = false;
    private float invincibility_End_Time = 0f;
    
    void Start()
    {
        if (player_Health == null)
        {
            player_Health = GetComponent<Player_Health>();
        }
    }
    
    void Update()
    {
        // Reset invincibility when time expires
        if (is_Invincible && Time.time >= invincibility_End_Time)
        {
            is_Invincible = false;
            Debug.Log("Invincibility ended");
        }
        
        // F key to parry
        if (Input.GetKeyDown(KeyCode.F) && can_Parry && !is_Parrying)
        {
            StartCoroutine(PerformParry());
        }
        
        // Check for parry window ending
        if (is_Parrying && Time.time >= parry_End_Time)
        {
            if (!has_Successfully_Parried && !has_Played_Fail_Sound)
            {
                has_Played_Fail_Sound = true;
                if (SoundManager.Instance != null && parry_Fail_Sound != null)
                {
                    SoundManager.Instance.PlaySound(parry_Fail_Sound);
                    Debug.Log("Parry failed! No attack to block.");
                }
            }
            
            is_Parrying = false;
            Debug.Log("Parry window ended");
        }
    }
    
    IEnumerator PerformParry()
    {
        can_Parry = false;
        is_Parrying = true;
        parry_End_Time = Time.time + parry_Duration;
        last_Parry_Time = Time.time;
        has_Played_Fail_Sound = false;
        has_Successfully_Parried = false;
        
        Debug.Log("PARRY ACTIVE! Press F to parry incoming attacks!");
        
        // Visual effect
        if (parry_Effect != null)
        {
            GameObject effect = Instantiate(parry_Effect, transform.position, Quaternion.identity);
            Destroy(effect, parry_Duration);
        }
        
        yield return new WaitForSeconds(parry_Duration);
        
        // The fail sound is handled in Update() when the window naturally ends
        // But if parry was successful, is_Parrying was set to false already
        
        yield return new WaitForSeconds(parry_Cooldown);
        
        can_Parry = true;
        Debug.Log("Parry ready again!");
    }
    
    public bool TryParry(GameObject attacker, int incomingDamage)
    {
        if (is_Parrying)
        {
            SuccessfulParry(attacker, incomingDamage);
            return true;
        }
        return false;
    }
    
    void SuccessfulParry(GameObject attacker, int incomingDamage)
    {
        // Mark that we successfully parried to prevent fail sound
        has_Successfully_Parried = true;
        
        // Grant invincibility frames
        is_Invincible = true;
        invincibility_End_Time = Time.time + invincibility_Duration;
        
        Debug.Log($"SUCCESSFUL PARRY! Blocked {incomingDamage} damage from {attacker.name}. Invincible for {invincibility_Duration} seconds!");
        
        // Play success sound
        if (SoundManager.Instance != null && parry_Success_Sound != null)
        {
            SoundManager.Instance.PlaySound(parry_Success_Sound);
        }
        
        // Add shield/overheal to player health
        if (player_Health != null)
        {
            player_Health.AddShield(parry_Heal_Amount);
        }
        
        // Optional: Add knockback to attacker
        Rigidbody attackerRb = attacker.GetComponent<Rigidbody>();
        if (attackerRb != null)
        {
            Vector3 knockbackDirection = (attacker.transform.position - transform.position).normalized;
            attackerRb.AddForce(knockbackDirection * 10f, ForceMode.Impulse);
        }
        
        // Cancel parry early on success (prevents fail sound from playing)
        is_Parrying = false;
    }
    
    // Check if player is currently invincible (for damage prevention)
    public bool IsInvincible()
    {
        return is_Invincible;
    }
    
    // Get remaining invincibility time
    public float GetInvincibilityRemaining()
    {
        if (!is_Invincible) return 0f;
        return Mathf.Max(0f, invincibility_End_Time - Time.time);
    }
    
    public int GetCurrentShield()
    {
        return current_Shield;
    }
    
    public int GetMaxOverheal()
    {
        return max_Overheal;
    }
    
    public bool IsParrying()
    {
        return is_Parrying;
    }
    
    public bool CanParry()
    {
        return can_Parry;
    }
    
    public float GetCooldownRemaining()
    {
        if (can_Parry || is_Parrying) return 0f;
        float elapsed = Time.time - last_Parry_Time;
        float totalCooldown = parry_Duration + parry_Cooldown;
        float remaining = totalCooldown - elapsed;
        return Mathf.Max(0f, remaining);
    }
}