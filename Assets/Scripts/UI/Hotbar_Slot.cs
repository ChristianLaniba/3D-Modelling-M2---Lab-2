using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Hotbar_Slot : MonoBehaviour
{
    [Header("References")]
    public Image slot_Background;
    public Image slot_Icon;
    public TextMeshProUGUI slot_Name;
    public TextMeshProUGUI slot_Key;
    
    [Header("Visual States")]
    public Sprite default_Background;
    public Sprite selected_Background;
    public Color default_Name_Color = Color.white;
    public Color selected_Name_Color = Color.yellow;
    public Color default_Key_Color = Color.white;
    public Color selected_Key_Color = Color.yellow;
    
    [Header("Icon Scaling")]
    public Vector2 default_Icon_Size = new Vector2(60, 60);
    public Vector2 selected_Icon_Size = new Vector2(72, 72);
    public float scale_Speed = 5f;
    
    private bool is_Selected = false;
    private RectTransform icon_Rect;
    
    void Awake()
    {
        if (slot_Icon != null)
            icon_Rect = slot_Icon.GetComponent<RectTransform>();
    }
    
    void Update()
    {
        if (icon_Rect != null)
        {
            Vector2 targetSize = is_Selected ? selected_Icon_Size : default_Icon_Size;
            icon_Rect.sizeDelta = Vector2.Lerp(icon_Rect.sizeDelta, targetSize, Time.deltaTime * scale_Speed);
        }
    }
    
    public void SetSlot(string name, Sprite icon, string keyText)
    {
        if (slot_Name != null) slot_Name.text = name;
        if (slot_Icon != null && icon != null) slot_Icon.sprite = icon;
        if (slot_Key != null) slot_Key.text = keyText;
    }
    
    public void SetSelected(bool isSelected)
    {
        is_Selected = isSelected;
        
        if (slot_Background != null)
        {
            if (isSelected && selected_Background != null)
                slot_Background.sprite = selected_Background;
            else if (default_Background != null)
                slot_Background.sprite = default_Background;
        }
        
        if (slot_Name != null)
            slot_Name.color = isSelected ? selected_Name_Color : default_Name_Color;
        
        if (slot_Key != null)
            slot_Key.color = isSelected ? selected_Key_Color : default_Key_Color;
    }
}