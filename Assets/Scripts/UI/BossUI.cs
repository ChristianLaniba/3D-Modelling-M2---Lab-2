using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossUI : MonoBehaviour
{
    public Titanhorn_AI boss;
    public Slider bossHealthBar;
    public TextMeshProUGUI bossNameText;
    
    public string customBossName = "";
    
    void Start()
    {
        if (boss == null)
        {
            boss = FindAnyObjectByType<Titanhorn_AI>();
        }
        
        if (boss != null)
        {
            string bossDisplayName;
            
            if (!string.IsNullOrEmpty(customBossName))
            {
                bossDisplayName = customBossName;
            }
            else
            {
                bossDisplayName = FormatBossName(boss.gameObject.name);
            }
            
            if (bossNameText != null)
            {
                bossNameText.text = bossDisplayName;
            }
            
            Debug.Log($"Boss UI initialized for: {bossDisplayName}");
        }
        
        if (boss != null)
        {
            transform.SetParent(boss.transform);
            transform.localPosition = new Vector3(0, 3.5f, 0);
            transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
        }
    }
    
    string FormatBossName(string rawName)
    {
        string cleanName = rawName.Replace("(Clone)", "");
        string formattedName = System.Text.RegularExpressions.Regex.Replace(cleanName, "(\\B[A-Z])", " $1");
        return formattedName.ToUpper().Trim();
    }
    
    void Update()
    {
        if (boss != null && bossHealthBar != null)
        {
            float healthPercentage = (float)boss.currentHealth / (float)boss.maxHealth;
            bossHealthBar.value = healthPercentage;
        }
        
        if (Camera.main != null)
        {
            transform.LookAt(transform.position + Camera.main.transform.rotation * Vector3.back,
                           Camera.main.transform.rotation * Vector3.up);
        }
    }
}