using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class Inventory_Slot : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("References")]
    public Image slotBackground;
    public Image itemIcon;
    public TextMeshProUGUI itemNameText;
    public TextMeshProUGUI stackText;
    
    [Header("Colors")]
    public Color normalColor = new Color(0.2f, 0.2f, 0.2f, 1f);
    public Color selectedColor = new Color(0.4f, 0.4f, 0.6f, 1f);
    public Color hoverColor = new Color(1f, 1f, 1f, 0.2f);
    
    public int slotIndex { get; private set; }
    private Inventory_Manager inventoryManager;
    private string currentItemName;
    private Sprite currentItemIcon;
    private int currentStackSize;
    private bool isWeaponSlot = false;
    private Image hoverOverlay;
    private Item_Data currentItemData;
    
    public void Initialize(int index, Inventory_Manager manager)
    {
        slotIndex = index;
        inventoryManager = manager;
        isWeaponSlot = false;
        
        if (slotBackground != null)
            slotBackground.color = normalColor;
        
        if (hoverOverlay == null)
            CreateHoverOverlay();
        
        ClearSlot();
    }
    
    void CreateHoverOverlay()
    {
        GameObject overlayObj = new GameObject("HoverOverlay");
        overlayObj.transform.SetParent(transform);
        RectTransform overlayRect = overlayObj.AddComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.sizeDelta = Vector2.zero;
        overlayRect.anchoredPosition = Vector2.zero;
        
        hoverOverlay = overlayObj.AddComponent<Image>();
        hoverOverlay.color = new Color(1f, 1f, 1f, 0f);
        hoverOverlay.raycastTarget = false;
    }
    
    public void SetSlot(string itemName, Sprite icon, int stackSize)
    {
        currentItemName = itemName;
        currentItemIcon = icon;
        currentStackSize = stackSize;
        isWeaponSlot = false;
        currentItemData = null;
        
        if (itemIcon != null)
        {
            if (icon != null)
            {
                itemIcon.sprite = icon;
                itemIcon.color = Color.white;
                itemIcon.enabled = true;
            }
            else
            {
                itemIcon.sprite = null;
                itemIcon.enabled = false;
            }
        }
        
        if (itemNameText != null)
        {
            if (!string.IsNullOrEmpty(itemName))
            {
                itemNameText.text = itemName;
                itemNameText.enabled = true;
            }
            else
            {
                itemNameText.text = "";
                itemNameText.enabled = false;
            }
        }
        
        if (stackText != null)
        {
            if (stackSize > 1)
            {
                stackText.text = stackSize.ToString();
                stackText.enabled = true;
            }
            else
            {
                stackText.text = "";
                stackText.enabled = false;
            }
        }
    }
    
    public void SetSlotWithData(Item_Data itemData, int stackSize)
    {
        if (itemData == null) return;
        
        currentItemData = itemData;
        currentItemName = itemData.item_Name;
        currentItemIcon = itemData.item_Icon;
        currentStackSize = stackSize;
        isWeaponSlot = (itemData.item_Type == Item_Data.Item_Type.Weapon);
        
        if (itemIcon != null)
        {
            if (itemData.item_Icon != null)
            {
                itemIcon.sprite = itemData.item_Icon;
                itemIcon.color = Color.white;
                itemIcon.enabled = true;
            }
            else
            {
                itemIcon.sprite = null;
                itemIcon.enabled = false;
            }
        }
        
        if (itemNameText != null)
        {
            if (!string.IsNullOrEmpty(itemData.item_Name))
            {
                itemNameText.text = itemData.item_Name;
                itemNameText.enabled = true;
            }
            else
            {
                itemNameText.text = "";
                itemNameText.enabled = false;
            }
        }
        
        if (stackText != null)
        {
            if (stackSize > 1)
            {
                stackText.text = stackSize.ToString();
                stackText.enabled = true;
            }
            else
            {
                stackText.text = "";
                stackText.enabled = false;
            }
        }
    }
    
    public void ClearSlot()
    {
        currentItemName = null;
        currentItemIcon = null;
        currentStackSize = 0;
        isWeaponSlot = false;
        currentItemData = null;
        
        if (itemIcon != null)
        {
            itemIcon.sprite = null;
            itemIcon.enabled = false;
        }
        
        if (itemNameText != null)
        {
            itemNameText.text = "";
            itemNameText.enabled = false;
        }
        
        if (stackText != null)
        {
            stackText.text = "";
            stackText.enabled = false;
        }
    }
    
    public void SetSlotAsWeapon(string weaponName, Sprite icon)
    {
        currentItemName = weaponName;
        currentItemIcon = icon;
        currentStackSize = 1;
        isWeaponSlot = true;
        currentItemData = null;
        
        if (itemIcon != null)
        {
            if (icon != null)
            {
                itemIcon.sprite = icon;
                itemIcon.color = Color.white;
                itemIcon.enabled = true;
            }
            else
            {
                itemIcon.sprite = null;
                itemIcon.enabled = false;
            }
        }
        
        if (itemNameText != null)
        {
            if (!string.IsNullOrEmpty(weaponName))
            {
                itemNameText.text = weaponName;
                itemNameText.enabled = true;
            }
            else
            {
                itemNameText.text = "";
                itemNameText.enabled = false;
            }
        }
        
        if (stackText != null)
        {
            stackText.text = "";
            stackText.enabled = false;
        }
    }
    
    public void SetSelected(bool isSelected)
    {
        if (slotBackground != null)
        {
            slotBackground.color = isSelected ? selectedColor : normalColor;
        }
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        if (inventoryManager == null) return;
        
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            inventoryManager.OnInventorySlotLeftClick(this);
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            inventoryManager.OnInventorySlotRightClick(this);
        }
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (hoverOverlay != null)
            hoverOverlay.color = hoverColor;
        
        if (inventoryManager != null && !string.IsNullOrEmpty(currentItemName))
        {
            if (currentItemData != null)
            {
                inventoryManager.ShowItemTooltip(currentItemData, currentStackSize);
            }
            else
            {
                inventoryManager.ShowItemTooltipFallback(currentItemName, currentItemIcon, isWeaponSlot);
            }
        }
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        if (hoverOverlay != null)
            hoverOverlay.color = new Color(1f, 1f, 1f, 0f);
        
        if (inventoryManager != null)
        {
            inventoryManager.HideItemTooltip();
        }
    }
    
    public string GetItemName() => currentItemName;
    public Sprite GetItemIcon() => currentItemIcon;
    public int GetStackSize() => currentStackSize;
    public bool IsEmpty() => string.IsNullOrEmpty(currentItemName);
    public bool IsWeaponSlot() => isWeaponSlot;
    public Item_Data GetItemData() => currentItemData;
}