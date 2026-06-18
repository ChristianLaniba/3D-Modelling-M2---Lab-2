using UnityEngine;
using System.Collections;

public class Hatchling_Minion : MonoBehaviour
{
    [Header("Minion Stats")]
    private float damage = 4f;
    private float attackCooldown = 0.4f;
    private float moveSpeed = 8f;
    private float followRange = 15f;
    private float attackRange = 1.5f;
    private int maxAttacksBeforeWeaken = 25;
    private int currentAttackCount = 0;
    private bool isWeakened = false;
    private bool isRetreated = false;
    
    [Header("Audio")]
    public AudioClip[] idleSounds;
    public float minSoundInterval = 5f;
    public float maxSoundInterval = 30f;
    public float soundRadius = 15f;
    public float soundVolume = 0.7f;
    private float nextSoundTime;
    
    [Header("Attack Settings")]
    public float dashSpeed = 25f;
    public float uTurnDistance = 6f;
    public float accelerationDistance = 10f;
    
    [Header("Orbital Settings")]
    public float orbitRadius = 2.2f;
    public float orbitHeight = 1f;
    public float orbitSpeed = 180f;
    public float orbitSmoothTime = 0.3f;
    
    [Header("Following Settings")]
    public float followDistance = 3f;
    public float followSmoothTime = 0.2f;
    
    [Header("Movement Detection")]
    public float movementThreshold = 0.01f;
    
    [Header("Attack Variation")]
    public float attackAngleVariation = 30f;
    public float attackOffsetDistance = 2f;
    
    [Header("Visual Effects")]
    public Material normalMaterial;
    public Material weakenedMaterial;
    private Renderer minionRenderer;
    
    [Header("Damage Randomization")]
    private float minDamageMultiplier = 0.9f;
    private float maxDamageMultiplier = 1.2f;
    
    private Transform player;
    private Transform target;
    private SummonerWeapon owner;
    private float nextAttackTime = 0f;
    private bool isAttacking = false;
    private bool hasDamagedThisPass = false;
    private float currentMoveSpeed;
    private bool isReturningAfterAttack = false;
    private Vector3 followVelocity;
    private float orbitAngle;
    private float idleBobTimer;
    private float uniqueOrbitRadius;
    private bool hasInitializedOrbit = false;
    private int minionId;
    private float uniqueAttackAngleOffset;
    
    private Vector3 lastPlayerPosition;
    
    private AudioSource audioSource;
    private Minion_Manager minionManager;
    
    public void Initialize(SummonerWeapon ownerRef, float dmg, float atkCd, float speed, float follow, float atkRange, int maxAttacks, float minDmgMult, float maxDmgMult)
    {
        owner = ownerRef;
        damage = dmg;
        attackCooldown = atkCd;
        moveSpeed = speed;
        followRange = follow;
        attackRange = atkRange;
        maxAttacksBeforeWeaken = maxAttacks;
        minDamageMultiplier = minDmgMult;
        maxDamageMultiplier = maxDmgMult;
        currentMoveSpeed = moveSpeed;
        
        player = GameObject.FindGameObjectWithTag("Player").transform;
        minionRenderer = GetComponent<Renderer>();
        
        if (minionRenderer != null)
        {
            normalMaterial = minionRenderer.material;
        }
        
        // Find minion manager
        minionManager = FindAnyObjectByType<Minion_Manager>();
        
        uniqueOrbitRadius = orbitRadius + Random.Range(-0.2f, 0.2f);
        uniqueAttackAngleOffset = Random.Range(-attackAngleVariation, attackAngleVariation);
        
        Titanhorn_AI boss = FindAnyObjectByType<Titanhorn_AI>();
        if (boss != null)
        {
            Collider bossCollider = boss.GetComponent<Collider>();
            Collider minionCollider = GetComponent<Collider>();
            if (bossCollider != null && minionCollider != null)
            {
                Physics.IgnoreCollision(bossCollider, minionCollider, true);
            }
        }
        
        idleBobTimer = Random.Range(0f, Mathf.PI * 2f);
        lastPlayerPosition = player.position;
        
        // Setup 3D audio source
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = 1f;
        audioSource.minDistance = 1f;
        audioSource.maxDistance = soundRadius;
        audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
        audioSource.volume = soundVolume;
        
        // Set random sound interval
        nextSoundTime = Time.time + Random.Range(minSoundInterval, maxSoundInterval);
    }
    
