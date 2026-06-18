using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class Trash_Slot : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("References")]
    public Image slotBackground;
    public Image itemIcon;
    public TextMeshProUGUI itemNameText;
    public TextMeshProUGUI stackText;
    
    [Header("Colors")]
    public Color normalColor = new Color(0.5f, 0.2f, 0.2f, 0.8f);
    public Color hoverColor = new Color(0.7f, 0.3f, 0.3f, 0.8f);
    
    [Header("Label")]
    public string trashSlotLabel = "Trash";
    
    private Inventory_Manager inventoryManager;
    private string currentItemName;
    private Sprite currentItemIcon;
    private int currentStackSize;
    private Image hoverOverlay;
    private TextMeshProUGUI labelText;
    
    public void Initialize(Inventory_Manager manager)
    {
        inventoryManager = manager;
        
        if (slotBackground != null)
            slotBackground.color = normalColor;
        
        CreateHoverOverlay();
        CreateLabel();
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
    
    void CreateLabel()
    {
        GameObject labelObj = new GameObject("TrashLabel");
        labelObj.transform.SetParent(transform);
        RectTransform labelRect = labelObj.AddComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0.5f, 0f);
        labelRect.anchorMax = new Vector2(0.5f, 0f);
        labelRect.pivot = new Vector2(0.5f, 1f);
        labelRect.anchoredPosition = new Vector2(0f, 5f);
        labelRect.sizeDelta = new Vector2(80f, 25f);
        
        labelText = labelObj.AddComponent<TextMeshProUGUI>();
        labelText.text = trashSlotLabel;
        labelText.fontSize = 14f;
        labelText.alignment = TextAlignmentOptions.Center;
        labelText.color = new Color(1f, 0.7f, 0.7f, 1f);
        labelText.fontStyle = FontStyles.Bold;
    }
    
    public void SetSlot(string itemName, Sprite icon, int stackSize)
    {
        currentItemName = itemName;
        currentItemIcon = icon;
        currentStackSize = stackSize;
        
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
    
    public void ClearSlot()
    {
        currentItemName = null;
        currentItemIcon = null;
        currentStackSize = 0;
        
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
    
    public void OnPointerClick(PointerEventData eventData)
    {
        if (inventoryManager == null) return;
        
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            inventoryManager.OnTrashSlotLeftClick(this);
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            inventoryManager.OnTrashSlotRightClick(this);
        }
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (hoverOverlay != null)
            hoverOverlay.color = hoverColor;
        
        if (slotBackground != null)
            slotBackground.color = hoverColor;
        
        if (inventoryManager != null && !string.IsNullOrEmpty(currentItemName))
        {
            inventoryManager.ShowTrashTooltip(currentItemName, currentItemIcon);
        }
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        if (hoverOverlay != null)
            hoverOverlay.color = new Color(1f, 1f, 1f, 0f);
        
        if (slotBackground != null)
            slotBackground.color = normalColor;
        
        if (inventoryManager != null)
        {
            inventoryManager.HideItemTooltip();
        }
    }
    
    public string GetItemName() => currentItemName;
    public Sprite GetItemIcon() => currentItemIcon;
    public int GetStackSize() => currentStackSize;
    public bool IsEmpty() => string.IsNullOrEmpty(currentItemName);
}