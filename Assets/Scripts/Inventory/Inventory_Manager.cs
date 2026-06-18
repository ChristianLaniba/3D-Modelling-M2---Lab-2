using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Reflection;

public class Inventory_Manager : MonoBehaviour
{
    [Header("Grid Settings")]
    public int rows = 4;
    public int columns = 8;
    
    [Header("Slot References")]
    public GameObject weaponSlotPrefab;
    public GameObject inventorySlotPrefab;
    public Transform topRowParent;
    public Transform gridParent;
    
    [Header("Trash Slot")]
    public Trash_Slot trashSlot;
    
    [Header("Tooltip")]
    public Item_Tooltip itemTooltip;
    
    [Header("Drop Settings")]
    public GameObject itemPickupPrefab;
    
    [Header("Hotbar Links")]
    public Hotbar_UI hotbar;
    
    [Header("Health Potion Slot")]
    public HealthPotion_Slot healthPotionSlot;
    
    [Header("UI")]
    public TextMeshProUGUI selectedItemName;
    public TextMeshProUGUI selectedItemType;
    
    // Events for UI updates
    public System.Action<int, float> OnPotionSlotChanged;
    public System.Action<int> OnPotionCountChanged;
    
    // Held item display
    private Image heldItemIcon;
    private TextMeshProUGUI heldItemStackText;
    private GameObject heldItemDisplayObject;
    private Canvas parentCanvas;
    
    private List<Weapon_Slot> weaponSlots = new List<Weapon_Slot>();
    private List<Inventory_Slot> inventorySlots = new List<Inventory_Slot>();
    private Weapon_Slot selectedWeaponSlot;
    private Inventory_Slot selectedInventorySlot;
    
    // Storage for inventory items
    private Dictionary<int, string> inventoryItemNames = new Dictionary<int, string>();
    private Dictionary<int, Sprite> inventoryItemIcons = new Dictionary<int, Sprite>();
    private Dictionary<int, int> inventoryStacks = new Dictionary<int, int>();
    private Dictionary<int, Item_Data> inventoryItemData = new Dictionary<int, Item_Data>();
    
    // Store weapon data for inventory slots
    private Dictionary<int, string> inventoryWeaponNames = new Dictionary<int, string>();
    private Dictionary<int, Sprite> inventoryWeaponIcons = new Dictionary<int, Sprite>();
    private Dictionary<int, Item_Data> inventoryWeaponData = new Dictionary<int, Item_Data>();
    
    // Store weapon Item_Data for weapon slots
    private Dictionary<int, Item_Data> weaponSlotItemData = new Dictionary<int, Item_Data>();
    
    // Health potion storage
    private Item_Data healthPotionItemData;
    private int healthPotionStack = 0;
    
    // Held item system
    private string heldItemName = null;
    private Sprite heldItemIconSprite = null;
    private int heldItemStack = 0;
    private GameObject heldWeaponPrefab = null;
    private bool isHeldItemWeapon = false;
    private Item_Data heldItemData = null;
    
    // Store original slot info for returning items when closing inventory
    private int originalSlotIndex = -1;
    private bool originalSlotIsWeaponSlot = false;
    private int originalWeaponSlotIndex = -1;
    
    // Trash storage
    private Item_Data trashItemData = null;
    private GameObject trashWeaponPrefab = null;  // Add this line
    
    private const int NUM_WEAPON_SLOTS = 4;
    
    void Start()
    {
        Canvas canvas = GetComponent<Canvas>();
        if (canvas == null)
        {
            canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;
        }
        else
        {
            canvas.sortingOrder = 1000;
        }

        CreateInventoryGrid();
        CreateHeldItemDisplay();
        
        if (trashSlot != null)
        {
            trashSlot.Initialize(this);
        }
        
        if (healthPotionSlot != null)
        {
            healthPotionSlot.Initialize(this);
        }
        
        Invoke(nameof(SyncWithHotbar), 0.1f);
    }
    
    void SyncWithHotbar()
    {
        if (hotbar != null)
        {
            SyncWeaponSlotsWithHotbar();
            SyncHotbarFromWeaponSlots();
        }
        RefreshAllSlots();
    }
    
    void CreateHeldItemDisplay()
    {
        parentCanvas = GetComponentInParent<Canvas>();
        if (parentCanvas == null)
        {
            parentCanvas = FindAnyObjectByType<Canvas>();
        }
        
        if (parentCanvas == null) return;
        
        heldItemDisplayObject = new GameObject("HeldItemDisplay");
        heldItemDisplayObject.transform.SetParent(parentCanvas.transform, false);
        heldItemDisplayObject.transform.SetAsLastSibling();
        
        RectTransform iconRect = heldItemDisplayObject.AddComponent<RectTransform>();
        iconRect.sizeDelta = new Vector2(100, 100);
        iconRect.anchorMin = new Vector2(0, 0);
        iconRect.anchorMax = new Vector2(0, 0);
        iconRect.pivot = new Vector2(0.5f, 0.5f);
        
        heldItemIcon = heldItemDisplayObject.AddComponent<Image>();
        heldItemIcon.raycastTarget = false;
        heldItemIcon.color = new Color(1, 1, 1, 0.9f);
        
        GameObject textObj = new GameObject("StackText");
        textObj.transform.SetParent(heldItemDisplayObject.transform, false);
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = new Vector2(1, 0);
        textRect.anchorMax = new Vector2(1, 0);
        textRect.pivot = new Vector2(1, 0);
        textRect.anchoredPosition = new Vector2(-10, 10);
        textRect.sizeDelta = new Vector2(50, 30);
        
        heldItemStackText = textObj.AddComponent<TextMeshProUGUI>();
        heldItemStackText.fontSize = 24;
        heldItemStackText.color = Color.yellow;
        heldItemStackText.alignment = TextAlignmentOptions.Right;
        heldItemStackText.fontStyle = FontStyles.Bold;
        
        heldItemDisplayObject.SetActive(false);
    }
    
    void Update()
    {
        if (heldItemDisplayObject != null && heldItemDisplayObject.activeSelf && !string.IsNullOrEmpty(heldItemName))
        {
            heldItemDisplayObject.transform.position = Input.mousePosition + new Vector3(15, -15, 0);
        }
    }
    
    void UpdateHeldItemDisplay()
    {
        if (heldItemIcon == null) return;
        
        if (!string.IsNullOrEmpty(heldItemName) && heldItemIconSprite != null)
        {
            heldItemIcon.sprite = heldItemIconSprite;
            heldItemIcon.color = new Color(1, 1, 1, 0.9f);
            heldItemDisplayObject.SetActive(true);
            
            if (heldItemStackText != null)
            {
                if (heldItemStack > 1)
                {
                    heldItemStackText.text = heldItemStack.ToString();
                    heldItemStackText.gameObject.SetActive(true);
                }
                else
                {
                    heldItemStackText.text = "";
                    heldItemStackText.gameObject.SetActive(false);
                }
            }
        }
        else
        {
            heldItemDisplayObject.SetActive(false);
        }
    }
    
