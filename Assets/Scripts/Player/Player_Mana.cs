using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_Mana : MonoBehaviour
{
    [Header("Mana Settings")]
    public float max_Mana = 100f;
    public float current_Mana;
    public float mana_Regen_Rate = 10f;
    public float regen_Delay = 2f;
    
    [Header("Mana Threshold")]
    [SerializeField] private float threshold = 50f;
    public float Threshold 
    { 
        get { return threshold; }
        set { threshold = Mathf.Clamp(value, 0, max_Mana); }
    }
    
    private float last_Mana_Use_Time = -999f;
    
    [Header("UI")]
    public Slider mana_Bar;
    public TextMeshProUGUI mana_Text;
    public Image mana_Bar_Fill;
    public Image threshold_Line;
    
    [Header("UI Colors")]
    public Color first_Half_Color = new Color(0.2f, 0.5f, 1f, 1f);
    public Color second_Half_Color = new Color(1f, 0.5f, 0.2f, 1f);
    
    void Start()
    {
        current_Mana = max_Mana;
        UpdateUI();
    }
    
    void Update()
    {
        if (Time.time - last_Mana_Use_Time >= regen_Delay)
        {
            if (current_Mana < max_Mana)
            {
                RegenerateMana();
            }
        }
    }
    
    void RegenerateMana()
    {
        current_Mana += mana_Regen_Rate * Time.deltaTime;
        current_Mana = Mathf.Clamp(current_Mana, 0, max_Mana);
        UpdateUI();
    }
    
    public bool IsInFirstHalf()
    {
        return current_Mana > threshold;
    }
    
    public bool IsInSecondHalf()
    {
        return current_Mana <= threshold;
    }
    
    public float GetDamageMultiplier()
    {
        return IsInSecondHalf() ? 2f : 1f;
    }
    
    public float GetCostMultiplier()
    {
        return IsInSecondHalf() ? 2f : 1f;
    }
    
    public int GetManaState()
    {
        return IsInSecondHalf() ? 1 : 0;
    }
    
    public bool SpendMana(float base_Cost)
    {
        float final_Cost = base_Cost * GetCostMultiplier();
        return SpendManaRaw(final_Cost);
    }
    
    public bool SpendManaRaw(float amount)
    {
        if (current_Mana >= amount)
        {
            current_Mana -= amount;
            last_Mana_Use_Time = Time.time;
            UpdateUI();
            Debug.Log($"Spent {amount} mana! Mana left: {current_Mana}/{max_Mana} (Half: {(IsInFirstHalf() ? "First" : "Second")})");
            return true;
        }
        else
        {
            Debug.Log($"Not enough mana! Need {amount}, have {current_Mana}");
            return false;
        }
    }
    
    public void AddMana(float amount)
    {
        current_Mana = Mathf.Min(current_Mana + amount, max_Mana);
        UpdateUI();
        Debug.Log($"Gained {amount} mana! Mana: {current_Mana}/{max_Mana}");
    }
    
    void UpdateUI()
    {
        if (mana_Bar != null)
        {
            mana_Bar.maxValue = max_Mana;
            mana_Bar.value = current_Mana;
        }
        
        if (mana_Text != null)
        {
            mana_Text.text = Mathf.FloorToInt(current_Mana) + " / " + max_Mana;
            
            if (IsInSecondHalf())
            {
                mana_Text.color = second_Half_Color;
            }
            else
            {
                mana_Text.color = first_Half_Color;
            }
        }
        
        if (mana_Bar_Fill != null)
        {
            if (IsInSecondHalf())
            {
                mana_Bar_Fill.color = second_Half_Color;
            }
            else
            {
                mana_Bar_Fill.color = first_Half_Color;
            }
        }
    }
    
    public float GetCurrentMana()
    {
        return current_Mana;
    }
    
    public float GetMaxMana()
    {
        return max_Mana;
    }
    
    public float GetThreshold()
    {
        return threshold;
    }
}