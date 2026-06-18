using UnityEngine;

[CreateAssetMenu(fileName = "New_Weapon", menuName = "Weapons/Weapon_Data")]
public class Weapon_Data : ScriptableObject
{
    [Header("Basic Info")]
    public string weapon_Name = "New Weapon";
    public Sprite weapon_Icon;
    public Weapon_Class weapon_Class;
    public float attack_Speed = 0.5f;
    
    [Header("Damage")]
    public float base_Damage = 5f;
    public float empowered_Damage_Multiplier = 1.5f;
    public float min_Damage_Multiplier = 0.9f;
    public float max_Damage_Multiplier = 1.2f;
    
    // ============ WARRIOR (Melee) ============
    [Header("Warrior (Melee)")]
    public float attack_Range = 2.5f;
    public float attack_Width = 1.5f;
    public float attack_Height = 1.5f;
    public int shield_On_Parry = 25;
    public GameObject slash_Effect;
    
    // ============ RANGER (Ranged) ============
    [Header("Ranger (Ranged)")]
    public GameObject projectile_Prefab;
    public float projectile_Speed = 25f;
    public float enhanced_Projectile_Speed = 40f;  // For enhanced shots
    public int max_Enhanced_Ammo = 10;
    public int ammo_Pickup_Amount = 3;
    public float chance_To_Not_Consume_Ammo = 0f;
    public float enhanced_Damage_Multiplier_Ranger = 3f;  // Separate for ranger
    
    // ============ MAGE (Magic) ============
    [Header("Mage (Magic)")]
    public float normal_Mana_Cost = 5f;
    public float empowered_Mana_Cost = 10f;
    public float mana_Regen_Buff = 0f;
    public float empowered_Damage = 6f;  // Direct empowered damage value
    
    public GameObject normal_Projectile_Prefab;
    public float normal_Projectile_Speed = 25f;
    public GameObject normal_Cast_Effect;
    public AudioClip normal_Cast_Sound;
    
    public Empowered_Attack_Type empowered_Attack_Type;
    public GameObject empowered_Projectile_Prefab;
    public float empowered_Projectile_Speed = 40f;
    public GameObject empowered_Cast_Effect;
    public AudioClip empowered_Cast_Sound;
    
    public int chain_Jumps = 1;
    public float explosion_Radius = 3f;
    public float shield_Duration = 5f;
    public int arcane_Barrage_Count = 5;
    public float homing_Strength = 0.5f;
    public float slow_Duration = 2f;
    public float slow_Amount = 0.5f;
    public float life_Steal_Percent = 0.2f;
    
    public enum Empowered_Attack_Type
    {
        None,
        Chain_Lightning,
        Mana_Bomb,
        Mana_Shield,
        Arcane_Barrage,
        Homing_Missiles,
        Frost_Nova,
        Life_Drain,
        Summon_Arcane_Orb,
        Teleport,
        Time_Slow,
        Mana_Vampire
    }
    
    // ============ SUMMONER ============
    [Header("Summoner")]
    public GameObject minion_Prefab;
    public float summon_Mana_Cost = 10f;
    public float retreat_Cooldown = 0.5f;
    public float minion_Damage = 4f;
    public float minion_Attack_Speed = 0.8f;
    public float minion_Move_Speed = 8f;
    public float minion_Follow_Range = 15f;
    public float minion_Attack_Range = 1.5f;
    public int minion_Max_Attacks_Before_Weaken = 25;
    public AudioClip[] minion_Idle_Sounds;
    public float minion_Idle_Sound_Interval = 10f;
    
    // ============ LEECH (Drain) ============
    [Header("Leech (Drain)")]
    public int health_Cost = 5;
    public int heal_Amount = 8;
    public float leech_Attack_Range = 1.8f;
    public float leech_Attack_Width = 1.5f;
    public float leech_Attack_Height = 1.5f;
    public GameObject blood_Effect;
    
    // ============ AUDIO ============
    [Header("Audio")]
    public AudioClip attack_Sound;
    public AudioClip hit_Sound;
    public AudioClip empowered_Attack_Sound;
    public AudioClip miss_Sound;
    
    // Ranger specific audio
    [Header("Audio: Ranger")]
    public AudioClip enhanced_Shoot_Sound;
    public AudioClip projectile_Hit_Sound;
    public AudioClip ammo_Pickup_Sound;
    
    // Summoner specific audio
    [Header("Audio: Summoner")]
    public AudioClip summon_Spawn_Sound;
    public AudioClip summon_Recall_Sound;
    public AudioClip minion_Taken_Sound;
    
    // Mage specific audio
    [Header("Audio: Mage")]
    public AudioClip empowered_Cast_Sound_Mage;
    
    public enum Weapon_Class
    {
        Warrior,
        Ranger,
        Mage,
        Summoner,
        Leech
    }
    
    // ============ HELPER METHODS ============
    
    public float Get_Randomized_Damage(float base_Damage_Value)
    {
        float multiplier = Random.Range(min_Damage_Multiplier, max_Damage_Multiplier);
        return Mathf.Round(base_Damage_Value * multiplier);
    }
    
    public float Get_Randomized_Base_Damage()
    {
        return Get_Randomized_Damage(base_Damage);
    }
    
    public float Get_Randomized_Empowered_Damage()
    {
        float empoweredValue = (weapon_Class == Weapon_Class.Ranger) ? 
            base_Damage * enhanced_Damage_Multiplier_Ranger : 
            base_Damage * empowered_Damage_Multiplier;
        return Get_Randomized_Damage(empoweredValue);
    }
    
    public float Get_Randomized_Mage_Empowered_Damage()
    {
        return Get_Randomized_Damage(empowered_Damage);
    }
    
    public float Get_Projectile_Speed(bool isEnhanced)
    {
        if (weapon_Class == Weapon_Class.Ranger && isEnhanced)
            return enhanced_Projectile_Speed;
        return projectile_Speed;
    }
}