using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class HealthPotion_Slot : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("References")]
    public Image slotBackground;
    public Image itemIcon;
    public TextMeshProUGUI stackText;
    public TextMeshProUGUI slotLabel;
    
    [Header("Colors")]
    public Color normalColor = new Color(0.3f, 0.2f, 0.4f, 0.8f);
    public Color hoverColor = new Color(0.5f, 0.3f, 0.6f, 0.9f);
    
    [Header("Keybind")]
    public KeyCode useKey = KeyCode.H;
    
    private Inventory_Manager inventoryManager;
    private Player_Health playerHealth;
    private Item_Data currentPotionData;
    private int currentStackSize;
    private Image hoverOverlay;
    
    void Start()
    {
        playerHealth = FindAnyObjectByType<Player_Health>();
    }
    
    void Update()
    {
        if (Input.GetKeyDown(useKey) && !string.IsNullOrEmpty(GetPotionName()) && currentStackSize > 0)
        {
            TryUsePotion();
        }
    }
    
    public void Initialize(Inventory_Manager manager)
    {
        inventoryManager = manager;
        
        if (slotBackground != null)
            slotBackground.color = normalColor;
        
        if (slotLabel != null)
            slotLabel.text = "Press 'H' to heal";
        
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
    
    public void SetSlot(Item_Data potionData, int stackSize)
    {
        if (potionData == null)
        {
            ClearSlot();
            return;
        }
        
        currentPotionData = potionData;
        currentStackSize = stackSize;
        
        if (itemIcon != null)
        {
            if (potionData.item_Icon != null)
            {
                itemIcon.sprite = potionData.item_Icon;
                itemIcon.color = Color.white;
                itemIcon.enabled = true;
            }
            else
            {
                itemIcon.sprite = null;
                itemIcon.enabled = false;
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
        
        if (inventoryManager != null)
        {
            inventoryManager.UpdateHealthPotionSlot(potionData, stackSize);
            inventoryManager.OnPotionSlotChanged?.Invoke(stackSize, 0f);
        }
    }
    
    public void ClearSlot()
    {
        currentPotionData = null;
        currentStackSize = 0;
        
        if (itemIcon != null)
        {
            itemIcon.sprite = null;
            itemIcon.enabled = false;
        }
        
        if (stackText != null)
        {
            stackText.text = "";
            stackText.enabled = false;
        }
        
        if (inventoryManager != null)
        {
            inventoryManager.UpdateHealthPotionSlot(null, 0);
            inventoryManager.OnPotionSlotChanged?.Invoke(0, 0f);
        }
    }
    
    public void TryUsePotion()
    {
        if (currentPotionData == null || currentStackSize <= 0)
        {
            Debug.Log("No health potions to use!");
            return;
        }
        
        if (playerHealth == null)
        {
            playerHealth = FindAnyObjectByType<Player_Health>();
            if (playerHealth == null) return;
        }
        
        if (playerHealth.current_Health >= playerHealth.max_Health)
        {
            Debug.Log("Already at full health!");
            return;
        }
        
        int healAmount = currentPotionData.health_Restore;
        playerHealth.HealRaw(healAmount);
        
        currentStackSize--;
        
        if (SoundManager.Instance != null)
        {
            AudioClip healSound = Resources.Load<AudioClip>("Sounds/Heal");
            if (healSound != null)
                SoundManager.Instance.PlaySound(healSound);
        }
        
        Debug.Log($"Used Health Potion! Restored {healAmount} health. {currentStackSize} remaining.");
        
        if (currentStackSize <= 0)
        {
            ClearSlot();
        }
        else
        {
            SetSlot(currentPotionData, currentStackSize);
        }
        
        if (inventoryManager != null)
        {
            inventoryManager.UpdateHealthPotionSlot(currentPotionData, currentStackSize);
            inventoryManager.OnPotionSlotChanged?.Invoke(currentStackSize, 1f);
        }
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        if (inventoryManager == null) return;
        
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            inventoryManager.OnHealthPotionSlotClick(this);
        }
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (hoverOverlay != null)
            hoverOverlay.color = hoverColor;
        
        if (slotBackground != null)
            slotBackground.color = hoverColor;
        
        if (inventoryManager != null && currentPotionData != null)
        {
            inventoryManager.ShowItemTooltip(currentPotionData, currentStackSize);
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
    
    public string GetPotionName() => currentPotionData != null ? currentPotionData.item_Name : null;
    public Sprite GetPotionIcon() => currentPotionData != null ? currentPotionData.item_Icon : null;
    public int GetStackSize() => currentStackSize;
    public Item_Data GetPotionData() => currentPotionData;
    public bool IsEmpty() => currentPotionData == null || currentStackSize <= 0;
}