    void Update()
    {
        if (isRetreated) return;
        
        // Play random idle sounds (per minion, with 3D positioning)
        if (Time.time >= nextSoundTime && idleSounds != null && idleSounds.Length > 0)
        {
            PlayIdleSound();
            nextSoundTime = Time.time + Random.Range(minSoundInterval, maxSoundInterval);
        }
        
        Player_Health playerHealth = player.GetComponent<Player_Health>();
        if (playerHealth != null && playerHealth.IsDead())
        {
            Die();
            return;
        }
        
        if (!hasInitializedOrbit && owner != null)
        {
            // Get minion ID from the owner if possible
            Hatchling_Staff staffOwner = owner as Hatchling_Staff;
            if (staffOwner != null)
            {
                minionId = staffOwner.GetMinionIndex(this);
                int totalMinions = staffOwner.GetCurrentMinionCount();
                
                if (totalMinions > 0)
                {
                    float angleStep = 360f / totalMinions;
                    orbitAngle = angleStep * minionId;
                    orbitAngle += Random.Range(-15f, 15f);
                    hasInitializedOrbit = true;
                }
            }
            else
            {
                // Fallback - just assign a random angle
                orbitAngle = Random.Range(0f, 360f);
                hasInitializedOrbit = true;
            }
        }
        
        bool isPlayerMoving = Vector3.Distance(player.position, lastPlayerPosition) > movementThreshold;
        lastPlayerPosition = player.position;
        
        if (target == null)
        {
            FindTarget();
        }
        
        UpdateMovementSpeed();
        
        if (isReturningAfterAttack)
        {
            ReturnToSafeDistance();
            return;
        }
        
        if (target != null && !isAttacking)
        {
            float distanceToTarget = Vector3.Distance(transform.position, target.position);
            
            if (distanceToTarget <= attackRange && Time.time >= nextAttackTime)
            {
                StartCoroutine(FlyThroughAttack());
            }
            else if (distanceToTarget > attackRange)
            {
                MoveTowardTarget();
            }
            else
            {
                HoverNearTarget();
            }
        }
        else if (!isAttacking)
        {
            if (isPlayerMoving)
            {
                FollowPlayer();
            }
            else
            {
                OrbitAroundPlayer();
            }
        }
    }
    
