using UnityEngine;
using System.Collections;

public class Wooden_Sword : MonoBehaviour
{
    [Header("Weapon Data")]
    public Weapon_Data weaponData;
    
    [Header("References")]
    public Transform attackPoint;
    public LayerMask enemyLayers;
    
    [Header("Animation Settings")]
    public Animator swordAnimator;
    public string swingTriggerName = "Swing";
    public AnimationClip swingAnimationClip;
    
    [Header("Visual Effects")]
    public GameObject slashEffect;
    
    private float nextAttackTime = 0f;
    private bool isAttacking = false;
    private AudioSource audioSource;
    
    public string weaponName 
    { 
        get { return weaponData != null ? weaponData.weapon_Name : "Wooden Sword"; }
        set { if (weaponData != null) weaponData.weapon_Name = value; }
    }
    
    public Sprite weaponIcon 
    { 
        get { return weaponData != null ? weaponData.weapon_Icon : null; }
        set { if (weaponData != null) weaponData.weapon_Icon = value; }
    }
    
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f;
        }
        
        if (weaponData == null)
        {
            Debug.LogError("Weapon_Data not assigned to Wooden_Sword!");
        }
        
        // Setup Animator
        SetupAnimator();
    }
    
    void SetupAnimator()
    {
        // If no animator assigned, try to get one
        if (swordAnimator == null)
        {
            swordAnimator = GetComponent<Animator>();
        }
        
        // If still no animator and we have a clip, create one
        if (swordAnimator == null && swingAnimationClip != null)
        {
            // Create animator component
            swordAnimator = gameObject.AddComponent<Animator>();
            
            // Create controller using UnityEditor (only works in Editor, not builds)
            #if UNITY_EDITOR
            var controller = new UnityEditor.Animations.AnimatorController();
            controller.name = "SwordController";
            
            // Get the root state machine
            var rootStateMachine = controller.layers[0].stateMachine;
            
            // ✅ ADD PARAMETER FIRST - This is the important part!
            controller.AddParameter(swingTriggerName, UnityEngine.AnimatorControllerParameterType.Trigger);
            
            // Create states
            var idleState = rootStateMachine.AddState("Idle");
            var swingState = rootStateMachine.AddState("Swing");
            
            // Assign animation clip to swing state
            if (swingAnimationClip != null)
            {
                swingState.motion = swingAnimationClip;
            }
            
            // ✅ CREATE IDLE → SWING TRANSITION WITH PROPER CONDITION
            var idleToSwing = idleState.AddTransition(swingState);
            idleToSwing.AddCondition(UnityEditor.Animations.AnimatorConditionMode.If, 0, swingTriggerName);
            idleToSwing.hasExitTime = false;
            idleToSwing.duration = 0.1f;
            
            // ✅ CREATE SWING → IDLE TRANSITION
            var swingToIdle = swingState.AddTransition(idleState);
            swingToIdle.hasExitTime = true;
            swingToIdle.exitTime = 1f;
            swingToIdle.duration = 0.1f;
            
            // Set idle as default state
            rootStateMachine.defaultState = idleState;
            
            // Apply controller to animator
            swordAnimator.runtimeAnimatorController = controller;
            
            Debug.Log("Sword Animator Controller created with parameter: " + swingTriggerName);
            #endif
        }
        else if (swordAnimator != null)
        {
            // Check if the parameter exists in the existing controller
            bool hasParameter = false;
            if (swordAnimator.runtimeAnimatorController != null)
            {
                foreach (var param in swordAnimator.parameters)
                {
                    if (param.name == swingTriggerName)
                    {
                        hasParameter = true;
                        break;
                    }
                }
                
                if (!hasParameter)
                {
                    Debug.LogWarning($"Parameter '{swingTriggerName}' not found in Animator Controller! Please add it manually.");
                    Debug.Log("To fix: Open Animator window, click Parameters tab, click +, select Trigger, name it '" + swingTriggerName + "'");
                }
                else
                {
                    Debug.Log("Animator ready with parameter: " + swingTriggerName);
                }
            }
        }
        else
        {
            Debug.LogWarning("Animator or Animation Clip not assigned!");
        }
    }
    
    void Update()
    {
        if (weaponData == null) return;
        
        if (Input_Manager.Instance != null && Input_Manager.Instance.GetMouseButton(0) && Time.time >= nextAttackTime && !isAttacking)
        {
            Attack();
            nextAttackTime = Time.time + weaponData.attack_Speed;
        }
    }
    
    float GetRandomizedDamage(float baseDamageValue)
    {
        float multiplier = Random.Range(weaponData.min_Damage_Multiplier, weaponData.max_Damage_Multiplier);
        float randomizedDamage = baseDamageValue * multiplier;
        return Mathf.Round(randomizedDamage);
    }
    
    void Attack()
    {
        StartCoroutine(PerformAttack());
    }
    
    IEnumerator PerformAttack()
    {
        isAttacking = true;
        
        // Trigger the animation
        if (swordAnimator != null)
        {
            swordAnimator.SetTrigger(swingTriggerName);
            Debug.Log("Swing animation triggered!");
        }
        
        // Play swing sound
        if (SoundManager.Instance != null && weaponData.attack_Sound != null)
        {
            SoundManager.Instance.PlayRandomizedSound(weaponData.attack_Sound, 0.9f, 1.1f);
        }
        
        // Visual effect
        if (slashEffect != null && attackPoint != null)
        {
            GameObject effect = Instantiate(slashEffect, attackPoint.position, attackPoint.rotation);
            Destroy(effect, 0.2f);
        }
        
        // Wait for hit timing
        float hitDelay = swingAnimationClip != null ? swingAnimationClip.length * 0.3f : 0.15f;
        yield return new WaitForSeconds(hitDelay);
        
        // Hit detection
        Collider[] hitEnemies = Physics.OverlapBox(attackPoint.position, 
            new Vector3(weaponData.attack_Width, weaponData.attack_Height, weaponData.attack_Range), 
            attackPoint.rotation, enemyLayers);
        
        float finalDamage = GetRandomizedDamage(weaponData.base_Damage);
        
        foreach (Collider enemy in hitEnemies)
        {
            Titanhorn_AI boss = enemy.GetComponent<Titanhorn_AI>();
            if (boss != null)
            {
                boss.TakeDamage((int)finalDamage);
                Debug.Log($"Wooden Sword hit for {finalDamage} damage!");
                
                if (SoundManager.Instance != null && weaponData.hit_Sound != null)
                {
                    SoundManager.Instance.PlayRandomizedSound(weaponData.hit_Sound, 0.8f, 1.2f);
                }
            }
        }
        
        // Wait for animation to finish
        float animLength = swingAnimationClip != null ? swingAnimationClip.length : 0.2f;
        float remainingTime = Mathf.Max(0, animLength - hitDelay);
        yield return new WaitForSeconds(remainingTime + 0.1f);
        
        isAttacking = false;
    }
    
    void OnDrawGizmosSelected()
    {
        if (attackPoint == null || weaponData == null) return;
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(attackPoint.position, new Vector3(weaponData.attack_Width, weaponData.attack_Height, weaponData.attack_Range));
    }
}