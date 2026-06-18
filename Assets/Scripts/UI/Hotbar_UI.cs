using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Reflection;

public class Hotbar_UI : MonoBehaviour
{
    [Header("Hotbar Settings")]
    public int max_Slots = 4;
    
    [Header("References")]
    public GameObject slot_Prefab;
    public RectTransform slots_Parent;
    public Item_Data[] weaponItemData;
    public Transform weaponParent;
    
    private int current_Selected_Slot = 0;
    private List<Hotbar_Slot> slot_Scripts = new List<Hotbar_Slot>();
    private GameObject[] currentWeaponInstances;
    private int[] weaponInstanceSlots;
    
    private Dictionary<int, int> persistentAmmoCounts = new Dictionary<int, int>();
    
    void Start()
    {
        if (weaponParent == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                weaponParent = new GameObject("EquippedWeapons").transform;
                weaponParent.SetParent(player.transform);
                weaponParent.localPosition = Vector3.zero;
                weaponParent.localRotation = Quaternion.identity;
            }
        }
        
        // Initialize arrays with proper size
        currentWeaponInstances = new GameObject[max_Slots];
        weaponInstanceSlots = new int[max_Slots];
        for (int i = 0; i < weaponInstanceSlots.Length; i++)
        {
            weaponInstanceSlots[i] = -1;
        }
        
