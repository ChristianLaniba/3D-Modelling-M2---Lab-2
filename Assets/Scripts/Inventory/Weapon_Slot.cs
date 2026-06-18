using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class Weapon_Slot : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("References")]
    public Image slotBackground;
    public Image itemIcon;
    public TextMeshProUGUI weaponNameText;
    public TextMeshProUGUI stackText;
    
    [Header("Colors")]
    public Color normalColor = new Color(0.3f, 0.4f, 0.6f, 0.8f);
    public Color selectedColor = new Color(0.4f, 0.4f, 0.6f, 1f);
    public Color hoverColor = new Color(1f, 1f, 1f, 0.2f);
    
    public int slotIndex { get; private set; }
    private Inventory_Manager inventoryManager;
    private string currentWeaponName;
    private Sprite currentWeaponIcon;
    private Image hoverOverlay;
    
    // NEW: Store Item_Data instead of just name/icon
    private Item_Data currentWeaponData;
    
    public void Initialize(int index, Inventory_Manager manager)
    {
        slotIndex = index;
        inventoryManager = manager;
        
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
    
    public void SetSlot(Item_Data itemData)
    {
        if (itemData == null)
        {
            ClearSlot();
            return;
        }
        
        currentWeaponData = itemData;
        currentWeaponName = itemData.item_Name;
        currentWeaponIcon = itemData.item_Icon;
        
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
        
        if (weaponNameText != null)
        {
            if (!string.IsNullOrEmpty(itemData.item_Name))
            {
                weaponNameText.text = itemData.item_Name;
                weaponNameText.enabled = true;
            }
            else
            {
                weaponNameText.text = "";
                weaponNameText.enabled = false;
            }
        }
        
        if (stackText != null)
        {
            stackText.text = "";
            stackText.enabled = false;
        }
    }
    
    // Legacy method for backward compatibility
    public void SetSlot(string weaponName, Sprite icon)
    {
        currentWeaponName = weaponName;
        currentWeaponIcon = icon;
        currentWeaponData = null;
        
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
        
        if (weaponNameText != null)
        {
            if (!string.IsNullOrEmpty(weaponName))
            {
                weaponNameText.text = weaponName;
                weaponNameText.enabled = true;
            }
            else
            {
                weaponNameText.text = "";
                weaponNameText.enabled = false;
            }
        }
    }
    
    public void ClearSlot()
    {
        currentWeaponName = null;
        currentWeaponIcon = null;
        currentWeaponData = null;
        
        if (itemIcon != null)
        {
            itemIcon.sprite = null;
            itemIcon.enabled = false;
        }
        
        if (weaponNameText != null)
        {
            weaponNameText.text = "";
            weaponNameText.enabled = false;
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
            inventoryManager.OnWeaponSlotLeftClick(this);
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            inventoryManager.OnWeaponSlotRightClick(this);
        }
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (hoverOverlay != null)
            hoverOverlay.color = hoverColor;
        
        if (inventoryManager != null && currentWeaponData != null)
        {
            inventoryManager.ShowItemTooltip(currentWeaponData, 1);
        }
        else if (inventoryManager != null && !string.IsNullOrEmpty(currentWeaponName))
        {
            inventoryManager.ShowWeaponTooltip(currentWeaponName, currentWeaponIcon);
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
    
    public string GetWeaponName() => currentWeaponName;
    public Sprite GetWeaponIcon() => currentWeaponIcon;
    public Item_Data GetWeaponData() => currentWeaponData;
    public bool IsEmpty() => string.IsNullOrEmpty(currentWeaponName);
}