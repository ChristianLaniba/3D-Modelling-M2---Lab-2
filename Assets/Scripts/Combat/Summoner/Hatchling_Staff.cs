using UnityEngine;
using System.Collections.Generic;

public class Hatchling_Staff : MonoBehaviour, SummonerWeapon
{
    [Header("Weapon Data")]
    public Weapon_Data weaponData;
    
    [Header("References")]
    public Transform spawnPoint;
    public Player_Mana player_Mana;
    
    private float nextRetreatTime = 0f;
    private Minion_Manager minionManager;
    private bool isRegistered = false;
    private List<Hatchling_Minion> minionScripts = new List<Hatchling_Minion>();
    
    // Backward compatibility properties
    public string weaponName 
    { 
        get { return weaponData != null ? weaponData.weapon_Name : "Hatchling Staff"; }
        set { if (weaponData != null) weaponData.weapon_Name = value; }
    }
    
    public Sprite weaponIcon 
    { 
        get { return weaponData != null ? weaponData.weapon_Icon : null; }
        set { if (weaponData != null) weaponData.weapon_Icon = value; }
    }
    
    string SummonerWeapon.weaponName 
    { 
        get { return weaponData != null ? weaponData.weapon_Name : "Hatchling Staff"; }
    }
    
    void Start()
    {
        if (player_Mana == null)
        {
            player_Mana = GetComponentInParent<Player_Mana>();
        }
        
        if (weaponData == null)
        {
            Debug.LogError("Weapon_Data not assigned to Hatchling_Staff!");
            return;
        }
        
        minionManager = FindAnyObjectByType<Minion_Manager>();
        if (minionManager == null)
        {
            GameObject managerObj = new GameObject("Minion_Manager");
            minionManager = managerObj.AddComponent<Minion_Manager>();
            Debug.Log("Created new Minion_Manager!");
        }
        
        minionManager.RegisterWeapon(this);
        isRegistered = true;
        
        Game_UI gameUI = FindAnyObjectByType<Game_UI>();
        if (gameUI != null)
        {
            minionManager.OnMinionCountChanged += gameUI.OnMinionCountChanged;
            gameUI.OnMinionCountChanged(minionManager.GetTotalMinionCount(), minionManager.GetGlobalMaxMinions());
        }
    }
    
    void OnDestroy()
    {
        if (minionManager != null && isRegistered)
        {
            minionManager.RetreatMinionsFromWeapon(this);
            minionManager.UnregisterWeapon(this);
        }
    }
    
    void Update()
    {
        if (weaponData == null) return;
        
        if (Input_Manager.Instance != null && Input_Manager.Instance.GetMouseButtonDown(0))
        {
            TrySummon();
        }
        
        if (Input.GetMouseButtonDown(1) && Time.time >= nextRetreatTime)
        {
            TryRetreatOne();
            nextRetreatTime = Time.time + weaponData.attack_Speed;
        }
    }
    
    void TrySummon()
    {
        if (player_Mana == null) return;
        if (weaponData == null) return;
        
        if (minionManager != null && !minionManager.CanSummon(this))
        {
            Debug.Log($"Max minions reached globally! ({minionManager.GetTotalMinionCount()}/{minionManager.GetGlobalMaxMinions()})");
            return;
        }
        
        if (!player_Mana.SpendMana(weaponData.summon_Mana_Cost))
        {
            Debug.Log("Not enough mana to summon!");
            return;
        }
        
        if (SoundManager.Instance != null && weaponData.summon_Spawn_Sound != null)
        {
            SoundManager.Instance.PlaySound(weaponData.summon_Spawn_Sound);
        }
        
        Vector3 spawnPos = spawnPoint != null ? spawnPoint.position : transform.position;
        GameObject newMinion = Instantiate(weaponData.minion_Prefab, spawnPos, Quaternion.identity);
        Hatchling_Minion minionScriptComp = newMinion.GetComponent<Hatchling_Minion>();
        
        if (minionScriptComp != null)
        {
            float randomizedDamage = GetRandomizedDamage(weaponData.minion_Damage);
            minionScriptComp.Initialize(this, randomizedDamage, weaponData.minion_Attack_Speed, weaponData.minion_Move_Speed, 
                weaponData.minion_Follow_Range, weaponData.minion_Attack_Range, weaponData.minion_Max_Attacks_Before_Weaken, 
                weaponData.min_Damage_Multiplier, weaponData.max_Damage_Multiplier);
            
            minionScripts.Add(minionScriptComp);
            
            minionManager.RegisterMinion(newMinion, this, randomizedDamage, weaponData.minion_Max_Attacks_Before_Weaken);
        }
        
        Debug.Log($"Summoned Hatchling! Total minions: {minionManager.GetTotalMinionCount()}/{minionManager.GetGlobalMaxMinions()}");
    }
    
