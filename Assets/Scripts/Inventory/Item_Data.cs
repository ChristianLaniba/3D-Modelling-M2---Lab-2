using UnityEngine;

[CreateAssetMenu(fileName = "New_Item", menuName = "Inventory/Item_Data")]
public class Item_Data : ScriptableObject
{
    [Header("Basic Info")]
    public string item_Name = "New Item";
    public Sprite item_Icon;
    public int max_Stack_Size = 99;
    public Item_Type item_Type = Item_Type.Misc;
    
    [Header("Description")]
    [TextArea(3, 5)]
    public string item_Description = "No description yet.";
    
    [Header("Item Usage")]
    public bool is_Consumable = false;
    public int health_Restore = 0;
    public int mana_Restore = 0;
    
    [Header("Crafting")]
    public bool is_Crafting_Material = false;
    public string material_Type = "";
    
    [Header("Equipment")]
    public GameObject equipment_Prefab;
    public Weapon_Data linked_Weapon_Data;
    
    public enum Item_Type
    {
        Weapon,
        Armor,
        Material,
        Consumable,
        Misc,
        Accessory,
        Hook,
        Wings,
        Parry,
        Dash
    }
}