        CreateSlots();
        LoadAmmoCounts();
        SelectSlot(0);
    }
    
    void LoadAmmoCounts()
    {
        for (int i = 0; i < max_Slots && i < weaponItemData.Length; i++)
        {
            if (weaponItemData[i] != null && weaponItemData[i].equipment_Prefab != null)
            {
                GameObject weaponPrefab = weaponItemData[i].equipment_Prefab;
                MonoBehaviour[] scripts = weaponPrefab.GetComponents<MonoBehaviour>();
                foreach (MonoBehaviour script in scripts)
                {
                    FieldInfo maxAmmoField = script?.GetType().GetField("maxEnhancedAmmo");
                    FieldInfo currentAmmoField = script?.GetType().GetField("currentEnhancedAmmo");
                    if (maxAmmoField != null && currentAmmoField != null)
                    {
                        int savedAmmo = PlayerPrefs.GetInt($"WeaponAmmo_Slot{i}", 0);
                        persistentAmmoCounts[i] = savedAmmo;
                        break;
                    }
                }
            }
        }
    }
    
    void SaveAmmoCount(int slotIndex)
    {
        if (persistentAmmoCounts.ContainsKey(slotIndex))
        {
            PlayerPrefs.SetInt($"WeaponAmmo_Slot{slotIndex}", persistentAmmoCounts[slotIndex]);
            PlayerPrefs.Save();
        }
    }
    
    void CreateSlots()
    {
        foreach (Transform child in slots_Parent)
            Destroy(child.gameObject);
        
        slot_Scripts.Clear();
        
        float slot_Width = 110f;
        float total_Width = max_Slots * slot_Width;
        float start_X = -total_Width / 2 + slot_Width / 2;
        
        for (int i = 0; i < max_Slots; i++)
        {
            GameObject slot = Instantiate(slot_Prefab, slots_Parent);
            slot.name = $"Slot_{i}";
            
            Hotbar_Slot slotScript = slot.GetComponent<Hotbar_Slot>();
            if (slotScript == null)
            {
                slotScript = slot.AddComponent<Hotbar_Slot>();
            }
            slot_Scripts.Add(slotScript);
            
            RectTransform slot_Rect = slot.GetComponent<RectTransform>();
            slot_Rect.anchoredPosition = new Vector2(start_X + (i * slot_Width), 0);
            
            TextMeshProUGUI keyText = slot.transform.Find("Key Number")?.GetComponent<TextMeshProUGUI>();
            if (keyText != null)
            {
                if (slotScript.slot_Key == null) slotScript.slot_Key = keyText;
                keyText.text = (i + 1).ToString();
            }
            
            TextMeshProUGUI nameText = slot.transform.Find("Hotbar Weapon Name")?.GetComponent<TextMeshProUGUI>();
            if (nameText != null)
            {
                if (slotScript.slot_Name == null) slotScript.slot_Name = nameText;
                string displayName = GetWeaponName(i);
                nameText.text = displayName;
            }
            
            Image bg = slot.GetComponent<Image>();
            if (bg != null)
            {
                if (slotScript.slot_Background == null) slotScript.slot_Background = bg;
            }
            
            Image icon = slot.transform.Find("Hotbar Icon")?.GetComponent<Image>();
            if (icon != null)
            {
                if (slotScript.slot_Icon == null) slotScript.slot_Icon = icon;
            }
            
            Sprite weaponIcon = GetWeaponIcon(i);
            if (weaponIcon != null && slotScript.slot_Icon != null)
            {
                slotScript.slot_Icon.sprite = weaponIcon;
            }
            
            slotScript.SetSelected(false);
        }
    }
    
    string GetWeaponName(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= weaponItemData.Length)
            return "Empty";
        
        if (weaponItemData[slotIndex] == null)
            return "Empty";
        
        return weaponItemData[slotIndex].item_Name;
    }
    
    Sprite GetWeaponIcon(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= weaponItemData.Length)
            return null;
        
        if (weaponItemData[slotIndex] == null)
            return null;
        
        return weaponItemData[slotIndex].item_Icon;
    }
    
    public Item_Data GetWeaponItemData(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= weaponItemData.Length)
            return null;
        
        return weaponItemData[slotIndex];
    }
    
    void Update()
    {
        for (int i = 0; i < max_Slots; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                SelectSlot(i);
                break;
            }
        }
        
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0)
        {
            int newSlot = current_Selected_Slot;
            if (scroll > 0)
                newSlot = (newSlot - 1 + max_Slots) % max_Slots;
            else if (scroll < 0)
                newSlot = (newSlot + 1) % max_Slots;
            SelectSlot(newSlot);
        }
    }
    
    public void SelectSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= max_Slots) return;
        
        SaveCurrentWeaponAmmo();
        
        // Destroy all current weapon instances
        for (int i = 0; i < currentWeaponInstances.Length; i++)
        {
            if (currentWeaponInstances[i] != null)
            {
                Destroy(currentWeaponInstances[i]);
                currentWeaponInstances[i] = null;
                if (i < weaponInstanceSlots.Length)
                    weaponInstanceSlots[i] = -1;
            }
        }
        
        // Equip new weapon if exists and within bounds
        if (slotIndex < weaponItemData.Length && weaponItemData[slotIndex] != null)
        {
            Item_Data itemData = weaponItemData[slotIndex];
            if (itemData != null && itemData.equipment_Prefab != null)
            {
                GameObject newWeapon = Instantiate(itemData.equipment_Prefab, weaponParent);
                newWeapon.transform.localPosition = Vector3.zero;
                newWeapon.transform.localRotation = Quaternion.identity;
                
                if (slotIndex < currentWeaponInstances.Length)
                {
                    currentWeaponInstances[slotIndex] = newWeapon;
                    if (slotIndex < weaponInstanceSlots.Length)
                        weaponInstanceSlots[slotIndex] = slotIndex;
                }
                
                RestoreWeaponAmmo(slotIndex, newWeapon);
                
                Debug.Log($"Equipped: {itemData.item_Name}");
            }
        }
        else
        {
            Debug.Log($"Slot {slotIndex} is empty or has no weapon data");
        }
        
        // Update visual selection
        for (int i = 0; i < slot_Scripts.Count; i++)
        {
            if (slot_Scripts[i] != null)
            {
                slot_Scripts[i].SetSelected(i == slotIndex);
            }
        }
        
        current_Selected_Slot = slotIndex;
        UpdateUIAfterSwitch();
    }
    
    void SaveCurrentWeaponAmmo()
    {
        if (current_Selected_Slot < 0 || current_Selected_Slot >= currentWeaponInstances.Length)
            return;
            
        GameObject currentWeapon = currentWeaponInstances[current_Selected_Slot];
        if (currentWeapon != null)
        {
            MonoBehaviour[] scripts = currentWeapon.GetComponents<MonoBehaviour>();
            foreach (MonoBehaviour script in scripts)
            {
                FieldInfo currentAmmoField = script?.GetType().GetField("currentEnhancedAmmo", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (currentAmmoField != null)
                {
                    int currentAmmo = (int)currentAmmoField.GetValue(script);
                    persistentAmmoCounts[current_Selected_Slot] = currentAmmo;
                    SaveAmmoCount(current_Selected_Slot);
                    break;
                }
            }
        }
    }
    
    void RestoreWeaponAmmo(int slotIndex, GameObject weaponInstance)
    {
        if (!persistentAmmoCounts.ContainsKey(slotIndex)) return;
        
        MonoBehaviour[] scripts = weaponInstance.GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour script in scripts)
        {
            MethodInfo setAmmoMethod = script?.GetType().GetMethod("SetCurrentAmmo", BindingFlags.Public | BindingFlags.Instance);
            if (setAmmoMethod != null)
            {
                setAmmoMethod.Invoke(script, new object[] { persistentAmmoCounts[slotIndex] });
                break;
            }
            
            FieldInfo currentAmmoField = script?.GetType().GetField("currentEnhancedAmmo", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (currentAmmoField != null)
            {
                currentAmmoField.SetValue(script, persistentAmmoCounts[slotIndex]);
                break;
            }
        }
    }
    
    void UpdateUIAfterSwitch()
    {
        Game_UI gameUI = FindAnyObjectByType<Game_UI>();
        if (gameUI != null)
        {
            var updateMethod = gameUI.GetType().GetMethod("UpdateAmmoUI", BindingFlags.NonPublic | BindingFlags.Instance);
            updateMethod?.Invoke(gameUI, null);
        }
    }
    
    public int GetSelectedSlot()
    {
        return current_Selected_Slot;
    }
    
    public GameObject GetCurrentWeapon()
    {
        if (current_Selected_Slot >= 0 && current_Selected_Slot < currentWeaponInstances.Length)
            return currentWeaponInstances[current_Selected_Slot];
        return null;
    }
    
    public void RefreshSlotVisuals()
    {
        for (int i = 0; i < max_Slots && i < slot_Scripts.Count; i++)
        {
            if (slot_Scripts[i] != null)
            {
                string weaponName = GetWeaponName(i);
                Sprite weaponIcon = GetWeaponIcon(i);
                
                if (slot_Scripts[i].slot_Name != null)
                {
                    slot_Scripts[i].slot_Name.text = weaponName;
                }
                
                if (slot_Scripts[i].slot_Icon != null)
                {
                    if (weaponIcon != null)
                    {
                        slot_Scripts[i].slot_Icon.sprite = weaponIcon;
                    }
                    else
                    {
                        slot_Scripts[i].slot_Icon.sprite = null;
                    }
                }
            }
        }
        
        Debug.Log("Hotbar slot visuals refreshed!");
    }
    
    public void RefreshCurrentWeapon()
    {
        RefreshSlotVisuals();
        SelectSlot(current_Selected_Slot);
    }
    
    // For Inventory_Manager compatibility
    public Item_Data[] weaponItemData_ForInventory
    {
        get { return weaponItemData; }
        set { weaponItemData = value; }
    }
}