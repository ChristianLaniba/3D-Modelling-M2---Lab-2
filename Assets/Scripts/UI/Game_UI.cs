using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Game_UI : MonoBehaviour
{
    [Header("Player References")]
    public Player_Health player_Health;
    public Player_Mana player_Mana;
    public Slingshot slingshot;
    public Hatchling_Staff hatchling_Staff;
    public Parry_System parry_System;
    
    [Header("Health Bar")]
    public Image health_Bar_Fill;
    public TextMeshProUGUI health_Text;
    
    [Header("Mana Bar")]
    public Image mana_Bar_Fill;
    public TextMeshProUGUI mana_Text;
    public RectTransform threshold_Line;
    public RectTransform mana_Bar_Background;
    public Color mana_Second_Half_Color = new Color(1f, 0.5f, 0.2f, 1f);
    public Color mana_Text_Low_Color = new Color(1f, 0.5f, 0.2f, 1f);
    
    private Color original_Mana_Color;
    
    [Header("Shield Bar")]
    public Image shield_Bar_Fill;
    public TextMeshProUGUI shield_Text;

    [Header("Hotbar")]
    public Hotbar_UI hotbar;

    [Header("Health Potion UI")]
    public Image potionIcon;
    public TextMeshProUGUI potionCountText;
    public Image potionCooldownOverlay;
    public GameObject potionSlotPanel;
    
    [Header("Ammo & Heals")]
    public TextMeshProUGUI ammo_Text;
    public TextMeshProUGUI heals_Remaining_Text;
    
    [Header("Summoner UI")]
    public TextMeshProUGUI minion_Count_Text;
    
    [Header("Parry Indicator")]
    public GameObject parry_Ready_Icon;
    public GameObject parry_Active_Icon;
    public TextMeshProUGUI parry_Cooldown_Text;
    
    private Minion_Manager minionManager;
    private GameObject currentWeapon;
    private Potion_User potionUser;
    private Inventory_Manager inventoryManager;
    
    void Start()
    {
        if (mana_Bar_Fill != null)
        {
            original_Mana_Color = mana_Bar_Fill.color;
        }
        
        if (threshold_Line != null)
        {
            threshold_Line.pivot = new Vector2(0, 0.5f);
            threshold_Line.anchorMin = new Vector2(0, 0.5f);
            threshold_Line.anchorMax = new Vector2(0, 0.5f);
        }
        
        minionManager = FindAnyObjectByType<Minion_Manager>();
        if (minionManager != null)
        {
            minionManager.OnMinionCountChanged += OnMinionCountChanged;
        }
        
        if (slingshot == null)
        {
            slingshot = FindAnyObjectByType<Slingshot>();
            if (slingshot != null)
                Debug.Log("Auto-found Slingshot!");
        }
        
        if (hatchling_Staff == null)
        {
            hatchling_Staff = FindAnyObjectByType<Hatchling_Staff>();
            if (hatchling_Staff != null)
                Debug.Log("Auto-found Hatchling Staff!");
        }
        
        if (heals_Remaining_Text == null)
        {
            GameObject healsObj = GameObject.Find("HealsLeft");
            if (healsObj != null)
            {
                heals_Remaining_Text = healsObj.GetComponent<TextMeshProUGUI>();
                if (heals_Remaining_Text != null)
                    Debug.Log("Auto-found Heals text!");
            }
        }
        
        potionUser = FindAnyObjectByType<Potion_User>();
        if (potionUser != null)
        {
            potionUser.OnPotionUsed += UpdatePotionUI;
            potionUser.OnPotionCountChanged += UpdatePotionCountOnly;
        }
        
        inventoryManager = FindAnyObjectByType<Inventory_Manager>();
        if (inventoryManager != null)
        {
            inventoryManager.OnPotionCountChanged += UpdatePotionCountOnly;
            inventoryManager.OnPotionSlotChanged += UpdatePotionUI;
        }
        
        UpdatePotionUI(0, 0f);
        
        Invoke(nameof(ForceUIUpdate), 0.1f);
    }
    
    void OnDestroy()
    {
        if (minionManager != null)
        {
            minionManager.OnMinionCountChanged -= OnMinionCountChanged;
        }
        
        if (potionUser != null)
        {
            potionUser.OnPotionUsed -= UpdatePotionUI;
            potionUser.OnPotionCountChanged -= UpdatePotionCountOnly;
        }
        
        if (inventoryManager != null)
        {
            inventoryManager.OnPotionCountChanged -= UpdatePotionCountOnly;
            inventoryManager.OnPotionSlotChanged -= UpdatePotionUI;
        }
    }
    
    void Update()
    {
        UpdateCurrentWeaponReferences();
        
        UpdateHealthUI();
        UpdateManaUI();
        UpdateShieldUI();
        UpdateAmmoUI();
        UpdateSummonerUI();
        UpdateParryUI();
        UpdatePotionCooldownContinuous();
    }
    
    void ForceUIUpdate()
    {
        UpdateAmmoUI();
        UpdateSummonerUI();
        Debug.Log("Forced UI update!");
    }
    
    void UpdateCurrentWeaponReferences()
    {
        if (hotbar != null)
        {
            GameObject newWeapon = hotbar.GetCurrentWeapon();
            if (newWeapon != currentWeapon)
            {
                currentWeapon = newWeapon;
                
                ammo_Text = null;
                minion_Count_Text = null;
                
                if (currentWeapon != null)
                {
                    Slingshot newSlingshot = currentWeapon.GetComponent<Slingshot>();
                    if (newSlingshot != null)
                    {
                        slingshot = newSlingshot;
                        Debug.Log("Updated slingshot reference from hotbar");
                    }
                    
                    Hatchling_Staff newStaff = currentWeapon.GetComponent<Hatchling_Staff>();
                    if (newStaff != null)
                    {
                        hatchling_Staff = newStaff;
                        Debug.Log("Updated hatchling staff reference from hotbar");
                    }
                }
            }
        }
        
        if (slingshot != null && ammo_Text == null)
        {
            TextMeshProUGUI foundText = slingshot.GetComponentInChildren<TextMeshProUGUI>();
            if (foundText != null && foundText.gameObject.name == "Ammo")
            {
                ammo_Text = foundText;
                Debug.Log("Found Ammo text in Slingshot!");
            }
            else
            {
                foreach (Transform child in slingshot.GetComponentsInChildren<Transform>(true))
                {
                    if (child.name == "Ammo")
                    {
                        ammo_Text = child.GetComponent<TextMeshProUGUI>();
                        if (ammo_Text != null)
                        {
                            Debug.Log("Found Ammo text via recursive search in Slingshot!");
                            break;
                        }
                    }
                }
            }
        }
        
        if (hatchling_Staff != null && minion_Count_Text == null)
        {
            foreach (Transform child in hatchling_Staff.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == "Minion Count")
                {
                    minion_Count_Text = child.GetComponent<TextMeshProUGUI>();
                    if (minion_Count_Text != null)
                    {
                        Debug.Log("Found Minion Count text in Hatchling Staff!");
                        break;
                    }
                }
            }
        }
    }
    
    void UpdateHealthUI()
    {
        if (player_Health == null) return;
        
        int current_Health = player_Health.current_Health;
        int max_Health = player_Health.max_Health;
        int current_Shield = player_Health.GetCurrentShield();
        
        if (health_Bar_Fill != null)
        {
            float fill_Amount = (float)current_Health / max_Health;
            health_Bar_Fill.fillAmount = fill_Amount;
        }
        
        if (health_Text != null)
        {
            health_Text.gameObject.SetActive(current_Shield <= 0);
            
            if (current_Shield <= 0)
            {
                health_Text.text = current_Health + " / " + max_Health;
                health_Text.color = Color.white;
            }
        }
    }
    
    void UpdateManaUI()
    {
        if (player_Mana == null) return;
        
        float current_Mana = player_Mana.GetCurrentMana();
        float max_Mana = player_Mana.GetMaxMana();
        float threshold = player_Mana.GetThreshold();
        
        if (mana_Bar_Fill != null)
        {
            float fill_Amount = current_Mana / max_Mana;
            mana_Bar_Fill.fillAmount = fill_Amount;
            
            if (player_Mana.IsInSecondHalf())
            {
                mana_Bar_Fill.color = mana_Second_Half_Color;
            }
            else
            {
                mana_Bar_Fill.color = original_Mana_Color;
            }
        }
        
        if (mana_Text != null)
        {
            mana_Text.text = Mathf.FloorToInt(current_Mana) + " / " + max_Mana;
            
            if (player_Mana.IsInSecondHalf())
            {
                mana_Text.color = mana_Text_Low_Color;
            }
            else
            {
                mana_Text.color = Color.white;
            }
        }
        
        if (threshold_Line != null && mana_Bar_Background != null)
        {
            float threshold_Percent = threshold / max_Mana;
            threshold_Line.anchoredPosition = new Vector2(mana_Bar_Background.rect.width * threshold_Percent, 0);
        }
    }
    
    void UpdateShieldUI()
    {
        if (player_Health == null) return;
        
        int current_Shield = player_Health.GetCurrentShield();
        int max_Shield = player_Health.max_Overheal - player_Health.max_Health;
        
        if (shield_Bar_Fill != null)
        {
            if (max_Shield > 0)
            {
                float fill_Amount = (float)current_Shield / max_Shield;
                shield_Bar_Fill.fillAmount = fill_Amount;
                shield_Bar_Fill.gameObject.SetActive(current_Shield > 0);
            }
        }
        
        if (shield_Text != null)
        {
            if (current_Shield > 0)
            {
                shield_Text.text = "" + current_Shield;
                shield_Text.color = Color.white;
                shield_Text.gameObject.SetActive(true);
                
                if (current_Shield >= max_Shield * 0.7f)
                {
                    float pulse = Mathf.PingPong(Time.time * 3f, 0.3f) + 0.7f;
                    shield_Text.color = new Color(1f, 1f, 1f, pulse);
                }
            }
            else
            {
                shield_Text.text = "";
                shield_Text.gameObject.SetActive(false);
            }
        }
    }
    
    void UpdateAmmoUI()
    {
        if (slingshot == null)
        {
            slingshot = FindAnyObjectByType<Slingshot>();
            if (slingshot == null) return;
        }
        
        if (ammo_Text == null && slingshot != null)
        {
            foreach (Transform child in slingshot.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == "Ammo")
                {
                    ammo_Text = child.GetComponent<TextMeshProUGUI>();
                    if (ammo_Text != null)
                    {
                        Debug.Log("Found Ammo text in UpdateAmmoUI!");
                        break;
                    }
                }
            }
        }
        
        if (ammo_Text != null)
        {
            int current_Ammo = slingshot.GetCurrentAmmo();
            
            if (current_Ammo > 0)
            {
                ammo_Text.text = current_Ammo.ToString();
                ammo_Text.color = Color.yellow;
                
                if (current_Ammo <= 3)
                {
                    float pulse = Mathf.PingPong(Time.time * 5f, 0.5f) + 0.5f;
                    ammo_Text.color = new Color(1f, 0.5f + pulse * 0.5f, 0f, 1f);
                }
            }
            else
            {
                ammo_Text.text = "∞";
                ammo_Text.color = Color.white;
            }
        }
    }
    
    void UpdateSummonerUI()
    {
        if (minionManager != null)
        {
            int current_Minions = minionManager.GetTotalMinionCount();
            int max_Minions = minionManager.GetGlobalMaxMinions();
            
            if (minion_Count_Text == null && hatchling_Staff != null)
            {
                foreach (Transform child in hatchling_Staff.GetComponentsInChildren<Transform>(true))
                {
                    if (child.name == "Minion Count")
                    {
                        minion_Count_Text = child.GetComponent<TextMeshProUGUI>();
                        if (minion_Count_Text != null)
                        {
                            Debug.Log("Found Minion Count text in UpdateSummonerUI!");
                            break;
                        }
                    }
                }
            }
            
            if (minion_Count_Text != null)
            {
                minion_Count_Text.text = current_Minions + " / " + max_Minions;
                
                if (current_Minions > 0)
                {
                    minion_Count_Text.color = new Color(0.3f, 0.9f, 0.3f, 1f);
                }
                else
                {
                    bool has_Enough_Mana = player_Mana != null && player_Mana.GetCurrentMana() >= 10f;
                    if (has_Enough_Mana)
                    {
                        minion_Count_Text.color = new Color(0.3f, 0.9f, 1f, 1f);
                    }
                    else
                    {
                        minion_Count_Text.color = Color.gray;
                    }
                }
            }
        }
        else if (hatchling_Staff != null)
        {
            if (minion_Count_Text == null)
            {
                foreach (Transform child in hatchling_Staff.GetComponentsInChildren<Transform>(true))
                {
                    if (child.name == "Minion Count")
                    {
                        minion_Count_Text = child.GetComponent<TextMeshProUGUI>();
                        if (minion_Count_Text != null)
                        {
                            Debug.Log("Found Minion Count text in fallback!");
                            break;
                        }
                    }
                }
            }
            
            if (minion_Count_Text != null)
            {
                int current_Minions = hatchling_Staff.GetCurrentMinionCount();
                int max_Minions = hatchling_Staff.GetMaxMinions();
                
                minion_Count_Text.text = current_Minions + " / " + max_Minions;
                
                if (current_Minions > 0)
                {
                    minion_Count_Text.color = new Color(0.3f, 0.9f, 0.3f, 1f);
                }
                else
                {
                    bool has_Enough_Mana = player_Mana != null && player_Mana.GetCurrentMana() >= 10f;
                    if (has_Enough_Mana)
                    {
                        minion_Count_Text.color = new Color(0.3f, 0.9f, 1f, 1f);
                    }
                    else
                    {
                        minion_Count_Text.color = Color.gray;
                    }
                }
            }
        }
    }
    
    public void OnMinionCountChanged(int current, int max)
    {
        if (minion_Count_Text != null)
        {
            minion_Count_Text.text = current + " / " + max;
            
            if (current > 0)
            {
                minion_Count_Text.color = new Color(0.3f, 0.9f, 0.3f, 1f);
            }
            else
            {
                bool has_Enough_Mana = player_Mana != null && player_Mana.GetCurrentMana() >= 10f;
                if (has_Enough_Mana)
                {
                    minion_Count_Text.color = new Color(0.3f, 0.9f, 1f, 1f);
                }
                else
                {
                    minion_Count_Text.color = Color.gray;
                }
            }
        }
    }
    
    void UpdateParryUI()
    {
        if (parry_System == null) return;
        
        bool is_Parrying = parry_System.IsParrying();
        bool can_Parry = parry_System.CanParry();
        float cooldown_Remaining = parry_System.GetCooldownRemaining();
        
        if (parry_Ready_Icon != null)
        {
            parry_Ready_Icon.SetActive(can_Parry && !is_Parrying);
            
            if (can_Parry && !is_Parrying)
            {
                float pulse = Mathf.PingPong(Time.time * 2f, 0.3f) + 0.7f;
                Image icon_Image = parry_Ready_Icon.GetComponent<Image>();
                if (icon_Image != null)
                {
                    icon_Image.color = new Color(1f, pulse, pulse, 1f);
                }
            }
        }
        
        if (parry_Active_Icon != null)
        {
            parry_Active_Icon.SetActive(is_Parrying);
        }
        
        if (parry_Cooldown_Text != null)
        {
            if (!can_Parry && !is_Parrying && cooldown_Remaining > 0)
            {
                parry_Cooldown_Text.text = Mathf.CeilToInt(cooldown_Remaining).ToString();
                parry_Cooldown_Text.gameObject.SetActive(true);
            }
            else
            {
                parry_Cooldown_Text.gameObject.SetActive(false);
            }
        }
    }
    
    // ============ HEALTH POTION UI METHODS ============
    
    void UpdatePotionUI(int remainingCount, float cooldownProgress)
    {
        UpdatePotionCountOnly(remainingCount);
        UpdatePotionCooldown(cooldownProgress);
    }
    
    void UpdatePotionCountOnly(int count)
    {
        if (potionCountText != null)
        {
            if (count > 0)
            {
                potionCountText.text = count.ToString();
                potionCountText.gameObject.SetActive(true);
                
                if (count <= 3)
                {
                    float pulse = Mathf.PingPong(Time.time * 3f, 0.5f) + 0.5f;
                    potionCountText.color = new Color(1f, pulse, pulse, 1f);
                }
                else
                {
                    potionCountText.color = Color.white;
                }
            }
            else
            {
                potionCountText.text = "0";
                potionCountText.color = Color.gray;
            }
        }
        
        if (potionSlotPanel != null)
        {
            potionSlotPanel.SetActive(count > 0);
        }
    }
    
    void UpdatePotionCooldown(float progress)
    {
        if (potionCooldownOverlay != null)
        {
            if (progress > 0f && progress < 1f)
            {
                potionCooldownOverlay.gameObject.SetActive(true);
                potionCooldownOverlay.fillAmount = progress;
                
                if (potionIcon != null)
                {
                    potionIcon.color = new Color(0.5f, 0.5f, 0.5f, 1f);
                }
            }
            else
            {
                potionCooldownOverlay.gameObject.SetActive(false);
                if (potionIcon != null)
                {
                    potionIcon.color = Color.white;
                }
            }
        }
    }
    
    void UpdatePotionCooldownContinuous()
    {
        if (potionUser == null)
        {
            potionUser = FindAnyObjectByType<Potion_User>();
            return;
        }
        
        if (potionUser.IsOnCooldown())
        {
            float progress = potionUser.GetCooldownProgress();
            if (potionCooldownOverlay != null)
            {
                potionCooldownOverlay.fillAmount = progress;
            }
        }
    }
}