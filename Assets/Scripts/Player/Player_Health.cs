using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_Health : MonoBehaviour
{
    public int max_Health = 100;
    public int current_Health;
    
    [Header("UI")]
    public Slider health_Bar;
    public Slider shield_Bar;
    
    private bool is_Dead = false;
    
    [Header("Shield/Overheal")]
    public int max_Overheal = 150;
    private int current_Shield = 0;
    
    private Parry_System parry_System;
    private AudioSource audioSource;
    
    void Start()
    {
        current_Health = max_Health;
        parry_System = GetComponent<Parry_System>();
        
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f;
            audioSource.minDistance = 2f;
            audioSource.maxDistance = 15f;
        }
        
        UpdateUI();
    }
    
    // Raw heal method for potions and Leech class
    public void HealRaw(int amount)
    {
        if (is_Dead) return;
        
        int new_Health = current_Health + amount;
        current_Health = Mathf.Min(new_Health, max_Health);
        
        UpdateUI();
        Debug.Log($"Healed {amount} health! Health: {current_Health}/{max_Health}");
    }
    
    public void TakeDamage(int damage)
    {
        if (is_Dead) return;
        
        if (parry_System != null && parry_System.IsInvincible())
        {
            Debug.Log("Player is invincible! Damage blocked.");
            return;
        }
        
        if (parry_System != null && parry_System.TryParry(null, damage))
        {
            UpdateUI();
            return;
        }
        
        if (current_Shield > 0)
        {
            int shield_Damage = Mathf.Min(current_Shield, damage);
            current_Shield -= shield_Damage;
            damage -= shield_Damage;
            Debug.Log($"Shield absorbed {shield_Damage} damage! Shield remaining: {current_Shield}");
        }
        
        if (damage > 0)
        {
            current_Health -= damage;
            Debug.Log($"Took {damage} damage! Health: {current_Health}/{max_Health}");
        }
        
        current_Health = Mathf.Clamp(current_Health, 0, max_Health);
        
        UpdateUI();
        
        if (current_Health <= 0)
        {
            Die();
        }
    }
    
    public void AddShield(int amount)
    {
        int max_Shield = max_Overheal - max_Health;
        current_Shield = Mathf.Min(current_Shield + amount, max_Shield);
        Debug.Log($"Added {amount} shield! Total shield: {current_Shield}/{max_Shield}");
        UpdateUI();
    }
    
    public int GetCurrentShield()
    {
        return current_Shield;
    }
    
    void Die()
    {
        is_Dead = true;
        Debug.Log("Player died!");
    }
    
    void UpdateUI()
    {
        if (health_Bar != null)
        {
            health_Bar.maxValue = max_Health;
            health_Bar.value = current_Health;
        }
        
        if (shield_Bar != null)
        {
            int max_Shield = max_Overheal - max_Health;
            if (max_Shield > 0)
            {
                shield_Bar.maxValue = max_Shield;
                shield_Bar.value = current_Shield;
                shield_Bar.gameObject.SetActive(current_Shield > 0);
            }
        }
    }
    
    public bool IsDead()
    {
        return is_Dead;
    }
}