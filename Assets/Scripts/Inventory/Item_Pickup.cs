using UnityEngine;

public class Item_Pickup : MonoBehaviour
{
    [Header("Item Data")]
    public Item_Data itemData;
    public int amount = 1;
    
    [Header("Physics")]
    public float launchForce = 4f;
    public float gravity = 15f;
    public float groundHeight = 0.1f;
    public float spriteGroundOffset = 0f;
    
    [Header("Visuals")]
    public float rotationSpeed = 90f;
    public float bobSpeed = 2f;
    public float bobHeight = 0.1f;
    public float pickupRadius = 1.5f;
    public float magneticSpeed = 8f;
    public float magneticRange = 3f;
    
    [Header("Ground Check")]
    public LayerMask groundLayers = -1;
    
    [Header("Audio")]
    public AudioClip pickupSound;
    
    private Transform player;
    private bool isMagnetic = false;
    private bool isGrounded = false;
    private Vector3 velocity;
    private float groundY = 0f;
    private Inventory_Manager inventoryManager;
    private float idleBobOffset;
    private SpriteRenderer spriteRenderer;
    
    void Start()
    {
        inventoryManager = FindAnyObjectByType<Inventory_Manager>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        Vector2 randomDir = Random.insideUnitCircle.normalized;
        velocity = new Vector3(randomDir.x, 1f, randomDir.y) * launchForce;
        
        transform.position += new Vector3(0, 0.3f, 0);
        
        idleBobOffset = Random.Range(0f, Mathf.PI * 2f);
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        
        if (itemData != null && spriteRenderer != null && itemData.item_Icon != null)
        {
            spriteRenderer.sprite = itemData.item_Icon;
        }
    }
    
    void Update()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
            return;
        }
        
        if (inventoryManager == null)
        {
            inventoryManager = FindAnyObjectByType<Inventory_Manager>();
        }
        
        if (!isGrounded)
        {
            velocity.y -= gravity * Time.deltaTime;
            transform.position += velocity * Time.deltaTime;
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
            
            RaycastHit hit;
            float rayLength = Mathf.Abs(velocity.y * Time.deltaTime) + 0.5f;
            
            if (Physics.Raycast(transform.position, Vector3.down, out hit, rayLength, groundLayers))
            {
                isGrounded = true;
                
                float spriteVerticalOffset = spriteGroundOffset;
                
                if (spriteVerticalOffset == 0f && spriteRenderer != null && spriteRenderer.sprite != null)
                {
                    Bounds spriteBounds = spriteRenderer.sprite.bounds;
                    float halfHeight = spriteBounds.extents.y * transform.localScale.y;
                    spriteVerticalOffset = halfHeight;
                }
                
                groundY = hit.point.y + groundHeight + spriteVerticalOffset;
                transform.position = new Vector3(transform.position.x, groundY, transform.position.z);
                velocity = Vector3.zero;
            }
        }
        
        float distance = Vector3.Distance(transform.position, player.position);
        
        if (distance <= pickupRadius)
        {
            TryPickup();
            return;
        }
        
        if (distance <= magneticRange && !isMagnetic)
        {
            isMagnetic = true;
        }
        
        if (isMagnetic)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            transform.position += direction * magneticSpeed * Time.deltaTime;
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        }
        else if (isGrounded)
        {
            float bob = Mathf.Sin((Time.time + idleBobOffset) * bobSpeed) * bobHeight;
            transform.position = new Vector3(transform.position.x, groundY + bob, transform.position.z);
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        }
    }
    
    void TryPickup()
    {
        if (inventoryManager == null)
        {
            Debug.LogWarning("Inventory Manager not found! Cannot pick up item.");
            return;
        }
        
        if (itemData == null)
        {
            Debug.LogWarning("No Item_Data assigned to this pickup! Cannot add to inventory.");
            return;
        }
        
        bool wasPickedUp = false;
        
        bool isHealthPotion = (itemData.item_Type == Item_Data.Item_Type.Consumable && itemData.health_Restore > 0);
        
        if (isHealthPotion)
        {
            wasPickedUp = inventoryManager.TryAddToHealthPotionSlot(itemData, amount);
            
            if (wasPickedUp)
            {
                Debug.Log($"Added {amount} {itemData.item_Name} to health potion slot!");
            }
        }
        
        if (!wasPickedUp)
        {
            inventoryManager.AddItem(itemData, amount);
            Debug.Log($"Added {amount} {itemData.item_Name} to inventory");
        }
        
        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, Camera.main.transform.position, 0.5f);
        }
        
        Destroy(gameObject);
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, magneticRange);
        
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, pickupRadius);
    }
}