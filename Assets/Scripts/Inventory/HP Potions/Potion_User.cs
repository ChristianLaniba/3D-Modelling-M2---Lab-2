using UnityEngine;

public class Potion_User : MonoBehaviour
{
    [Header("Keybind")]
    public KeyCode usePotionKey = KeyCode.H;
    
    [Header("Audio")]
    public AudioClip drinkSound;
    public AudioClip noPotionSound;
    
    [Header("Cooldown")]
    public float useCooldown = 1f;
    private float currentCooldown = 0f;
    private bool isOnCooldown = false;
    
    private Inventory_Manager inventoryManager;
    private Player_Health playerHealth;
    
    public System.Action<int, float> OnPotionUsed;
    public System.Action<int> OnPotionCountChanged;
    
    void Start()
    {
        playerHealth = GetComponent<Player_Health>();
        if (playerHealth == null)
        {
            playerHealth = FindAnyObjectByType<Player_Health>();
        }
    }
    
    void Update()
    {
        if (isOnCooldown)
        {
            currentCooldown -= Time.deltaTime;
            if (currentCooldown <= 0f)
            {
                isOnCooldown = false;
                currentCooldown = 0f;
                OnPotionUsed?.Invoke(GetCurrentPotionCount(), 0f);
            }
            else
            {
                float progress = currentCooldown / useCooldown;
                OnPotionUsed?.Invoke(GetCurrentPotionCount(), progress);
            }
        }
        
        if (Input.GetKeyDown(usePotionKey))
        {
            TryUsePotion();
        }
    }
    
    int GetCurrentPotionCount()
    {
        if (inventoryManager == null)
        {
            inventoryManager = FindAnyObjectByType<Inventory_Manager>();
            if (inventoryManager == null) return 0;
        }
        return inventoryManager.GetHealthPotionStack();
    }
    
    void TryUsePotion()
    {
        if (isOnCooldown)
        {
            Debug.Log($"Potion on cooldown! {currentCooldown:F1} seconds remaining.");
            if (noPotionSound != null && SoundManager.Instance != null)
                SoundManager.Instance.PlaySound(noPotionSound);
            return;
        }
        
        if (inventoryManager == null)
        {
            inventoryManager = FindAnyObjectByType<Inventory_Manager>();
            if (inventoryManager == null) return;
        }
        
        Item_Data potionData = inventoryManager.GetHealthPotionData();
        int potionStack = inventoryManager.GetHealthPotionStack();
        
        if (potionData == null || potionStack <= 0)
        {
            Debug.Log("No health potions available!");
            if (noPotionSound != null && SoundManager.Instance != null)
                SoundManager.Instance.PlaySound(noPotionSound);
            return;
        }
        
        if (playerHealth == null)
        {
            playerHealth = GetComponent<Player_Health>();
            if (playerHealth == null) return;
        }
        
        if (playerHealth.current_Health >= playerHealth.max_Health)
        {
            Debug.Log("Already at full health!");
            if (noPotionSound != null && SoundManager.Instance != null)
                SoundManager.Instance.PlaySound(noPotionSound);
            return;
        }
        
        int healAmount = potionData.health_Restore;
        playerHealth.HealRaw(healAmount);
        inventoryManager.UseHealthPotion();
        
        int newCount = inventoryManager.GetHealthPotionStack();
        
        isOnCooldown = true;
        currentCooldown = useCooldown;
        
        if (drinkSound != null && SoundManager.Instance != null)
            SoundManager.Instance.PlaySound(drinkSound);
        
        OnPotionUsed?.Invoke(newCount, 1f);
        OnPotionCountChanged?.Invoke(newCount);
        
        Debug.Log($"Used Health Potion! Restored {healAmount} health. {newCount} remaining.");
    }
    
    public float GetCooldownProgress()
    {
        if (!isOnCooldown) return 0f;
        return currentCooldown / useCooldown;
    }
    
    public bool IsOnCooldown()
    {
        return isOnCooldown;
    }
    
    public float GetRemainingCooldown()
    {
        return currentCooldown;
    }
}