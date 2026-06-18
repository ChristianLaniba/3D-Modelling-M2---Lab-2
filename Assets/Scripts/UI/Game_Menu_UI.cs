using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class Game_Menu_UI : MonoBehaviour
{
    [Header("Main Panel")]
    public GameObject menuPanel;
    public RectTransform mainRect;
    
    [Header("Top Left Tabs")]
    public Button inventoryTab;
    public Button craftingTab;
    public Button equipmentTab;
    
    [Header("Top Right Buttons")]
    public Button settingsButton;
    public Button returnButton;
    
    [Header("Content Panels")]
    public GameObject inventoryPanel;
    public GameObject craftingPanel;
    public GameObject equipmentPanel;
    public GameObject settingsPanel;
    
    [Header("Visual States")]
    public Color tabNormalColor = new Color(0.8f, 0.8f, 0.8f, 1f);
    public Color tabSelectedColor = new Color(1f, 0.8f, 0.2f, 1f);
    
    [Header("References")]
    public PlayerCamera playerCamera;
    public MonoBehaviour crosshair;
    public GameObject hotbar;
    public Inventory_Manager inventoryManager;  // Add reference to Inventory Manager
    
    private bool isMenuOpen = false;
    private bool isSettingsOpen = false;
    private Game_Menu_Tab currentTab = Game_Menu_Tab.Inventory;
    private float previousTimeScale = 1f;
    
    public enum Game_Menu_Tab
    {
        Inventory,
        Crafting,
        Equipment
    }
    
    void Start()
    {
        Debug.Log("Game_Menu_UI Start() - Script is running!");
        
        // Auto-find references if not assigned
        if (playerCamera == null)
        {
            playerCamera = FindAnyObjectByType<PlayerCamera>();
            Debug.Log("Auto-found PlayerCamera: " + (playerCamera != null));
        }
        
        if (crosshair == null)
        {
            crosshair = FindAnyObjectByType<Crosshair>();
            Debug.Log("Auto-found Crosshair: " + (crosshair != null));
        }
        
        if (hotbar == null)
        {
            GameObject hotbarObj = GameObject.Find("Hotbar");
            if (hotbarObj != null) hotbar = hotbarObj;
            Debug.Log("Auto-found Hotbar: " + (hotbar != null));
        }
        
        if (inventoryManager == null)
        {
            inventoryManager = FindAnyObjectByType<Inventory_Manager>();
            Debug.Log("Auto-found Inventory_Manager: " + (inventoryManager != null));
        }
        
        if (menuPanel != null)
        {
            menuPanel.SetActive(false);
            Debug.Log("menuPanel set to inactive");
        }
        else
        {
            Debug.LogError("menuPanel is NULL! Assign it in Inspector!");
        }
        
        // Setup tab buttons
        if (inventoryTab != null)
            inventoryTab.onClick.AddListener(() => SwitchTab(Game_Menu_Tab.Inventory));
        
        if (craftingTab != null)
            craftingTab.onClick.AddListener(() => SwitchTab(Game_Menu_Tab.Crafting));
        
        if (equipmentTab != null)
            equipmentTab.onClick.AddListener(() => SwitchTab(Game_Menu_Tab.Equipment));
        
        if (settingsButton != null)
            settingsButton.onClick.AddListener(OpenSettings);
        
        if (returnButton != null)
            returnButton.onClick.AddListener(CloseMenu);
        
        if (inventoryPanel != null) inventoryPanel.SetActive(false);
        if (craftingPanel != null) craftingPanel.SetActive(false);
        if (equipmentPanel != null) equipmentPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            Debug.Log("P KEY PRESSED! isMenuOpen: " + isMenuOpen + ", isSettingsOpen: " + isSettingsOpen);
            
            if (isSettingsOpen)
            {
                CloseSettings();
            }
            else if (isMenuOpen)
            {
                CloseMenu();
            }
            else
            {
                OpenMenu();
            }
        }
    }
    
    void OpenMenu()
    {
        Debug.Log("OpenMenu() called!");
        isMenuOpen = true;
        Time.timeScale = 1f;
        previousTimeScale = 1f;
        
        if (menuPanel != null)
        {
            menuPanel.SetActive(true);
            Debug.Log("menuPanel set to ACTIVE");
        }
        
        if (playerCamera != null) playerCamera.SetCameraRotationLock(true);
        
        if (crosshair != null) crosshair.enabled = false;
        if (hotbar != null) hotbar.SetActive(false);
        
        if (Input_Manager.Instance != null)
        {
            Input_Manager.Instance.BlockInput(true);
        }
        
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        
        if (isSettingsOpen)
        {
            CloseSettings();
        }
        
        SwitchTab(currentTab);
    }
    
    void CloseMenu()
    {
        Debug.Log("CloseMenu() called!");
        
        // Return held item to its original slot before closing inventory
        if (inventoryManager != null)
        {
            inventoryManager.ReturnHeldItemToOriginalSlot();
        }
        
        isMenuOpen = false;
        
        if (menuPanel != null)
            menuPanel.SetActive(false);
        
        if (playerCamera != null) playerCamera.SetCameraRotationLock(false);
        
        if (crosshair != null) crosshair.enabled = true;
        if (hotbar != null) hotbar.SetActive(true);
        
        if (Input_Manager.Instance != null)
        {
            Input_Manager.Instance.BlockInput(false);
        }
        
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        
        if (isSettingsOpen)
        {
            CloseSettings();
        }
        
        Time.timeScale = 1f;
    }
    
    void SwitchTab(Game_Menu_Tab tab)
    {
        Debug.Log($"SwitchTab to: {tab}");
        
        if (isSettingsOpen && tab != Game_Menu_Tab.Inventory && tab != Game_Menu_Tab.Crafting && tab != Game_Menu_Tab.Equipment)
        {
            // This shouldn't happen, but just in case
        }
        
        if (isSettingsOpen)
        {
            CloseSettings();
        }
        
        currentTab = tab;
        
        if (inventoryTab != null)
        {
            ColorBlock colors = inventoryTab.colors;
            colors.normalColor = (tab == Game_Menu_Tab.Inventory) ? tabSelectedColor : tabNormalColor;
            inventoryTab.colors = colors;
        }
        
        if (craftingTab != null)
        {
            ColorBlock colors = craftingTab.colors;
            colors.normalColor = (tab == Game_Menu_Tab.Crafting) ? tabSelectedColor : tabNormalColor;
            craftingTab.colors = colors;
        }
        
        if (equipmentTab != null)
        {
            ColorBlock colors = equipmentTab.colors;
            colors.normalColor = (tab == Game_Menu_Tab.Equipment) ? tabSelectedColor : tabNormalColor;
            equipmentTab.colors = colors;
        }
        
        if (inventoryPanel != null)
            inventoryPanel.SetActive(tab == Game_Menu_Tab.Inventory);
        
        if (craftingPanel != null)
            craftingPanel.SetActive(tab == Game_Menu_Tab.Crafting);
        
        if (equipmentPanel != null)
            equipmentPanel.SetActive(tab == Game_Menu_Tab.Equipment);
        
        if (settingsPanel != null && settingsPanel.activeSelf)
        {
            settingsPanel.SetActive(false);
        }
    }
    
    void OpenSettings()
    {
        Debug.Log("OpenSettings() called!");
        
        previousTimeScale = Time.timeScale;
        
        isSettingsOpen = true;
        Time.timeScale = 0f;
        
        if (inventoryPanel != null) inventoryPanel.SetActive(false);
        if (craftingPanel != null) craftingPanel.SetActive(false);
        if (equipmentPanel != null) equipmentPanel.SetActive(false);
        
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }
    
    void CloseSettings()
    {
        Debug.Log("CloseSettings() called!");
        
        isSettingsOpen = false;
        Time.timeScale = previousTimeScale;
        
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
        
        if (currentTab == Game_Menu_Tab.Inventory && inventoryPanel != null)
            inventoryPanel.SetActive(true);
        else if (currentTab == Game_Menu_Tab.Crafting && craftingPanel != null)
            craftingPanel.SetActive(true);
        else if (currentTab == Game_Menu_Tab.Equipment && equipmentPanel != null)
            equipmentPanel.SetActive(true);
    }
    
    public void CloseSettingsFromButton()
    {
        CloseSettings();
    }
    
    public bool IsMenuOpen() => isMenuOpen;
    public bool IsSettingsOpen() => isSettingsOpen;
}