    void ClearHeldItem()
    {
        heldItemName = null;
        heldItemIconSprite = null;
        heldItemStack = 0;
        heldWeaponPrefab = null;
        isHeldItemWeapon = false;
        heldItemData = null;
        UpdateHeldItemDisplay();
    }
    
    void ResetOriginalSlotTracking()
    {
        originalSlotIndex = -1;
        originalWeaponSlotIndex = -1;
        originalSlotIsWeaponSlot = false;
    }
    
    void CreateInventoryGrid()
    {
        for (int i = 0; i < NUM_WEAPON_SLOTS; i++)
        {
            GameObject slotObj = Instantiate(weaponSlotPrefab, topRowParent);
            Weapon_Slot slot = slotObj.GetComponent<Weapon_Slot>();
            
            if (slot.itemIcon == null)
            {
                Transform icon = slotObj.transform.Find("Inventory Icon");
                if (icon != null) slot.itemIcon = icon.GetComponent<Image>();
            }
            if (slot.weaponNameText == null)
            {
                Transform nameText = slotObj.transform.Find("Weapon Name Text");
                if (nameText != null) slot.weaponNameText = nameText.GetComponent<TextMeshProUGUI>();
            }
            if (slot.slotBackground == null)
                slot.slotBackground = slotObj.GetComponent<Image>();
            
            slot.Initialize(i, this);
            weaponSlots.Add(slot);
        }
        
        int totalInventorySlots = rows * columns;
        for (int i = 0; i < totalInventorySlots; i++)
        {
            GameObject slotObj = Instantiate(inventorySlotPrefab, gridParent);
            Inventory_Slot slot = slotObj.GetComponent<Inventory_Slot>();
            
            if (slot.itemIcon == null)
            {
                Transform icon = slotObj.transform.Find("Inventory Icon");
                if (icon != null) slot.itemIcon = icon.GetComponent<Image>();
            }
            if (slot.itemNameText == null)
            {
                Transform nameText = slotObj.transform.Find("Inventory Item Name");
                if (nameText != null) slot.itemNameText = nameText.GetComponent<TextMeshProUGUI>();
            }
            if (slot.stackText == null)
            {
                Transform stack = slotObj.transform.Find("Inventory Stack Text");
                if (stack != null) slot.stackText = stack.GetComponent<TextMeshProUGUI>();
                if (slot.stackText != null) slot.stackText.enabled = true;
            }
            if (slot.slotBackground == null)
                slot.slotBackground = slotObj.GetComponent<Image>();
            
            slot.Initialize(i, this);
            inventorySlots.Add(slot);
        }
    }
    
    // ============ TOOLTIP METHODS ============
    
    public void ShowItemTooltip(Item_Data itemData, int stackSize = 1)
    {
        if (itemTooltip != null && itemData != null)
        {
            itemTooltip.ShowItemDetails(itemData, stackSize);
        }
    }
    
    public void ShowItemTooltipFallback(string itemName, Sprite itemIcon, bool isWeapon)
    {
        if (itemTooltip != null)
        {
            itemTooltip.ShowFallbackDetails(itemName, itemIcon, isWeapon);
        }
    }
    
    public void ShowWeaponTooltip(string weaponName, Sprite weaponIcon)
    {
        if (itemTooltip != null)
        {
            itemTooltip.ShowFallbackDetails(weaponName, weaponIcon, true);
        }
    }
    
    public void ShowTrashTooltip(string itemName, Sprite itemIcon)
    {
        if (itemTooltip != null)
        {
            itemTooltip.ShowFallbackDetails(itemName, itemIcon, false);
        }
    }
    
    public void HideItemTooltip()
    {
        if (itemTooltip != null)
        {
            itemTooltip.ClearTooltip();
        }
    }
    
    // ============ HEALTH POTION SLOT METHODS ============
    
    public void OnHealthPotionSlotClick(HealthPotion_Slot slot)
    {
        if (string.IsNullOrEmpty(heldItemName))
        {
            if (!slot.IsEmpty())
            {
                heldItemName = slot.GetPotionName();
                heldItemIconSprite = slot.GetPotionIcon();
                heldItemStack = slot.GetStackSize();
                heldItemData = slot.GetPotionData();
                isHeldItemWeapon = false;
                
                healthPotionItemData = null;
                healthPotionStack = 0;
                slot.ClearSlot();
                
                UpdateHeldItemDisplay();
                OnPotionSlotChanged?.Invoke(0, 0f);
                Debug.Log($"Took {heldItemName} x{heldItemStack} from health potion slot");
            }
        }
        else
        {
            if (heldItemData != null && heldItemData.item_Type == Item_Data.Item_Type.Consumable && heldItemData.health_Restore > 0)
            {
                if (!slot.IsEmpty())
                {
                    if (slot.GetPotionData() == heldItemData)
                    {
                        int currentStack = slot.GetStackSize();
                        int maxStack = heldItemData.max_Stack_Size;
                        int spaceLeft = maxStack - currentStack;
                        
                        if (spaceLeft > 0)
                        {
                            int amountToAdd = Mathf.Min(heldItemStack, spaceLeft);
                            int newStack = currentStack + amountToAdd;
                            
                            slot.SetSlot(heldItemData, newStack);
                            healthPotionItemData = heldItemData;
                            healthPotionStack = newStack;
                            
                            heldItemStack -= amountToAdd;
                            if (heldItemStack <= 0)
                            {
                                ClearHeldItem();
                            }
                            else
                            {
                                UpdateHeldItemDisplay();
                            }
                            
                            OnPotionSlotChanged?.Invoke(newStack, 0f);
                            Debug.Log($"Added {amountToAdd} potions to slot. Now: {newStack}");
                        }
                        else
                        {
                            Debug.Log("Health potion slot is full!");
                        }
                    }
                    else
                    {
                        Item_Data existingData = slot.GetPotionData();
                        int existingStack = slot.GetStackSize();
                        
                        slot.SetSlot(heldItemData, heldItemStack);
                        healthPotionItemData = heldItemData;
                        healthPotionStack = heldItemStack;
                        
                        heldItemData = existingData;
                        heldItemName = existingData != null ? existingData.item_Name : null;
                        heldItemIconSprite = existingData != null ? existingData.item_Icon : null;
                        heldItemStack = existingStack;
                        isHeldItemWeapon = false;
                        UpdateHeldItemDisplay();
                        
                        OnPotionSlotChanged?.Invoke(healthPotionStack, 0f);
                        Debug.Log("Swapped potions");
                    }
                }
                else
                {
                    slot.SetSlot(heldItemData, heldItemStack);
                    healthPotionItemData = heldItemData;
                    healthPotionStack = heldItemStack;
                    ClearHeldItem();
                    
                    OnPotionSlotChanged?.Invoke(healthPotionStack, 0f);
                    Debug.Log($"Placed {heldItemName} x{heldItemStack} in health potion slot");
                }
            }
            else
            {
                Debug.Log("Only health potions can be placed in the health potion slot!");
            }
        }
        
        RefreshAllSlots();
    }
    