    void PlayIdleSound()
    {
        if (audioSource == null) return;
        
        AudioClip randomSound = idleSounds[Random.Range(0, idleSounds.Length)];
        if (randomSound != null)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(randomSound, soundVolume);
        }
    }
    
    void OrbitAroundPlayer()
    {
        if (player == null) return;
        
        orbitAngle += orbitSpeed * Time.deltaTime;
        if (orbitAngle >= 360f) orbitAngle -= 360f;
        
        float rad = orbitAngle * Mathf.Deg2Rad;
        float x = Mathf.Cos(rad) * uniqueOrbitRadius;
        float z = Mathf.Sin(rad) * uniqueOrbitRadius;
        
        Vector3 desiredPosition = player.position + new Vector3(x, orbitHeight, z);
        
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref followVelocity, orbitSmoothTime);
        
        Vector3 tangentDirection = new Vector3(-Mathf.Sin(rad), 0, Mathf.Cos(rad));
        if (tangentDirection != Vector3.zero)
        {
            Quaternion desiredRotation = Quaternion.LookRotation(tangentDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, 5f * Time.deltaTime);
        }
        
        float bob = Mathf.Sin(Time.time * 4f + idleBobTimer) * 0.08f;
        transform.position += Vector3.up * bob * Time.deltaTime;
    }
    
    void FollowPlayer()
    {
        if (player == null) return;
        
        Vector3 playerForward = player.forward;
        Vector3 desiredOffset = -playerForward * followDistance;
        
        desiredOffset += player.right * Mathf.Sin(minionId * 2f) * 0.5f;
        
        Vector3 desiredPosition = player.position + desiredOffset;
        
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref followVelocity, followSmoothTime);
        
        if (playerForward != Vector3.zero)
        {
            Quaternion desiredRotation = Quaternion.LookRotation(playerForward);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, 5f * Time.deltaTime);
        }
        
        float bob = Mathf.Sin(Time.time * 3f + idleBobTimer) * 0.08f;
        transform.position += Vector3.up * bob * Time.deltaTime;
    }
    
    void ReturnToSafeDistance()
    {
        if (target == null)
        {
            isReturningAfterAttack = false;
            FollowPlayer();
            return;
        }
        
        Vector3 awayDirection = (transform.position - target.position).normalized;
        Vector3 targetPosition = target.position + awayDirection * (attackRange + 3f);
        
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
        
        if (awayDirection != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(awayDirection), 5f * Time.deltaTime);
        }
        
        float distanceToTarget = Vector3.Distance(transform.position, target.position);
        if (distanceToTarget >= attackRange + 2f)
        {
            isReturningAfterAttack = false;
            Debug.Log($"Minion {minionId} returned from attack!");
        }
    }
    
    void UpdateMovementSpeed()
    {
        if (target == null)
        {
            currentMoveSpeed = moveSpeed;
            return;
        }
        
        float distanceToTarget = Vector3.Distance(transform.position, target.position);
        
        if (distanceToTarget > accelerationDistance)
        {
            currentMoveSpeed = moveSpeed * 2.5f;
        }
        else
        {
            currentMoveSpeed = moveSpeed;
        }
    }
    
    void FindTarget()
    {
        Titanhorn_AI boss = FindAnyObjectByType<Titanhorn_AI>();
        if (boss != null)
        {
            target = boss.transform;
            Collider bossCollider = boss.GetComponent<Collider>();
            Collider minionCollider = GetComponent<Collider>();
            if (bossCollider != null && minionCollider != null)
            {
                Physics.IgnoreCollision(bossCollider, minionCollider, true);
            }
            return;
        }
        
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemies.Length > 0)
        {
            float closest = Mathf.Infinity;
            foreach (GameObject enemy in enemies)
            {
                float dist = Vector3.Distance(transform.position, enemy.transform.position);
                if (dist < closest && dist <= followRange)
                {
                    closest = dist;
                    target = enemy.transform;
                }
            }
        }
    }
    
    void MoveTowardTarget()
    {
        Vector3 direction = (target.position - transform.position).normalized;
        transform.position += direction * currentMoveSpeed * Time.deltaTime;
        
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), 5f * Time.deltaTime);
        }
    }
    
    void HoverNearTarget()
    {
        if (target != null)
        {
            Vector3 direction = (target.position - transform.position).normalized;
            if (direction != Vector3.zero)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), 5f * Time.deltaTime);
            }
            
            float distanceToTarget = Vector3.Distance(transform.position, target.position);
            if (distanceToTarget < attackRange - 0.5f)
            {
                Vector3 awayDirection = (transform.position - target.position).normalized;
                transform.position += awayDirection * moveSpeed * Time.deltaTime;
            }
        }
        
        float bob = Mathf.Sin(Time.time * 3f + idleBobTimer) * 0.08f;
        transform.position += Vector3.up * bob * Time.deltaTime;
    }
    
    IEnumerator FlyThroughAttack()
    {
        isAttacking = true;
        hasDamagedThisPass = false;
        
        if (target == null)
        {
            isAttacking = false;
            yield break;
        }
        
        float attackRad = (orbitAngle + uniqueAttackAngleOffset) * Mathf.Deg2Rad;
        
        Vector3 startOffset = new Vector3(Mathf.Cos(attackRad), 0, Mathf.Sin(attackRad)) * attackOffsetDistance;
        Vector3 startPos = target.position + startOffset;
        
        Vector3 attackDirection = (target.position - startPos).normalized;
        Vector3 endPos = target.position + attackDirection * uTurnDistance;
        
        transform.position = startPos;
        
        float flyTime = Vector3.Distance(startPos, endPos) / dashSpeed;
        float elapsed = 0f;
        
        Collider minionCollider = GetComponent<Collider>();
        if (minionCollider != null) minionCollider.enabled = false;
        
        while (elapsed < flyTime)
        {
            float t = elapsed / flyTime;
            transform.position = Vector3.Lerp(startPos, endPos, t);
            elapsed += Time.deltaTime;
            
            if (!hasDamagedThisPass && Vector3.Distance(transform.position, target.position) < 1.5f)
            {
                DealDamage();
                hasDamagedThisPass = true;
            }
            
            yield return null;
        }
        
        transform.position = endPos;
        
        if (minionCollider != null) minionCollider.enabled = true;
        
        isReturningAfterAttack = true;
        isAttacking = false;
        nextAttackTime = Time.time + attackCooldown;
    }
    
    void DealDamage()
    {
        if (target == null) return;
        
        float finalDamage;
        
        if (isWeakened)
        {
            finalDamage = GetRandomizedDamage(damage * 0.25f);
        }
        else
        {
            finalDamage = GetRandomizedDamage(damage);
        }
        
        Titanhorn_AI boss = target.GetComponent<Titanhorn_AI>();
        if (boss != null)
        {
            boss.TakeDamage((int)finalDamage);
            Debug.Log($"Hatchling {minionId} flew through Titanhorn for {finalDamage} damage!");
            
            if (!isWeakened)
            {
                currentAttackCount++;
                
                // Record attack with manager
                if (minionManager != null)
                {
                    minionManager.RecordMinionAttack(gameObject);
                }
                
                if (currentAttackCount >= maxAttacksBeforeWeaken)
                {
                    Weaken();
                }
            }
        }
    }
    
    float GetRandomizedDamage(float baseDamageValue)
    {
        float multiplier = Random.Range(minDamageMultiplier, maxDamageMultiplier);
        float randomizedDamage = baseDamageValue * multiplier;
        return Mathf.Round(randomizedDamage);
    }
    
    void Weaken()
    {
        isWeakened = true;
        
        if (minionRenderer != null && weakenedMaterial != null)
        {
            minionRenderer.material = weakenedMaterial;
        }
        else if (minionRenderer != null)
        {
            minionRenderer.material.color = new Color(0.8f, 0.2f, 0.8f, 1f);
        }
        
        Debug.Log($"Hatchling {minionId} is weakened! Turned purple!");
    }
    
    public void Retreat()
    {
        if (isRetreated) return;
        
        isRetreated = true;
        isAttacking = false;
        isReturningAfterAttack = false;
        
        isWeakened = false;
        currentAttackCount = 0;
        
        if (minionRenderer != null && normalMaterial != null)
        {
            minionRenderer.material = normalMaterial;
        }
        
        // Stop audio when retreating
        if (audioSource != null)
        {
            audioSource.Stop();
        }
        
        StartCoroutine(RetreatAndDestroy());
    }
    
    public void Die()
    {
        if (isRetreated) return;
        
        isRetreated = true;
        
        // Stop audio when dying
        if (audioSource != null)
        {
            audioSource.Stop();
        }
        
        if (owner != null)
        {
            owner.OnMinionDied(gameObject);
        }
        
        Destroy(gameObject);
    }
    
    IEnumerator RetreatAndDestroy()
    {
        float timeout = 2f;
        float elapsed = 0f;
        
        while (elapsed < timeout && Vector3.Distance(transform.position, player.position) > 2f)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            float retreatSpeed = moveSpeed * 3f;
            transform.position += direction * retreatSpeed * Time.deltaTime;
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        if (owner != null)
        {
            owner.OnMinionDied(gameObject);
        }
        
        Destroy(gameObject);
    }
    
    public int GetRemainingAttacks()
    {
        if (minionManager != null)
        {
            return minionManager.GetRemainingAttacksForMinion(gameObject);
        }
        return Mathf.Max(0, maxAttacksBeforeWeaken - currentAttackCount);
    }
    
    public int GetAttacksUsed()
    {
        return currentAttackCount;
    }
    
    public int GetMaxAttacks()
    {
        return maxAttacksBeforeWeaken;
    }
    
    // NEW: Method to check if minion is weakened
    public bool IsWeakened()
    {
        return isWeakened;
    }
}