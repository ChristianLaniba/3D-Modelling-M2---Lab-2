using UnityEngine;
using System.Collections.Generic;

public class Minion_Manager : MonoBehaviour
{
    public static Minion_Manager Instance;
    
    [Header("Global Minion Settings")]
    public int globalMaxMinions = 10;
    public float globalMinionDamageMultiplier = 1f;
    
    private List<GameObject> allMinions = new List<GameObject>();
    private Dictionary<GameObject, MinionData> minionData = new Dictionary<GameObject, MinionData>();
    private List<SummonerWeapon> registeredWeapons = new List<SummonerWeapon>();
    
    // Event for UI updates
    public System.Action<int, int> OnMinionCountChanged;
    
    [System.Serializable]
    public class MinionData
    {
        public SummonerWeapon ownerWeapon;
        public float baseDamage;
        public float currentDamage;
        public int attackCount;
        public int maxAttacksBeforeWeaken;
    }
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public bool CanSummon(SummonerWeapon requester)
    {
        return allMinions.Count < globalMaxMinions;
    }
    
    public void RegisterMinion(GameObject minion, SummonerWeapon owner, float baseDamage, int maxAttacksBeforeWeaken)
    {
        if (!allMinions.Contains(minion))
        {
            allMinions.Add(minion);
            minionData[minion] = new MinionData
            {
                ownerWeapon = owner,
                baseDamage = baseDamage,
                currentDamage = baseDamage,
                attackCount = 0,
                maxAttacksBeforeWeaken = maxAttacksBeforeWeaken
            };
            
            // Notify UI
            OnMinionCountChanged?.Invoke(allMinions.Count, globalMaxMinions);
            Debug.Log($"Minion summoned! Total: {allMinions.Count}/{globalMaxMinions}");
        }
    }
    
    public void UnregisterMinion(GameObject minion)
    {
        if (allMinions.Contains(minion))
        {
            allMinions.Remove(minion);
            minionData.Remove(minion);
            
            // Notify UI
            OnMinionCountChanged?.Invoke(allMinions.Count, globalMaxMinions);
            Debug.Log($"Minion died! Total: {allMinions.Count}/{globalMaxMinions}");
        }
    }
    
    public void RegisterWeapon(SummonerWeapon weapon)
    {
        if (!registeredWeapons.Contains(weapon))
        {
            registeredWeapons.Add(weapon);
        }
    }
    
    public void UnregisterWeapon(SummonerWeapon weapon)
    {
        if (registeredWeapons.Contains(weapon))
        {
            registeredWeapons.Remove(weapon);
        }
    }
    
    public void RetreatAllMinions()
    {
        // Make a copy of the list to iterate safely
        List<GameObject> minionsToRetreat = new List<GameObject>(allMinions);
        
        foreach (GameObject minion in minionsToRetreat)
        {
            Hatchling_Minion minionScript = minion.GetComponent<Hatchling_Minion>();
            if (minionScript != null)
            {
                minionScript.Retreat();
            }
            else
            {
                Destroy(minion);
                UnregisterMinion(minion);
            }
        }
        
        Debug.Log("All minions retreated!");
    }
    
    public void RetreatMinionsFromWeapon(SummonerWeapon weapon)
    {
        List<GameObject> minionsToRetreat = new List<GameObject>();
        
        foreach (var kvp in minionData)
        {
            if (kvp.Value.ownerWeapon == weapon)
            {
                minionsToRetreat.Add(kvp.Key);
            }
        }
        
        foreach (GameObject minion in minionsToRetreat)
        {
            Hatchling_Minion minionScript = minion.GetComponent<Hatchling_Minion>();
            if (minionScript != null)
            {
                minionScript.Retreat();
            }
            else
            {
                Destroy(minion);
                UnregisterMinion(minion);
            }
        }
        
        Debug.Log($"Retreated {minionsToRetreat.Count} minions from {weapon.weaponName}");
    }
    
    public float GetMinionDamage(GameObject minion)
    {
        if (minionData.ContainsKey(minion))
        {
            return minionData[minion].currentDamage;
        }
        return 0;
    }
    
    public void RecordMinionAttack(GameObject minion)
    {
        if (minionData.ContainsKey(minion))
        {
            MinionData data = minionData[minion];
            data.attackCount++;
            
            if (data.attackCount >= data.maxAttacksBeforeWeaken)
            {
                data.currentDamage = data.baseDamage * 0.5f; // Weakened state
                Debug.Log($"Minion weakened! Damage reduced to {data.currentDamage}");
            }
        }
    }
    
    public int GetTotalMinionCount()
    {
        return allMinions.Count;
    }
    
    public int GetGlobalMaxMinions()
    {
        return globalMaxMinions;
    }
    
    public int GetRemainingAttacksForMinion(GameObject minion)
    {
        if (minionData.ContainsKey(minion))
        {
            MinionData data = minionData[minion];
            return Mathf.Max(0, data.maxAttacksBeforeWeaken - data.attackCount);
        }
        return 0;
    }
}

// Interface for summoner weapons
public interface SummonerWeapon
{
    string weaponName { get; }
    void OnMinionDied(GameObject minion);
}