    public void UpdateHealthPotionSlot(Item_Data potionData, int stackSize)
    {
        healthPotionItemData = potionData;
        healthPotionStack = stackSize;
    }
    
    public bool TryAddToHealthPotionSlot(Item_Data potionData, int amount)
    {
        if (potionData == null) return false;
        if (potionData.item_Type != Item_Data.Item_Type.Consumable) return false;
        if (potionData.health_Restore <= 0) return false;
        
        if (healthPotionItemData == null || healthPotionStack <= 0)
        {
            healthPotionItemData = potionData;
            healthPotionStack = amount;
            
            if (healthPotionSlot != null)
            {
                healthPotionSlot.SetSlot(potionData, amount);
            }
            
            OnPotionCountChanged?.Invoke(healthPotionStack);
            OnPotionSlotChanged?.Invoke(healthPotionStack, 0f);
            
            Debug.Log($"Placed {amount} {potionData.item_Name} in health potion slot (was empty)");
            return true;
        }
        
        if (healthPotionItemData == potionData)
        {
            int maxStack = potionData.max_Stack_Size;
            int spaceLeft = maxStack - healthPotionStack;
            
            if (spaceLeft > 0)
            {
                int amountToAdd = Mathf.Min(amount, spaceLeft);
                healthPotionStack += amountToAdd;
                
                if (healthPotionSlot != null)
                {
                    healthPotionSlot.SetSlot(potionData, healthPotionStack);
                }
                
                OnPotionCountChanged?.Invoke(healthPotionStack);
                OnPotionSlotChanged?.Invoke(healthPotionStack, 0f);
                
                int remaining = amount - amountToAdd;
                if (remaining > 0)
                {
                    AddItem(potionData, remaining);
                    Debug.Log($"Added {amountToAdd} to health potion slot ({healthPotionStack}/{maxStack}), {remaining} went to inventory");
                }
                else
                {
                    Debug.Log($"Added {amountToAdd} to health potion slot ({healthPotionStack}/{maxStack})");
                }
                return true;
            }
            else
            {
                Debug.Log($"Health potion slot is full ({healthPotionStack}/{maxStack})");
                return false;
            }
        }
        
        Debug.Log($"Health potion slot already has {healthPotionItemData.item_Name}, adding {potionData.item_Name} to inventory instead");
        return false;
    }
    
    public void UseHealthPotion()
    {
        if (healthPotionStack <= 0) return;
        
        healthPotionStack--;
        
        if (healthPotionStack <= 0)
        {
            healthPotionItemData = null;
            if (healthPotionSlot != null)
            {
                healthPotionSlot.ClearSlot();
            }
        }
        else if (healthPotionSlot != null)
        {
            healthPotionSlot.SetSlot(healthPotionItemData, healthPotionStack);
        }
        
        OnPotionCountChanged?.Invoke(healthPotionStack);
        OnPotionSlotChanged?.Invoke(healthPotionStack, 1f);
        
        Debug.Log($"Health potion used! {healthPotionStack} remaining.");
    }
    
    public Item_Data GetHealthPotionData()
    {
        return healthPotionItemData;
    }
    
    public int GetHealthPotionStack()
    {
        return healthPotionStack;
    }
    
    // ============ RETURN HELD ITEM ON CLOSE ============
    
    public void ReturnHeldItemToOriginalSlot()
    {
        if (string.IsNullOrEmpty(heldItemName))
            return;
        
        Debug.Log($"Returning held item {heldItemName} to original slot");
        
        if (originalWeaponSlotIndex >= 0 && originalWeaponSlotIndex < weaponSlots.Count)
        {
            Weapon_Slot targetSlot = weaponSlots[originalWeaponSlotIndex];
            
            if (targetSlot.IsEmpty())
            {
                if (heldItemData != null)
                {
                    targetSlot.SetSlot(heldItemData);
                    weaponSlotItemData[originalWeaponSlotIndex] = heldItemData;
                }
                else
                {
                    targetSlot.SetSlot(heldItemName, heldItemIconSprite);
                }
                ClearHeldItem();
                ResetOriginalSlotTracking();
                RefreshAllSlots();
                SyncHotbarFromWeaponSlots();
                return;
            }
        }
        
        if (originalSlotIndex >= 0 && originalSlotIndex < inventorySlots.Count)
        {
            Inventory_Slot targetSlot = inventorySlots[originalSlotIndex];
            
            if (targetSlot.IsEmpty())
            {
                if (isHeldItemWeapon)
                {
                    if (heldItemData != null)
                    {
                        targetSlot.SetSlotWithData(heldItemData, 1);
                        inventoryWeaponData[originalSlotIndex] = heldItemData;
                    }
                    else
                    {
                        targetSlot.SetSlotAsWeapon(heldItemName, heldItemIconSprite);
                    }
                    inventoryWeaponNames[originalSlotIndex] = heldItemName;
                    inventoryWeaponIcons[originalSlotIndex] = heldItemIconSprite;
                }
                else
                {
                    if (heldItemData != null)
                        targetSlot.SetSlotWithData(heldItemData, heldItemStack);
                    else
                        targetSlot.SetSlot(heldItemName, heldItemIconSprite, heldItemStack);
                    
                    inventoryItemNames[originalSlotIndex] = heldItemName;
                    inventoryItemIcons[originalSlotIndex] = heldItemIconSprite;
                    inventoryStacks[originalSlotIndex] = heldItemStack;
                    if (heldItemData != null) inventoryItemData[originalSlotIndex] = heldItemData;
                }
                ClearHeldItem();
                ResetOriginalSlotTracking();
                RefreshAllSlots();
                SyncHotbarFromWeaponSlots();
                return;
            }
        }
        
        for (int i = 0; i < weaponSlots.Count; i++)
        {
            if (weaponSlots[i].IsEmpty())
            {
                if (heldItemData != null)
                {
                    weaponSlots[i].SetSlot(heldItemData);
                    weaponSlotItemData[i] = heldItemData;
                }
                else
                {
                    weaponSlots[i].SetSlot(heldItemName, heldItemIconSprite);
                }
                ClearHeldItem();
                ResetOriginalSlotTracking();
                RefreshAllSlots();
                SyncHotbarFromWeaponSlots();
                return;
            }
        }
        
        for (int i = 0; i < inventorySlots.Count; i++)
        {
            if (inventorySlots[i].IsEmpty())
            {
                if (isHeldItemWeapon)
                {
                    if (heldItemData != null)
                    {
                        inventorySlots[i].SetSlotWithData(heldItemData, 1);
                        inventoryWeaponData[i] = heldItemData;
                    }
                    else
                    {
                        inventorySlots[i].SetSlotAsWeapon(heldItemName, heldItemIconSprite);
                    }
                    inventoryWeaponNames[i] = heldItemName;
                    inventoryWeaponIcons[i] = heldItemIconSprite;
                }
                else
                {
                    if (heldItemData != null)
                        inventorySlots[i].SetSlotWithData(heldItemData, heldItemStack);
                    else
                        inventorySlots[i].SetSlot(heldItemName, heldItemIconSprite, heldItemStack);
                    
                    inventoryItemNames[i] = heldItemName;
                    inventoryItemIcons[i] = heldItemIconSprite;
                    inventoryStacks[i] = heldItemStack;
                    if (heldItemData != null) inventoryItemData[i] = heldItemData;
                }
                ClearHeldItem();
                ResetOriginalSlotTracking();
                RefreshAllSlots();
                SyncHotbarFromWeaponSlots();
                return;
            }
        }
        
        DropHeldItemOnGround();
        ResetOriginalSlotTracking();
    }
    
