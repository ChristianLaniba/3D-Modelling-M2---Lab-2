using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Item_Tooltip : MonoBehaviour
{
    [Header("Panel References")]
    public GameObject tooltipPanel;
    public Image itemIconImage;
    public TextMeshProUGUI itemNameText;
    public TextMeshProUGUI itemTypeText;
    public TextMeshProUGUI itemDescriptionText;
    
    [Header("Default Values")]
    public Sprite defaultIcon;
    public string defaultName = "No Item Selected";
    public string defaultDescription = "Hover over an item to see its details here.";
    
    void Start()
    {
        ClearTooltip();
    }
    
    public void ShowItemDetails(Item_Data itemData, int stackSize = 1)
    {
        if (itemData == null)
        {
            ClearTooltip();
            return;
        }
        
        if (itemIconImage != null)
        {
            if (itemData.item_Icon != null)
            {
                itemIconImage.sprite = itemData.item_Icon;
                itemIconImage.color = Color.white;
                itemIconImage.enabled = true;
            }
            else
            {
                itemIconImage.sprite = defaultIcon;
                itemIconImage.enabled = defaultIcon != null;
            }
        }
        
        if (itemNameText != null)
        {
            string displayName = itemData.item_Name;
            if (stackSize > 1)
                displayName += $" x{stackSize}";
            itemNameText.text = displayName;
        }
        
        if (itemTypeText != null)
        {
            itemTypeText.text = GetItemTypeString(itemData.item_Type);
            itemTypeText.color = GetTypeColor(itemData.item_Type);
        }
        
        if (itemDescriptionText != null)
        {
            string description = itemData.item_Description;
            
            if (itemData.item_Type == Item_Data.Item_Type.Weapon && itemData.linked_Weapon_Data != null)
            {
                Weapon_Data weaponData = itemData.linked_Weapon_Data;
                description += $"\n\nDamage: {weaponData.base_Damage}\nAttack Speed: {weaponData.attack_Speed}/s";
                
                if (weaponData.weapon_Class == Weapon_Data.Weapon_Class.Mage)
                    description += $"\nMana Cost: {weaponData.normal_Mana_Cost}";
                else if (weaponData.weapon_Class == Weapon_Data.Weapon_Class.Leech)
                {
                    description += $"\nHealth Cost: {weaponData.health_Cost}";
                    description += $"\nHeal on Hit: {weaponData.heal_Amount}";
                }
            }
            else if (itemData.item_Type == Item_Data.Item_Type.Consumable)
            {
                if (itemData.health_Restore > 0)
                    description += $"\n\nRestores {itemData.health_Restore} Health";
                if (itemData.mana_Restore > 0)
                    description += $"\nRestores {itemData.mana_Restore} Mana";
            }
            else if (itemData.item_Type == Item_Data.Item_Type.Material && !string.IsNullOrEmpty(itemData.material_Type))
            {
                description += $"\n\nMaterial Type: {itemData.material_Type}";
            }
            
            itemDescriptionText.text = description;
        }
        
        if (tooltipPanel != null)
            tooltipPanel.SetActive(true);
    }
    
    public void ShowFallbackDetails(string itemName, Sprite itemIcon, bool isWeapon)
    {
        if (itemIconImage != null)
        {
            if (itemIcon != null)
            {
                itemIconImage.sprite = itemIcon;
                itemIconImage.color = Color.white;
                itemIconImage.enabled = true;
            }
            else
            {
                itemIconImage.sprite = defaultIcon;
                itemIconImage.enabled = defaultIcon != null;
            }
        }
        
        if (itemNameText != null)
            itemNameText.text = itemName;
        
        if (itemTypeText != null)
        {
            if (isWeapon)
            {
                itemTypeText.text = "Weapon";
                itemTypeText.color = new Color(1f, 0.5f, 0.2f);
            }
            else
            {
                itemTypeText.text = "Item";
                itemTypeText.color = Color.white;
            }
        }
        
        if (itemDescriptionText != null)
        {
            if (isWeapon)
                itemDescriptionText.text = "Weapon equipment.\nPlace in hotbar to use.";
            else
                itemDescriptionText.text = "No additional information available.";
        }
        
        if (tooltipPanel != null)
            tooltipPanel.SetActive(true);
    }
    
    string GetItemTypeString(Item_Data.Item_Type type)
    {
        switch (type)
        {
            case Item_Data.Item_Type.Weapon: return "Weapon";
            case Item_Data.Item_Type.Armor: return "Armor";
            case Item_Data.Item_Type.Material: return "Material";
            case Item_Data.Item_Type.Consumable: return "Consumable";
            case Item_Data.Item_Type.Accessory: return "Accessory";
            case Item_Data.Item_Type.Hook: return "Grappling Hook";
            case Item_Data.Item_Type.Wings: return "Wings";
            case Item_Data.Item_Type.Parry: return "Parry Item";
            case Item_Data.Item_Type.Dash: return "Dash Item";
            default: return "Misc";
        }
    }
    
    Color GetTypeColor(Item_Data.Item_Type type)
    {
        switch (type)
        {
            case Item_Data.Item_Type.Weapon: return new Color(1f, 0.5f, 0.2f);
            case Item_Data.Item_Type.Armor: return new Color(0.2f, 0.6f, 1f);
            case Item_Data.Item_Type.Material: return new Color(0.5f, 0.5f, 0.5f);
            case Item_Data.Item_Type.Consumable: return new Color(0.2f, 1f, 0.2f);
            case Item_Data.Item_Type.Accessory: return new Color(1f, 0.8f, 0.2f);
            case Item_Data.Item_Type.Hook: return new Color(0.6f, 0.4f, 0.2f);
            case Item_Data.Item_Type.Wings: return new Color(0.8f, 0.6f, 1f);
            default: return Color.white;
        }
    }
    
    public void ClearTooltip()
    {
        if (itemIconImage != null)
        {
            itemIconImage.sprite = defaultIcon;
            itemIconImage.enabled = defaultIcon != null;
        }
        
        if (itemNameText != null)
            itemNameText.text = defaultName;
        
        if (itemTypeText != null)
        {
            itemTypeText.text = "";
            itemTypeText.color = Color.white;
        }
        
        if (itemDescriptionText != null)
            itemDescriptionText.text = defaultDescription;
    }
}