    float GetRandomizedDamage(float baseDamageValue)
    {
        if (weaponData == null) return baseDamageValue;
        float multiplier = Random.Range(weaponData.min_Damage_Multiplier, weaponData.max_Damage_Multiplier);
        return Mathf.Round(baseDamageValue * multiplier);
    }
    
    void TryRetreatOne()
    {
        if (minionScripts.Count == 0)
        {
            Debug.Log("No minions to retreat!");
            return;
        }
        
        Hatchling_Minion minionToRetreat = null;
        
        foreach (var minion in minionScripts)
        {
            if (minion != null && minion.IsWeakened())
            {
                minionToRetreat = minion;
                Debug.Log("Found weakened minion to retreat!");
                break;
            }
        }
        
        if (minionToRetreat == null && minionScripts.Count > 0)
        {
            int highestAttackCount = -1;
            foreach (var minion in minionScripts)
            {
                if (minion != null)
                {
                    int attacksUsed = minion.GetAttacksUsed();
                    if (attacksUsed > highestAttackCount)
                    {
                        highestAttackCount = attacksUsed;
                        minionToRetreat = minion;
                    }
                }
            }
        }
        
        if (minionToRetreat == null && minionScripts.Count > 0)
        {
            minionToRetreat = minionScripts[0];
        }
        
        if (minionToRetreat != null)
        {
            if (SoundManager.Instance != null && weaponData != null && weaponData.summon_Recall_Sound != null)
            {
                SoundManager.Instance.PlaySound(weaponData.summon_Recall_Sound);
            }
            
            minionToRetreat.Retreat();
            Debug.Log($"Retreated minion! {minionScripts.Count - 1}/{GetMaxMinions()} remaining.");
        }
    }
    
    public void OnMinionDied(GameObject minion)
    {
        Hatchling_Minion script = minion.GetComponent<Hatchling_Minion>();
        if (script != null && minionScripts.Contains(script))
        {
            minionScripts.Remove(script);
        }
        
        if (minionManager != null)
        {
            minionManager.UnregisterMinion(minion);
        }
    }
    
    public void OnMinionRetreated(GameObject minion, Hatchling_Minion script)
    {
        if (minionScripts.Contains(script))
        {
            minionScripts.Remove(script);
        }
        
        if (minionManager != null)
        {
            minionManager.UnregisterMinion(minion);
        }
        Debug.Log($"Hatchling returned to staff! {minionScripts.Count}/{GetMaxMinions()} remaining.");
    }
    
    public int GetMinionIndex(Hatchling_Minion minion)
    {
        return minionScripts.IndexOf(minion);
    }
    
    public int GetCurrentMinionCount()
    {
        if (minionManager != null)
        {
            return minionManager.GetTotalMinionCount();
        }
        return minionScripts.Count;
    }
    
    public int GetMaxMinions()
    {
        if (minionManager != null)
        {
            return minionManager.GetGlobalMaxMinions();
        }
        return weaponData != null ? (int)(weaponData.summon_Mana_Cost / 2) : 2;
    }
    
    public int GetRemainingAttacks()
    {
        if (minionScripts.Count == 0) return 0;
        int lowest = int.MaxValue;
        foreach (var script in minionScripts)
        {
            int remaining = script.GetRemainingAttacks();
            if (remaining < lowest) lowest = remaining;
        }
        return lowest;
    }
    
    public int GetAttacksUsed()
    {
        if (minionScripts.Count == 0) return 0;
        int highest = 0;
        foreach (var script in minionScripts)
        {
            int used = script.GetAttacksUsed();
            if (used > highest) highest = used;
        }
        return highest;
    }
    
    public int GetMaxAttacks()
    {
        return weaponData != null ? weaponData.minion_Max_Attacks_Before_Weaken : 25;
    }
}