    void DropHeldItemOnGround()
    {
        if (string.IsNullOrEmpty(heldItemName))
            return;
        
        Debug.Log($"Dropping {heldItemName} on ground");
        
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            ClearHeldItem();
            return;
        }
        
        if (itemPickupPrefab == null)
        {
            Debug.LogWarning("No itemPickupPrefab assigned! Cannot drop item on ground.");
            ClearHeldItem();
            return;
        }
        
        Vector3 dropPosition = player.transform.position + player.transform.forward * 1.5f + Vector3.up * 0.5f;
        GameObject droppedItem = Instantiate(itemPickupPrefab, dropPosition, Quaternion.identity);
        Item_Pickup pickup = droppedItem.GetComponent<Item_Pickup>();
        
        if (pickup != null)
        {
            if (heldItemData != null)
            {
                pickup.itemData = heldItemData;
                pickup.amount = isHeldItemWeapon ? 1 : heldItemStack;
            }
            else
            {
                Debug.LogWarning("Cannot drop item: No Item_Data available");
                Destroy(droppedItem);
                ClearHeldItem();
                return;
            }
            
            Rigidbody rb = droppedItem.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 randomForce = new Vector3(Random.Range(-2f, 2f), 2f, Random.Range(-2f, 2f));
                rb.AddForce(randomForce, ForceMode.Impulse);
            }
        }
        
        ClearHeldItem();
    }
    
    // ============ WEAPON SLOT HANDLING ============
    
    public void OnWeaponSlotLeftClick(Weapon_Slot slot)
    {
        if (selectedWeaponSlot != null)
            selectedWeaponSlot.SetSelected(false);
        if (selectedInventorySlot != null)
            selectedInventorySlot.SetSelected(false);
        
        selectedWeaponSlot = slot;
        selectedWeaponSlot.SetSelected(true);
        selectedInventorySlot = null;
        
        Item_Data weaponData = slot.GetWeaponData();
        string weaponName = slot.GetWeaponName();
        
        if (weaponData != null)
        {
            if (selectedItemName != null)
                selectedItemName.text = weaponData.item_Name;
            if (selectedItemType != null)
                selectedItemType.text = "Weapon";
        }
        else if (!string.IsNullOrEmpty(weaponName))
        {
            if (selectedItemName != null)
                selectedItemName.text = weaponName;
            if (selectedItemType != null)
                selectedItemType.text = "Weapon";
        }
        else
        {
            if (selectedItemName != null)
                selectedItemName.text = "Empty";
            if (selectedItemType != null)
                selectedItemType.text = "";
        }
        
        if (string.IsNullOrEmpty(heldItemName))
        {
            if (weaponData != null)
            {
                originalWeaponSlotIndex = slot.slotIndex;
                originalSlotIndex = -1;
                
                heldItemName = weaponData.item_Name;
                heldItemIconSprite = weaponData.item_Icon;
                heldItemStack = 1;
                heldWeaponPrefab = weaponData.equipment_Prefab;
                heldItemData = weaponData;
                isHeldItemWeapon = true;
                
                slot.ClearSlot();
                weaponSlotItemData.Remove(slot.slotIndex);
                
                UpdateHeldItemDisplay();
                SyncHotbarFromWeaponSlots();
            }
            else if (!string.IsNullOrEmpty(weaponName))
            {
                originalWeaponSlotIndex = slot.slotIndex;
                originalSlotIndex = -1;
                
                heldItemName = weaponName;
                heldItemIconSprite = slot.GetWeaponIcon();
                heldItemStack = 1;
                heldWeaponPrefab = null;
                heldItemData = null;
                isHeldItemWeapon = true;
                
                slot.ClearSlot();
                
                UpdateHeldItemDisplay();
                SyncHotbarFromWeaponSlots();
            }
        }
        else
        {
            TryPlaceHeldItemInWeaponSlot(slot);
        }
        
        RefreshAllSlots();
    }
    
    public void OnWeaponSlotRightClick(Weapon_Slot slot)
    {
        OnWeaponSlotLeftClick(slot);
    }
    
    void TryPlaceHeldItemInWeaponSlot(Weapon_Slot slot)
    {
        if (string.IsNullOrEmpty(heldItemName)) return;
        
        if (!isHeldItemWeapon)
        {
            Debug.Log("Can only place weapons in weapon slots!");
            return;
        }
        
        Item_Data existingWeaponData = slot.GetWeaponData();
        
        if (existingWeaponData != null)
        {
            Sprite existingIcon = slot.GetWeaponIcon();
            string existingName = slot.GetWeaponName();
            Item_Data existingItemData = existingWeaponData;
            
            if (heldItemData != null)
            {
                slot.SetSlot(heldItemData);
                weaponSlotItemData[slot.slotIndex] = heldItemData;
            }
            else
            {
                slot.SetSlot(heldItemName, heldItemIconSprite);
            }
            
            heldItemName = existingName;
            heldItemIconSprite = existingIcon;
            heldItemStack = 1;
            heldWeaponPrefab = existingItemData != null ? existingItemData.equipment_Prefab : null;
            heldItemData = existingItemData;
            isHeldItemWeapon = true;
            UpdateHeldItemDisplay();
        }
        else
        {
            if (heldItemData != null)
            {
                slot.SetSlot(heldItemData);
                weaponSlotItemData[slot.slotIndex] = heldItemData;
            }
            else
            {
                slot.SetSlot(heldItemName, heldItemIconSprite);
            }
            ClearHeldItem();
            ResetOriginalSlotTracking();
        }
        
        SyncHotbarFromWeaponSlots();
        RefreshAllSlots();
    }
    
    // ============ INVENTORY SLOT HANDLING ============
    
    public void OnInventorySlotLeftClick(Inventory_Slot slot)
    {
        if (selectedWeaponSlot != null)
            selectedWeaponSlot.SetSelected(false);
        if (selectedInventorySlot != null)
            selectedInventorySlot.SetSelected(false);
        
        selectedInventorySlot = slot;
        selectedInventorySlot.SetSelected(true);
        selectedWeaponSlot = null;
        
        string itemName = slot.GetItemName();
        if (!string.IsNullOrEmpty(itemName))
        {
            if (selectedItemName != null)
                selectedItemName.text = itemName;
            
            if (inventoryWeaponData.ContainsKey(slot.slotIndex))
                selectedItemType.text = "Weapon";
            else
                selectedItemType.text = "Material";
        }
        else
        {
            if (selectedItemName != null)
                selectedItemName.text = "Empty";
            if (selectedItemType != null)
                selectedItemType.text = "";
        }
        
        if (string.IsNullOrEmpty(heldItemName))
        {
            if (!string.IsNullOrEmpty(itemName))
            {
                originalSlotIndex = slot.slotIndex;
                originalWeaponSlotIndex = -1;
                originalSlotIsWeaponSlot = inventoryWeaponData.ContainsKey(slot.slotIndex);
                
                heldItemName = itemName;
                heldItemIconSprite = slot.GetItemIcon();
                
                if (inventoryWeaponData.ContainsKey(slot.slotIndex))
                {
                    heldItemStack = 1;
                    heldItemData = inventoryWeaponData[slot.slotIndex];
                    heldWeaponPrefab = heldItemData != null ? heldItemData.equipment_Prefab : null;
                    isHeldItemWeapon = true;
                    
                    inventoryWeaponData.Remove(slot.slotIndex);
                    inventoryWeaponNames.Remove(slot.slotIndex);
                    inventoryWeaponIcons.Remove(slot.slotIndex);
                }
                else
                {
                    heldItemStack = slot.GetStackSize();
                    heldWeaponPrefab = null;
                    heldItemData = inventoryItemData.ContainsKey(slot.slotIndex) ? inventoryItemData[slot.slotIndex] : null;
                    isHeldItemWeapon = false;
                    
                    inventoryItemNames.Remove(slot.slotIndex);
                    inventoryItemIcons.Remove(slot.slotIndex);
                    inventoryStacks.Remove(slot.slotIndex);
                    inventoryItemData.Remove(slot.slotIndex);
                }
                
                slot.ClearSlot();
                UpdateHeldItemDisplay();
            }
        }
        else
        {
            if (heldItemName == itemName && !isHeldItemWeapon && !inventoryWeaponData.ContainsKey(slot.slotIndex))
            {
                int currentStack = slot.GetStackSize();
                int maxStack = 99;
                int spaceLeft = maxStack - currentStack;
                
                if (spaceLeft > 0)
                {
                    int amountToMove = Mathf.Min(heldItemStack, spaceLeft);
                    int newStack = currentStack + amountToMove;
                    
                    if (inventoryItemData.ContainsKey(slot.slotIndex))
                        slot.SetSlotWithData(inventoryItemData[slot.slotIndex], newStack);
                    else
                        slot.SetSlot(itemName, slot.GetItemIcon(), newStack);
                    
                    inventoryStacks[slot.slotIndex] = newStack;
                    
                    heldItemStack -= amountToMove;
                    if (heldItemStack <= 0)
                    {
                        ClearHeldItem();
                        ResetOriginalSlotTracking();
                    }
                    else
                    {
                        UpdateHeldItemDisplay();
                    }
                }
            }
            else
            {
                TryPlaceHeldItemInInventorySlot(slot);
            }
        }
        
        RefreshAllSlots();
    }
    
    public void OnInventorySlotRightClick(Inventory_Slot slot)
    {
        if (selectedWeaponSlot != null)
            selectedWeaponSlot.SetSelected(false);
        if (selectedInventorySlot != null)
            selectedInventorySlot.SetSelected(false);
        
        selectedInventorySlot = slot;
        selectedInventorySlot.SetSelected(true);
        selectedWeaponSlot = null;
        
        string itemName = slot.GetItemName();
        
        if (!string.IsNullOrEmpty(itemName))
        {
            if (selectedItemName != null)
                selectedItemName.text = itemName;
            
            if (inventoryWeaponData.ContainsKey(slot.slotIndex))
                selectedItemType.text = "Weapon";
            else
                selectedItemType.text = "Material";
        }
        else
        {
            if (selectedItemName != null)
                selectedItemName.text = "Empty";
            if (selectedItemType != null)
                selectedItemType.text = "";
        }
        
        if (string.IsNullOrEmpty(heldItemName))
        {
            if (!string.IsNullOrEmpty(itemName))
            {
                originalSlotIndex = slot.slotIndex;
                originalWeaponSlotIndex = -1;
                originalSlotIsWeaponSlot = inventoryWeaponData.ContainsKey(slot.slotIndex);
                
                if (inventoryWeaponData.ContainsKey(slot.slotIndex))
                {
                    heldItemName = itemName;
                    heldItemIconSprite = slot.GetItemIcon();
                    heldItemStack = 1;
                    heldItemData = inventoryWeaponData[slot.slotIndex];
                    heldWeaponPrefab = heldItemData != null ? heldItemData.equipment_Prefab : null;
                    isHeldItemWeapon = true;
                    
                    inventoryWeaponData.Remove(slot.slotIndex);
                    inventoryWeaponNames.Remove(slot.slotIndex);
                    inventoryWeaponIcons.Remove(slot.slotIndex);
                    slot.ClearSlot();
                    
                    UpdateHeldItemDisplay();
                }
                else
                {
                    int currentStack = slot.GetStackSize();
                    if (currentStack > 0)
                    {
                        heldItemName = itemName;
                        heldItemIconSprite = slot.GetItemIcon();
                        heldItemStack = 1;
                        heldWeaponPrefab = null;
                        heldItemData = inventoryItemData.ContainsKey(slot.slotIndex) ? inventoryItemData[slot.slotIndex] : null;
                        isHeldItemWeapon = false;
                        
                        int remaining = currentStack - 1;
                        if (remaining > 0)
                        {
                            inventoryStacks[slot.slotIndex] = remaining;
                            if (inventoryItemData.ContainsKey(slot.slotIndex))
                                slot.SetSlotWithData(inventoryItemData[slot.slotIndex], remaining);
                            else
                                slot.SetSlot(itemName, slot.GetItemIcon(), remaining);
                        }
                        else
                        {
                            inventoryItemNames.Remove(slot.slotIndex);
                            inventoryItemIcons.Remove(slot.slotIndex);
                            inventoryStacks.Remove(slot.slotIndex);
                            inventoryItemData.Remove(slot.slotIndex);
                            slot.ClearSlot();
                        }
                        
                        UpdateHeldItemDisplay();
                    }
                }
            }
        }
        else
        {
            if (heldItemName == itemName && !isHeldItemWeapon && !inventoryWeaponData.ContainsKey(slot.slotIndex))
            {
                int currentStack = slot.GetStackSize();
                if (currentStack > 0)
                {
                    heldItemStack++;
                    UpdateHeldItemDisplay();
                    
                    int remaining = currentStack - 1;
                    if (remaining > 0)
                    {
                        inventoryStacks[slot.slotIndex] = remaining;
                        if (inventoryItemData.ContainsKey(slot.slotIndex))
                            slot.SetSlotWithData(inventoryItemData[slot.slotIndex], remaining);
                        else
                            slot.SetSlot(itemName, slot.GetItemIcon(), remaining);
                    }
                    else
                    {
                        inventoryItemNames.Remove(slot.slotIndex);
                        inventoryItemIcons.Remove(slot.slotIndex);
                        inventoryStacks.Remove(slot.slotIndex);
                        inventoryItemData.Remove(slot.slotIndex);
                        slot.ClearSlot();
                    }
                }
            }
            else if (heldItemName == itemName && isHeldItemWeapon && inventoryWeaponData.ContainsKey(slot.slotIndex))
            {
                TryPlaceHeldItemInInventorySlot(slot);
            }
            else if (!string.IsNullOrEmpty(itemName))
            {
                TryPlaceHeldItemInInventorySlot(slot);
            }
            else
            {
                TryPlaceOneHeldItemInInventorySlot(slot);
            }
        }
        
        RefreshAllSlots();
    }
    
    void TryPlaceHeldItemInInventorySlot(Inventory_Slot slot)
    {
        if (string.IsNullOrEmpty(heldItemName)) return;
        
        string existingItem = slot.GetItemName();
        
        if (string.IsNullOrEmpty(existingItem))
        {
            if (isHeldItemWeapon)
            {
                if (heldItemData != null)
                {
                    slot.SetSlotWithData(heldItemData, 1);
                    inventoryWeaponData[slot.slotIndex] = heldItemData;
                }
                else
                {
                    slot.SetSlotAsWeapon(heldItemName, heldItemIconSprite);
                }
                inventoryWeaponNames[slot.slotIndex] = heldItemName;
                inventoryWeaponIcons[slot.slotIndex] = heldItemIconSprite;
            }
            else
            {
                if (heldItemData != null)
                    slot.SetSlotWithData(heldItemData, heldItemStack);
                else
                    slot.SetSlot(heldItemName, heldItemIconSprite, heldItemStack);
                
                inventoryItemNames[slot.slotIndex] = heldItemName;
                inventoryItemIcons[slot.slotIndex] = heldItemIconSprite;
                inventoryStacks[slot.slotIndex] = heldItemStack;
                if (heldItemData != null) inventoryItemData[slot.slotIndex] = heldItemData;
            }
            
            ClearHeldItem();
            ResetOriginalSlotTracking();
        }
        else if (existingItem == heldItemName && !isHeldItemWeapon && !inventoryWeaponData.ContainsKey(slot.slotIndex))
        {
            int currentStack = slot.GetStackSize();
            int maxStack = 99;
            int spaceLeft = maxStack - currentStack;
            
            if (spaceLeft > 0)
            {
                int amountToAdd = Mathf.Min(heldItemStack, spaceLeft);
                int newStack = currentStack + amountToAdd;
                
                if (inventoryItemData.ContainsKey(slot.slotIndex))
                    slot.SetSlotWithData(inventoryItemData[slot.slotIndex], newStack);
                else
                    slot.SetSlot(existingItem, slot.GetItemIcon(), newStack);
                
                inventoryStacks[slot.slotIndex] = newStack;
                
                heldItemStack -= amountToAdd;
                if (heldItemStack <= 0)
                {
                    ClearHeldItem();
                    ResetOriginalSlotTracking();
                }
                else
                {
                    UpdateHeldItemDisplay();
                }
            }
        }
        else
        {
            string existingName = existingItem;
            Sprite existingIcon = slot.GetItemIcon();
            int existingStack = slot.GetStackSize();
            bool existingIsWeapon = inventoryWeaponData.ContainsKey(slot.slotIndex);
            Item_Data existingItemData = null;
            
            if (existingIsWeapon)
            {
                if (inventoryWeaponData.ContainsKey(slot.slotIndex))
                    existingItemData = inventoryWeaponData[slot.slotIndex];
                
                inventoryWeaponData.Remove(slot.slotIndex);
                inventoryWeaponNames.Remove(slot.slotIndex);
                inventoryWeaponIcons.Remove(slot.slotIndex);
            }
            else
            {
                if (inventoryItemData.ContainsKey(slot.slotIndex))
                    existingItemData = inventoryItemData[slot.slotIndex];
                
                inventoryItemNames.Remove(slot.slotIndex);
                inventoryItemIcons.Remove(slot.slotIndex);
                inventoryStacks.Remove(slot.slotIndex);
                inventoryItemData.Remove(slot.slotIndex);
            }
            
            if (isHeldItemWeapon)
            {
                if (heldItemData != null)
                {
                    slot.SetSlotWithData(heldItemData, 1);
                    inventoryWeaponData[slot.slotIndex] = heldItemData;
                }
                else
                {
                    slot.SetSlotAsWeapon(heldItemName, heldItemIconSprite);
                }
                inventoryWeaponNames[slot.slotIndex] = heldItemName;
                inventoryWeaponIcons[slot.slotIndex] = heldItemIconSprite;
            }
            else
            {
                if (heldItemData != null)
                    slot.SetSlotWithData(heldItemData, heldItemStack);
                else
                    slot.SetSlot(heldItemName, heldItemIconSprite, heldItemStack);
                
                inventoryItemNames[slot.slotIndex] = heldItemName;
                inventoryItemIcons[slot.slotIndex] = heldItemIconSprite;
                inventoryStacks[slot.slotIndex] = heldItemStack;
                if (heldItemData != null) inventoryItemData[slot.slotIndex] = heldItemData;
            }
            
            heldItemName = existingName;
            heldItemIconSprite = existingIcon;
            heldItemStack = existingStack;
            heldWeaponPrefab = existingItemData != null ? existingItemData.equipment_Prefab : null;
            heldItemData = existingItemData;
            isHeldItemWeapon = existingIsWeapon;
            UpdateHeldItemDisplay();
        }
    }
    
    void TryPlaceOneHeldItemInInventorySlot(Inventory_Slot slot)
    {
        if (string.IsNullOrEmpty(heldItemName)) return;
        
        string existingItem = slot.GetItemName();
        
        if (string.IsNullOrEmpty(existingItem))
        {
            if (isHeldItemWeapon)
            {
                if (heldItemData != null)
                {
                    slot.SetSlotWithData(heldItemData, 1);
                    inventoryWeaponData[slot.slotIndex] = heldItemData;
                }
                else
                {
                    slot.SetSlotAsWeapon(heldItemName, heldItemIconSprite);
                }
                inventoryWeaponNames[slot.slotIndex] = heldItemName;
                inventoryWeaponIcons[slot.slotIndex] = heldItemIconSprite;
                ClearHeldItem();
                ResetOriginalSlotTracking();
            }
            else
            {
                if (heldItemData != null)
                    slot.SetSlotWithData(heldItemData, 1);
                else
                    slot.SetSlot(heldItemName, heldItemIconSprite, 1);
                
                inventoryItemNames[slot.slotIndex] = heldItemName;
                inventoryItemIcons[slot.slotIndex] = heldItemIconSprite;
                inventoryStacks[slot.slotIndex] = 1;
                if (heldItemData != null) inventoryItemData[slot.slotIndex] = heldItemData;
                
                heldItemStack--;
                if (heldItemStack <= 0)
                {
                    ClearHeldItem();
                    ResetOriginalSlotTracking();
                }
                else
                {
                    UpdateHeldItemDisplay();
                }
            }
        }
        else if (existingItem == heldItemName && !isHeldItemWeapon && !inventoryWeaponData.ContainsKey(slot.slotIndex))
        {
            int currentStack = slot.GetStackSize();
            int maxStack = 99;
            
            if (currentStack < maxStack)
            {
                if (inventoryItemData.ContainsKey(slot.slotIndex))
                    slot.SetSlotWithData(inventoryItemData[slot.slotIndex], currentStack + 1);
                else
                    slot.SetSlot(existingItem, slot.GetItemIcon(), currentStack + 1);
                
                inventoryStacks[slot.slotIndex] = currentStack + 1;
                
                heldItemStack--;
                if (heldItemStack <= 0)
                {
                    ClearHeldItem();
                    ResetOriginalSlotTracking();
                }
                else
                {
                    UpdateHeldItemDisplay();
                }
            }
        }
    }
    
    // ============ TRASH SLOT HANDLING ============
    
    public void OnTrashSlotLeftClick(Trash_Slot slot)
{
    if (string.IsNullOrEmpty(heldItemName))
    {
        // Nothing in hand - take item from trash slot
        if (!string.IsNullOrEmpty(slot.GetItemName()))
        {
            heldItemName = slot.GetItemName();
            heldItemIconSprite = slot.GetItemIcon();
            heldItemStack = slot.GetStackSize();
            
            // CRITICAL FIX: Restore the Item_Data for non-weapons too
            if (trashItemData != null)
            {
                heldItemData = trashItemData;
                isHeldItemWeapon = (trashItemData.item_Type == Item_Data.Item_Type.Weapon);
                
                // Also restore weapon prefab if it's a weapon
                if (isHeldItemWeapon && trashWeaponPrefab != null)
                {
                    heldWeaponPrefab = trashWeaponPrefab;
                }
                else
                {
                    heldWeaponPrefab = null;
                }
                
                // Clear trash data after taking
                trashItemData = null;
                trashWeaponPrefab = null;
            }
            else
            {
                // Fallback: create temporary Item_Data if none stored (should not happen)
                heldItemData = null;
                isHeldItemWeapon = false;
                heldWeaponPrefab = null;
            }
            
            slot.ClearSlot();
            UpdateHeldItemDisplay();
        }
    }
    else
    {
        // Something in hand - DELETE the old trash item and place new one
        if (!string.IsNullOrEmpty(slot.GetItemName()))
        {
            Debug.Log($"Deleted {slot.GetItemName()} from trash slot");
        }
        
        // Store the new item's data in trash
        trashItemData = heldItemData;
        trashWeaponPrefab = isHeldItemWeapon ? heldWeaponPrefab : null;
        
        // Place held item into trash slot (visual only)
        slot.SetSlot(heldItemName, heldItemIconSprite, heldItemStack);
        
        // Clear held item
        ClearHeldItem();
        ResetOriginalSlotTracking();
        
        Debug.Log($"Placed item in trash slot (old item deleted)");
    }
    
    RefreshAllSlots();
}

