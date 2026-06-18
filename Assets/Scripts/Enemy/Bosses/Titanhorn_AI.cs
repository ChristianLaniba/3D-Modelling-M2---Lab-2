using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Titanhorn_AI : MonoBehaviour
{
    [Header("Boss Stats")]
    public int maxHealth = 333;
    public int currentHealth;
    
    [Header("UI")]
    public Slider bossHealthBar;
    
    [Header("Attack Patterns")]
    public float dashSpeed = 50f;
    public float dashDistance = 50f;
    public int dashDamage = 35;
    public float shootDelay = 0.5f;
    public GameObject projectilePrefab;
    public Transform shootPoint;
    
    [Header("Leap Attack Settings")]
    public int leapDamage = 40;
    public float leapStareDuration = 1.5f;
    public float leapHeight = 8f;
    public float leapSpeed = 15f;
    public float leapCooldown = 3f;
    public float leapKnockbackForce = 14f;
    public Color leapStareColor = new Color(1f, 0.3f, 0.8f, 1f);
    
    [Header("Movement & Rotation")]
    public float rotationSpeed = 180f;
    public float movementSmoothTime = 0.3f;
    
    [Header("Damage Types")]
    public int contactDamage = 20;
    public float contactDamageCooldown = 1f;
    
    [Header("Damage Randomization")]
    public float minDamageMultiplier = 0.9f;
    public float maxDamageMultiplier = 1.2f;
    
    [Header("Dash Lock-On Settings")]
    public float lockOnDistance = 12f;
    public float lockOnDuration = 2f;
    public float dashRestTime = 1f;
    
    [Header("Hitbox Settings")]
    public float contactHitboxPadding = 0.5f;
    public float dashHitboxPadding = 0.8f;
    public bool showHitboxGizmo = true;
    
    [Header("Visual Effects")]
    public Color lockOnColor = Color.red;
    public GameObject lockOnParticleEffect;
    
    [Header("Boss Audio")]
    public AudioClip[] hitSounds;           // Multiple hit sound effects
    public AudioClip roarSound;
    public AudioClip dashSound;
    public AudioClip shootSound;
    public AudioClip deathSound;
    public AudioClip lockOnSound;
    
    private AudioSource audioSource;
    
    private Transform player;
    private bool isDashing = false;
    private bool isResting = false;
    private bool isLockingOn = false;
    private bool isLeaping = false;
    private bool isStaring = false;
    private float nextAttackTime;
    private Material bossMaterial;
    private Color originalColor;
    private Vector3 lockOnPosition;
    private bool hasRoared = false;
    private bool isDead = false;
    private bool hasDealtDashDamage = false;
    private float lastContactDamageTime = -999f;
    private Vector3 bossHalfExtents;
    private Vector3 leapTargetPosition;
    private float leapDuration;
    private float startLeapY;
    private Vector3 targetPosition;
    private Vector3 currentVelocity;
    private Quaternion targetRotation;
    
    void Start()
    {
        currentHealth = maxHealth;
        player = GameObject.FindGameObjectWithTag("Player").transform;
        
        Vector3 bossScale = transform.localScale;
        bossHalfExtents = new Vector3(bossScale.x / 2f, bossScale.y / 2f, bossScale.z / 2f);
        
        Debug.Log($"Titanhorn half extents: {bossHalfExtents}");
        
        if (bossHealthBar != null)
        {
            bossHealthBar.minValue = 0f;
            bossHealthBar.maxValue = 1f;
            bossHealthBar.value = 1f;
        }
        
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            bossMaterial = renderer.material;
            originalColor = bossMaterial.color;
        }
        
        // Setup audio source
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f; // 3D sound
            audioSource.minDistance = 5f;
            audioSource.maxDistance = 30f;
        }
        
        // Play roar sound on spawn
        PlayRoarSound();
        
        targetRotation = transform.rotation;
    }
    
    void PlayRoarSound()
    {
        if (!hasRoared && roarSound != null)
        {
            if (audioSource != null)
            {
                audioSource.PlayOneShot(roarSound);
            }
            hasRoared = true;
        }
    }
    
    void PlayHitSound()
    {
        if (hitSounds != null && hitSounds.Length > 0)
        {
            AudioClip randomHitSound = hitSounds[Random.Range(0, hitSounds.Length)];
            if (randomHitSound != null && audioSource != null)
            {
                audioSource.pitch = Random.Range(0.9f, 1.1f);
                audioSource.PlayOneShot(randomHitSound);
                audioSource.pitch = 1f;
            }
        }
    }
    
    void PlayBossSound(AudioClip clip, float pitchMin = 0.9f, float pitchMax = 1.1f)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.pitch = Random.Range(pitchMin, pitchMax);
            audioSource.PlayOneShot(clip);
            audioSource.pitch = 1f;
        }
    }
    
    float GetRandomizedDamage(int baseDamage)
    {
        float multiplier = Random.Range(minDamageMultiplier, maxDamageMultiplier);
        float randomizedDamage = baseDamage * multiplier;
        return Mathf.Round(randomizedDamage);
    }
    
    void Update()
    {
        if (isDead) return;
        if (player == null) return;
        
        if (!isDashing && !isLeaping && !isLockingOn && !isStaring)
        {
            SmoothLookAtPlayer();
        }
        
        if (!isDashing && !isLeaping)
        {
            CheckContactDamage();
        }
        
        if (isDashing)
        {
            CheckDashHit();
        }
        
        if (isLeaping)
        {
            CheckLeapHit();
        }
        
        if (Time.time >= nextAttackTime && !isDashing && !isResting && !isLockingOn && !isLeaping && !isStaring)
        {
            int attackChoice = Random.Range(0, 3);
            
            if (attackChoice == 0)
                StartCoroutine(LockOnDashAttack());
            else if (attackChoice == 1)
                StartCoroutine(ShootAttack());
            else
                StartCoroutine(LeapAttack());
            
            nextAttackTime = Time.time + Random.Range(2f, 4f);
        }
    }
    
    void SmoothLookAtPlayer()
    {
        if (player == null) return;
        
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0;
        
        if (direction != Vector3.zero)
        {
            targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
    
    void SmoothMoveToPosition(Vector3 target)
    {
        transform.position = Vector3.SmoothDamp(transform.position, target, ref currentVelocity, movementSmoothTime);
    }
    
    void ApplyKnockbackToPlayer(float force)
    {
        if (player == null) return;
        
        Vector3 knockbackDirection = (player.position - transform.position).normalized;
        if (knockbackDirection == Vector3.zero) knockbackDirection = Vector3.forward;
        knockbackDirection.y = 0.3f;
        
        Rigidbody playerRb = player.GetComponent<Rigidbody>();
        CharacterController playerController = player.GetComponent<CharacterController>();
        
        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector3.zero;
            playerRb.AddForce(knockbackDirection * force, ForceMode.Impulse);
            Debug.Log($"Applied smooth knockback! Force: {force}");
        }
        else if (playerController != null)
        {
            StartCoroutine(SmoothKnockbackMovement(playerController, knockbackDirection, force));
        }
    }
    
    IEnumerator SmoothKnockbackMovement(CharacterController controller, Vector3 direction, float force)
    {
        float knockbackTime = 0.2f;
        float elapsed = 0f;
        float speed = force;
        
        while (elapsed < knockbackTime)
        {
            float t = elapsed / knockbackTime;
            float currentSpeed = Mathf.Lerp(speed, 0, t);
            controller.Move(direction * currentSpeed * Time.deltaTime);
            elapsed += Time.deltaTime;
            yield return null;
        }
    }
    
    IEnumerator EnsurePlayerNotClipping()
    {
        yield return new WaitForSeconds(0.1f);
        
        if (player == null) yield break;
        
        bool isInsideBoss = IsPlayerCollidingWithBoss(contactHitboxPadding);
        bool isBelowGround = player.position.y < 0.5f;
        
        if (isInsideBoss || isBelowGround)
        {
            Debug.Log($"Player stuck! Applying emergency smooth push...");
            
            Vector3 pushDirection = (player.position - transform.position).normalized;
            if (pushDirection == Vector3.zero) pushDirection = Vector3.right;
            pushDirection.y = 0.5f;
            
            Rigidbody playerRb = player.GetComponent<Rigidbody>();
            if (playerRb != null)
            {
                playerRb.linearVelocity = Vector3.zero;
                playerRb.AddForce(pushDirection * 12f, ForceMode.Impulse);
            }
            else
            {
                CharacterController playerController = player.GetComponent<CharacterController>();
                if (playerController != null)
                {
                    StartCoroutine(SmoothKnockbackMovement(playerController, pushDirection, 12f));
                }
            }
        }
    }
    
    void CheckLeapHit()
    {
        if (player == null) return;
        if (hasDealtDashDamage) return;
        
        if (IsPlayerCollidingWithBoss(dashHitboxPadding))
        {
            Player_Health playerHealth = player.GetComponent<Player_Health>();
            Parry_System parrySystem = player.GetComponent<Parry_System>();
            
            if (playerHealth != null)
            {
                if (parrySystem != null && parrySystem.IsParrying())
                {
                    parrySystem.TryParry(gameObject, leapDamage);
                    Debug.Log("Player parried the leap attack!");
                    hasDealtDashDamage = true;
                    ApplyKnockbackToPlayer(8f);
                    return;
                }
                
                float finalDamage = GetRandomizedDamage(leapDamage);
                playerHealth.TakeDamage((int)finalDamage);
                hasDealtDashDamage = true;
                Debug.Log($"Leap hit! Titanhorn landed on player for {finalDamage} damage");
                
                ApplyKnockbackToPlayer(leapKnockbackForce);
                StartCoroutine(EnsurePlayerNotClipping());
            }
        }
    }
    
    bool IsPlayerCollidingWithBoss(float padding)
    {
        if (player == null) return false;
        
        Vector3 playerPos = player.position;
        Vector3 bossPos = transform.position;
        
        float xRange = bossHalfExtents.x + padding;
        float yRange = bossHalfExtents.y + padding;
        float zRange = bossHalfExtents.z + padding;
        
        bool collisionX = Mathf.Abs(playerPos.x - bossPos.x) <= xRange;
        bool collisionY = Mathf.Abs(playerPos.y - bossPos.y) <= yRange;
        bool collisionZ = Mathf.Abs(playerPos.z - bossPos.z) <= zRange;
        
        return collisionX && collisionY && collisionZ;
    }
    
    void CheckContactDamage()
    {
        if (player == null) return;
        if (Time.time - lastContactDamageTime < contactDamageCooldown) return;
        
        if (IsPlayerCollidingWithBoss(contactHitboxPadding))
        {
            Player_Health playerHealth = player.GetComponent<Player_Health>();
            Parry_System parrySystem = player.GetComponent<Parry_System>();
            
            if (playerHealth != null)
            {
                if (parrySystem != null && parrySystem.IsParrying())
                {
                    parrySystem.TryParry(gameObject, contactDamage);
                    Debug.Log("Player parried the contact damage!");
                    lastContactDamageTime = Time.time;
                    return;
                }
                
                if (!isDashing && !isLeaping)
                {
                    float finalDamage = GetRandomizedDamage(contactDamage);
                    playerHealth.TakeDamage((int)finalDamage);
                    lastContactDamageTime = Time.time;
                    Debug.Log($"Contact damage! Player touched Titanhorn for {finalDamage} damage");
                    ApplyKnockbackToPlayer(6f);
                }
            }
        }
    }
    
    void CheckDashHit()
    {
        if (player == null) return;
        
        if (IsPlayerCollidingWithBoss(dashHitboxPadding))
        {
            Player_Health playerHealth = player.GetComponent<Player_Health>();
            Parry_System parrySystem = player.GetComponent<Parry_System>();
            
            if (playerHealth != null)
            {
                if (parrySystem != null && parrySystem.IsParrying())
                {
                    if (!hasDealtDashDamage)
                    {
                        parrySystem.TryParry(gameObject, dashDamage);
                        Debug.Log("Player parried the dash attack!");
                        hasDealtDashDamage = true;
                    }
                    return;
                }
                
                if (!hasDealtDashDamage)
                {
                    float finalDamage = GetRandomizedDamage(dashDamage);
                    playerHealth.TakeDamage((int)finalDamage);
                    hasDealtDashDamage = true;
                    Debug.Log($"Dash hit! Titanhorn dashed into player for {finalDamage} damage");
                    ApplyKnockbackToPlayer(10f);
                }
            }
        }
    }
    
    IEnumerator LeapAttack()
    {
        if (isDead) yield break;
        
        isStaring = true;
        
        Debug.Log("Titanhorn is staring before leap!");
        
        PlayBossSound(lockOnSound);
        
        if (bossMaterial != null)
            bossMaterial.color = leapStareColor;
        
        if (lockOnParticleEffect != null)
        {
            GameObject particles = Instantiate(lockOnParticleEffect, transform.position, Quaternion.identity);
            Destroy(particles, leapStareDuration);
        }
        
        float stareStartTime = Time.time;
        float stareEndTime = stareStartTime + leapStareDuration;
        
        while (Time.time < stareEndTime)
        {
            if (isDead) yield break;
            
            if (player != null)
            {
                Vector3 direction = (player.position - transform.position).normalized;
                direction.y = 0;
                if (direction != Vector3.zero)
                {
                    targetRotation = Quaternion.LookRotation(direction);
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * 0.5f * Time.deltaTime);
                }
            }
            
            yield return null;
        }
        
        if (isDead) yield break;
        
        startLeapY = transform.position.y;
        
        Vector3 targetPlayerPos = player.position;
        leapTargetPosition = targetPlayerPos;
        leapTargetPosition.y = startLeapY;
        
        float currentDistance = Vector3.Distance(
            new Vector3(transform.position.x, 0, transform.position.z), 
            new Vector3(leapTargetPosition.x, 0, leapTargetPosition.z));
        leapDuration = Mathf.Clamp(currentDistance / leapSpeed, 0.3f, 1.5f);
        
        Debug.Log($"Leaping! Distance: {currentDistance}, Duration: {leapDuration}");
        
        if (bossMaterial != null)
            bossMaterial.color = Color.white;
        
        yield return new WaitForSeconds(0.1f);
        
        if (isDead) yield break;
        
        isStaring = false;
        isLeaping = true;
        hasDealtDashDamage = false;
        
        if (bossMaterial != null)
            bossMaterial.color = originalColor;
        
        PlayBossSound(dashSound);
        
        Vector3 startPosition = transform.position;
        float leapTimer = 0f;
        bool midAirHit = false;
        
        while (leapTimer < leapDuration)
        {
            if (isDead) yield break;
            
            float t = leapTimer / leapDuration;
            
            float x = Mathf.Lerp(startPosition.x, leapTargetPosition.x, t);
            float z = Mathf.Lerp(startPosition.z, leapTargetPosition.z, t);
            
            float heightMultiplier = Mathf.Sin(t * Mathf.PI);
            float yOffset = heightMultiplier * leapHeight;
            float y = startLeapY + yOffset;
            
            transform.position = new Vector3(x, y, z);
            
            if (!midAirHit && IsPlayerCollidingWithBoss(dashHitboxPadding))
            {
                midAirHit = true;
                Player_Health playerHealth = player.GetComponent<Player_Health>();
                Parry_System parrySystem = player.GetComponent<Parry_System>();
                
                if (playerHealth != null)
                {
                    if (parrySystem != null && parrySystem.IsParrying())
                    {
                        parrySystem.TryParry(gameObject, leapDamage);
                        Debug.Log("Player parried the leap in mid-air!");
                    }
                    else
                    {
                        float finalDamage = GetRandomizedDamage(leapDamage);
                        playerHealth.TakeDamage((int)finalDamage);
                        Debug.Log($"Leap hit in mid-air! Titanhorn hit player for {finalDamage} damage");
                    }
                    hasDealtDashDamage = true;
                    ApplyKnockbackToPlayer(leapKnockbackForce);
                }
            }
            
            leapTimer += Time.deltaTime;
            yield return null;
        }
        
        if (player != null)
        {
            Debug.Log("Applying landing knockback");
            
            Vector3 forceDirection = (player.position - leapTargetPosition).normalized;
            if (forceDirection == Vector3.zero) forceDirection = Vector3.forward;
            forceDirection.y = 0.3f;
            
            Rigidbody playerRb = player.GetComponent<Rigidbody>();
            if (playerRb != null)
            {
                playerRb.linearVelocity = Vector3.zero;
                playerRb.AddForce(forceDirection * 14f, ForceMode.Impulse);
                Debug.Log($"Smooth landing knockback applied with force: 14");
            }
            else
            {
                CharacterController playerController = player.GetComponent<CharacterController>();
                if (playerController != null)
                {
                    StartCoroutine(SmoothKnockbackMovement(playerController, forceDirection, 14f));
                }
            }
        }
        
        transform.position = new Vector3(leapTargetPosition.x, startLeapY, leapTargetPosition.z);
        
        if (bossMaterial != null)
            bossMaterial.color = Color.red;
        
        yield return new WaitForSeconds(0.1f);
        if (bossMaterial != null)
            bossMaterial.color = originalColor;
        
        if (!hasDealtDashDamage)
        {
            CheckLeapHit();
        }
        
        StartCoroutine(EnsurePlayerNotClipping());
        
        Debug.Log($"Leap complete!");
        
        isLeaping = false;
        isResting = true;
        
        yield return new WaitForSeconds(leapCooldown);
        
        isResting = false;
        Debug.Log("Titanhorn ready for next attack");
    }
    
    IEnumerator LockOnDashAttack()
    {
        if (isDead) yield break;
        
        isLockingOn = true;
        hasDealtDashDamage = false;
        
        Debug.Log("Titanhorn is locking on!");
        
        PlayBossSound(lockOnSound);
        
        if (bossMaterial != null)
            bossMaterial.color = lockOnColor;
        
        if (lockOnParticleEffect != null)
        {
            GameObject particles = Instantiate(lockOnParticleEffect, transform.position, Quaternion.identity);
            Destroy(particles, lockOnDuration);
        }
        
        float startTime = Time.time;
        float lockOnEndTime = startTime + lockOnDuration;
        
        while (Time.time < lockOnEndTime)
        {
            if (isDead) yield break;
            
            if (player != null)
            {
                Vector3 directionFromPlayer = (transform.position - player.position).normalized;
                directionFromPlayer.y = 0;
                
                Vector3 targetLockPos = player.position + directionFromPlayer * lockOnDistance;
                targetLockPos.y = transform.position.y;
                
                SmoothMoveToPosition(targetLockPos);
                
                Vector3 lookDirection = (player.position - transform.position).normalized;
                lookDirection.y = 0;
                if (lookDirection != Vector3.zero)
                {
                    targetRotation = Quaternion.LookRotation(lookDirection);
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
                }
                
                lockOnPosition = transform.position;
            }
            
            yield return null;
        }
        
        if (isDead) yield break;
        
        Debug.Log("TITANHORN IS ABOUT TO DASH!");
        
        if (bossMaterial != null)
            bossMaterial.color = Color.white;
        
        yield return new WaitForSeconds(0.2f);
        
        if (isDead) yield break;
        
        isLockingOn = false;
        isDashing = true;
        
        if (bossMaterial != null)
            bossMaterial.color = originalColor;
        
        PlayBossSound(dashSound);
        
        Vector3 dashDirection = (player.position - transform.position).normalized;
        dashDirection.y = 0;
        
        float dashTime = 0f;
        float dashDuration = 0.5f;
        float dashCheckInterval = 0.05f;
        float lastCheckTime = 0f;
        
        while (dashTime < dashDuration)
        {
            if (isDead) yield break;
            
            float step = dashSpeed * Time.deltaTime;
            transform.position += dashDirection * step;
            dashTime += Time.deltaTime;
            
            if (Time.time - lastCheckTime >= dashCheckInterval)
            {
                CheckDashHit();
                lastCheckTime = Time.time;
            }
            
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, dashHitboxPadding);
            foreach (Collider hit in hitColliders)
            {
                if (hit.CompareTag("Player") && !hasDealtDashDamage)
                {
                    Player_Health playerHealth = hit.GetComponent<Player_Health>();
                    Parry_System parrySystem = hit.GetComponent<Parry_System>();
                    
                    if (playerHealth != null)
                    {
                        if (parrySystem != null && parrySystem.IsParrying())
                        {
                            parrySystem.TryParry(gameObject, dashDamage);
                            hasDealtDashDamage = true;
                            Debug.Log("Player parried the dash! (sphere check)");
                        }
                        else
                        {
                            float finalDamage = GetRandomizedDamage(dashDamage);
                            playerHealth.TakeDamage((int)finalDamage);
                            hasDealtDashDamage = true;
                            Debug.Log($"Dash hit! (sphere check) Titanhorn hit player for {finalDamage} damage");
                            ApplyKnockbackToPlayer(10f);
                        }
                    }
                    break;
                }
            }
            
            yield return null;
        }
        
        if (isDead) yield break;
        
        isDashing = false;
        isResting = true;
        
        Debug.Log("Dash complete, resting...");
        
        yield return new WaitForSeconds(dashRestTime);
        
        isResting = false;
        Debug.Log("Titanhorn ready for next attack");
    }
    
    IEnumerator ShootAttack()
    {
        if (isDead) yield break;
        
        isResting = true;
        
        Vector3 awayDirection = (transform.position - player.position).normalized;
        Vector3 targetShootPos = player.position + awayDirection * lockOnDistance;
        targetShootPos.y = transform.position.y;
        
        float moveTime = 0f;
        Vector3 startPos = transform.position;
        
        while (moveTime < 0.5f)
        {
            if (isDead) yield break;
            
            transform.position = Vector3.Lerp(startPos, targetShootPos, moveTime / 0.5f);
            moveTime += Time.deltaTime;
            
            Vector3 lookDirection = (player.position - transform.position).normalized;
            lookDirection.y = 0;
            if (lookDirection != Vector3.zero)
            {
                targetRotation = Quaternion.LookRotation(lookDirection);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * 0.7f * Time.deltaTime);
            }
            
            yield return null;
        }
        
        if (isDead) yield break;
        
        for (int i = 0; i < 5; i++)
        {
            if (isDead) yield break;
            
            Vector3 lookDirection = (player.position - transform.position).normalized;
            lookDirection.y = 0;
            if (lookDirection != Vector3.zero)
            {
                targetRotation = Quaternion.LookRotation(lookDirection);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * 0.5f * Time.deltaTime);
            }
            
            if (projectilePrefab != null && shootPoint != null)
            {
                GameObject proj = Instantiate(projectilePrefab, shootPoint.position, Quaternion.identity);
                Titanhorn_Projectile_1 bossProj = proj.GetComponent<Titanhorn_Projectile_1>();
                if (bossProj != null)
                {
                    Vector3 direction = (player.position - shootPoint.position).normalized;
                    bossProj.Initialize(direction, 15f);
                }
                
                PlayBossSound(shootSound, 0.8f, 1.2f);
            }
            yield return new WaitForSeconds(shootDelay);
        }
        
        isResting = false;
    }
    
    void OnCollisionEnter(Collision collision)
    {
        if (isDead) return;
        
        if ((isDashing || isLeaping) && collision.gameObject.CompareTag("Player"))
        {
            Player_Health playerHealth = collision.gameObject.GetComponent<Player_Health>();
            if (playerHealth != null && !hasDealtDashDamage)
            {
                int damage = isLeaping ? leapDamage : dashDamage;
                float finalDamage = GetRandomizedDamage(damage);
                playerHealth.TakeDamage((int)finalDamage);
                hasDealtDashDamage = true;
                Debug.Log($"{(isLeaping ? "Leap" : "Dash")} collision! Titanhorn hit player for {finalDamage} damage");
                ApplyKnockbackToPlayer(12f);
            }
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (isDead) return;
        
        if ((isDashing || isLeaping) && other.CompareTag("Player"))
        {
            Player_Health playerHealth = other.GetComponent<Player_Health>();
            if (playerHealth != null && !hasDealtDashDamage)
            {
                int damage = isLeaping ? leapDamage : dashDamage;
                float finalDamage = GetRandomizedDamage(damage);
                playerHealth.TakeDamage((int)finalDamage);
                hasDealtDashDamage = true;
                Debug.Log($"{(isLeaping ? "Leap" : "Dash")} trigger! Titanhorn hit player for {finalDamage} damage");
                ApplyKnockbackToPlayer(12f);
            }
        }
    }
    
    public void TakeDamage(int damage)
    {
        if (isDead) return;
        
        currentHealth -= damage;
        Debug.Log($"Titanhorn took {damage} damage! {currentHealth}/{maxHealth} HP left");
        
        // Play random hit sound
        PlayHitSound();
        
        if (bossHealthBar != null && !isDead)
        {
            float healthPercentage = (float)currentHealth / (float)maxHealth;
            bossHealthBar.value = healthPercentage;
        }
        
        if (currentHealth <= 0 && !isDead)
        {
            Die();
        }
    }
    
    void Die()
    {
        if (isDead) return;
        isDead = true;
        
        Debug.Log("Titanhorn defeated!");
        
        // Play death sound
        if (deathSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(deathSound);
        }
        
        if (bossMaterial != null)
            bossMaterial.color = originalColor;
        
        Collider bossCollider = GetComponent<Collider>();
        if (bossCollider != null)
        {
            bossCollider.enabled = false;
        }
        
        isDashing = false;
        isResting = false;
        isLockingOn = false;
        isLeaping = false;
        isStaring = false;
        
        StopAllCoroutines();
        
        if (bossHealthBar != null)
        {
            bossHealthBar.gameObject.SetActive(false);
        }
        
        Destroy(gameObject, 1f);
    }
    
    void OnDrawGizmosSelected()
    {
        if (showHitboxGizmo)
        {
            Vector3 bossSize = transform.localScale;
            
            Gizmos.color = new Color(1f, 0.5f, 0f, 0.3f);
            Vector3 contactSize = bossSize + new Vector3(contactHitboxPadding * 2, contactHitboxPadding * 2, contactHitboxPadding * 2);
            Gizmos.DrawWireCube(transform.position, contactSize);
            
            Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
            Vector3 dashSize = bossSize + new Vector3(dashHitboxPadding * 2, dashHitboxPadding * 2, dashHitboxPadding * 2);
            Gizmos.DrawWireCube(transform.position, dashSize);
            
            Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
            Gizmos.DrawWireCube(transform.position, bossSize);
        }
    }
}