public void OnTrashSlotRightClick(Trash_Slot slot)
{
    if (string.IsNullOrEmpty(heldItemName))
    {
        // Nothing in hand - take ONE item from trash slot
        if (!string.IsNullOrEmpty(slot.GetItemName()))
        {
            int currentStack = slot.GetStackSize();
            
            if (currentStack > 1)
            {
                // Take ONE item, leave the rest
                heldItemName = slot.GetItemName();
                heldItemIconSprite = slot.GetItemIcon();
                heldItemStack = 1;
                
                // Restore Item_Data for the taken item
                if (trashItemData != null)
                {
                    heldItemData = trashItemData;
                    isHeldItemWeapon = (trashItemData.item_Type == Item_Data.Item_Type.Weapon);
                    
                    if (isHeldItemWeapon && trashWeaponPrefab != null)
                    {
                        heldWeaponPrefab = trashWeaponPrefab;
                    }
                    else
                    {
                        heldWeaponPrefab = null;
                    }
                }
                else
                {
                    heldItemData = null;
                    isHeldItemWeapon = false;
                    heldWeaponPrefab = null;
                }
                
                // Reduce the stack in trash
                int remaining = currentStack - 1;
                slot.SetSlot(slot.GetItemName(), slot.GetItemIcon(), remaining);
                
                // Update stored trash data (stack size reduced)
                if (trashItemData != null)
                {
                    // Keep same Item_Data, just stack reduced
                    // No need to change trashItemData, just the visual stack
                }
                
                UpdateHeldItemDisplay();
                Debug.Log($"Right-click: Took 1 {heldItemName} from trash, {remaining} remain");
            }
            else
            {
                // Take the whole stack
                heldItemName = slot.GetItemName();
                heldItemIconSprite = slot.GetItemIcon();
                heldItemStack = 1;
                
                // Restore Item_Data
                if (trashItemData != null)
                {
                    heldItemData = trashItemData;
                    isHeldItemWeapon = (trashItemData.item_Type == Item_Data.Item_Type.Weapon);
                    
                    if (isHeldItemWeapon && trashWeaponPrefab != null)
                    {
                        heldWeaponPrefab = trashWeaponPrefab;
                    }
                    else
                    {
                        heldWeaponPrefab = null;
                    }
                }
                else
                {
                    heldItemData = null;
                    isHeldItemWeapon = false;
                    heldWeaponPrefab = null;
                }
                
                slot.ClearSlot();
                // Clear trash data
                trashItemData = null;
                trashWeaponPrefab = null;
                
                UpdateHeldItemDisplay();
                Debug.Log($"Right-click: Took {heldItemName} from trash slot");
            }
        }
    }
    else
    {
        // Right-click with something in hand - place ONE item into trash, deleting old trash
        if (!string.IsNullOrEmpty(slot.GetItemName()))
        {
            Debug.Log($"Deleted {slot.GetItemName()} from trash slot");
        }
        
        // Clear existing trash data
        trashItemData = null;
        trashWeaponPrefab = null;
        
        if (isHeldItemWeapon)
        {
            // Weapons - place the whole thing (they don't stack)
            slot.SetSlot(heldItemName, heldItemIconSprite, 1);
            trashItemData = heldItemData;
            trashWeaponPrefab = heldWeaponPrefab;
            ClearHeldItem();
            Debug.Log($"Right-click: Placed weapon {heldItemName} in trash slot");
        }
        else
        {
            // Materials/Consumables - place ONE item
            // Check if trash slot already has same item type for stacking? (Trash doesn't stack in Terraria, but we'll keep simple)
            slot.SetSlot(heldItemName, heldItemIconSprite, 1);
            trashItemData = heldItemData;  // Store the Item_Data
            trashWeaponPrefab = null;
            
            heldItemStack--;
            if (heldItemStack <= 0)
            {
                ClearHeldItem();
            }
            else
            {
                UpdateHeldItemDisplay();
            }
            Debug.Log($"Right-click: Placed 1 {heldItemName} in trash slot");
        }
        
        ResetOriginalSlotTracking();
    }
    
    RefreshAllSlots();
}
    
    // ============ HOTBAR SYNC METHODS ============
    
    void SyncHotbarFromWeaponSlots()
    {
        if (hotbar == null) return;
        
        Item_Data[] newWeaponOrder = new Item_Data[NUM_WEAPON_SLOTS];
        
        for (int i = 0; i < NUM_WEAPON_SLOTS && i < weaponSlots.Count; i++)
        {
            if (weaponSlotItemData.ContainsKey(i) && weaponSlotItemData[i] != null)
            {
                newWeaponOrder[i] = weaponSlotItemData[i];
            }
            else
            {
                newWeaponOrder[i] = null;
            }
        }
        
        hotbar.weaponItemData = newWeaponOrder;
        hotbar.RefreshCurrentWeapon();
    }
    
    public void SyncWeaponSlotsWithHotbar()
    {
        if (hotbar == null) return;
        
        for (int i = 0; i < weaponSlots.Count && i < hotbar.weaponItemData.Length; i++)
        {
            Item_Data itemData = hotbar.weaponItemData[i];
            if (itemData != null)
            {
                weaponSlots[i].SetSlot(itemData);
                weaponSlotItemData[i] = itemData;
            }
            else
            {
                weaponSlots[i].ClearSlot();
                weaponSlotItemData.Remove(i);
            }
        }
    }
    
    public void ForceRefreshAllWeapons()
    {
        for (int i = 0; i < weaponSlots.Count; i++)
        {
            weaponSlots[i].ClearSlot();
            weaponSlotItemData.Remove(i);
        }
        
        if (hotbar != null)
        {
            for (int i = 0; i < hotbar.weaponItemData.Length; i++)
            {
                hotbar.weaponItemData[i] = null;
            }
        }
        
        RefreshAllSlots();
        SyncHotbarFromWeaponSlots();
        
        Debug.Log("Force refreshed all weapons!");
    }
    
    // ============ HELPER METHODS ============
    
    public void AddItem(Item_Data itemData, int amount = 1)
    {
        if (itemData == null) return;
        
        if (itemData.item_Type == Item_Data.Item_Type.Weapon)
        {
            amount = 1;
        }
        
        int maxStack = itemData.max_Stack_Size;
        string itemName = itemData.item_Name;
        bool isWeapon = (itemData.item_Type == Item_Data.Item_Type.Weapon);
        
        if (!isWeapon)
        {
            for (int i = 0; i < inventorySlots.Count; i++)
            {
                if (inventoryItemNames.ContainsKey(i) && inventoryItemNames[i] == itemName)
                {
                    int currentStack = inventoryStacks[i];
                    if (currentStack + amount <= maxStack)
                    {
                        inventoryStacks[i] = currentStack + amount;
                        inventoryItemData[i] = itemData;
                        inventorySlots[i].SetSlotWithData(itemData, currentStack + amount);
                        return;
                    }
                    else if (currentStack < maxStack)
                    {
                        int spaceLeft = maxStack - currentStack;
                        inventoryStacks[i] = maxStack;
                        inventoryItemData[i] = itemData;
                        inventorySlots[i].SetSlotWithData(itemData, maxStack);
                        amount -= spaceLeft;
                    }
                }
            }
        }
        
        for (int i = 0; i < inventorySlots.Count; i++)
        {
            if (!inventoryItemNames.ContainsKey(i) && !inventoryWeaponData.ContainsKey(i))
            {
                if (isWeapon)
                {
                    inventoryWeaponData[i] = itemData;
                    inventoryWeaponNames[i] = itemName;
                    inventoryWeaponIcons[i] = itemData.item_Icon;
                    inventorySlots[i].SetSlotWithData(itemData, 1);
                }
                else
                {
                    inventoryItemNames[i] = itemName;
                    inventoryItemIcons[i] = itemData.item_Icon;
                    inventoryStacks[i] = amount;
                    inventoryItemData[i] = itemData;
                    inventorySlots[i].SetSlotWithData(itemData, amount);
                }
                return;
            }
        }
        
        Debug.Log($"Inventory full! Could not add {itemName}");
    }
    
    public void RefreshAllSlots()
    {
        for (int i = 0; i < weaponSlots.Count; i++)
        {
            Item_Data weaponData = weaponSlotItemData.ContainsKey(i) ? weaponSlotItemData[i] : null;
            if (weaponData != null)
            {
                weaponSlots[i].SetSlot(weaponData);
            }
            else
            {
                weaponSlots[i].ClearSlot();
            }
        }
        
        for (int i = 0; i < inventorySlots.Count; i++)
        {
            if (inventoryWeaponData.ContainsKey(i))
            {
                inventorySlots[i].SetSlotWithData(inventoryWeaponData[i], 1);
            }
            else if (inventoryItemNames.ContainsKey(i))
            {
                if (inventoryItemData.ContainsKey(i) && inventoryItemData[i] != null)
                    inventorySlots[i].SetSlotWithData(inventoryItemData[i], inventoryStacks[i]);
                else
                    inventorySlots[i].SetSlot(inventoryItemNames[i], inventoryItemIcons[i], inventoryStacks[i]);
            }
            else
            {
                inventorySlots[i].ClearSlot();
            }
        }
    }
    
    public bool IsInventorySlotWeapon(int slotIndex)
    {
        return inventoryWeaponData.ContainsKey(slotIndex);
    }
}