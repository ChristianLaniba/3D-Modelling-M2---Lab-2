using UnityEngine;

public class Item_Spawner : MonoBehaviour
{
    [Header("Item Settings")]
    public GameObject itemPrefab;  // The Item_Pickup prefab
    public Item_Data itemData;     // Use ScriptableObject instead of individual fields
    public int minAmount = 1;
    public int maxAmount = 3;
    public float spawnInterval = 5f;
    
    [Header("Spawn Area")]
    public Vector3 spawnArea = new Vector3(10f, 2f, 10f);
    public bool randomYPosition = true;
    
    [Header("Visual")]
    public bool showGizmo = true;
    public Color gizmoColor = Color.cyan;
    
    private float spawnTimer;
    
    void Start()
    {
        spawnTimer = spawnInterval;
    }
    
    void Update()
    {
        spawnTimer -= Time.deltaTime;
        
        if (spawnTimer <= 0f)
        {
            SpawnItem();
            spawnTimer = spawnInterval;
        }
    }
    
    void SpawnItem()
    {
        if (itemPrefab == null)
        {
            Debug.LogError("Item prefab not assigned in Item_Spawner!");
            return;
        }
        
        if (itemData == null)
        {
            Debug.LogError("Item_Data not assigned in Item_Spawner!");
            return;
        }
        
        // Calculate random position within spawn area
        Vector3 spawnPos = transform.position + new Vector3(
            Random.Range(-spawnArea.x, spawnArea.x),
            randomYPosition ? Random.Range(0f, spawnArea.y) : 0f,
            Random.Range(-spawnArea.z, spawnArea.z)
        );
        
        // Spawn the item
        GameObject newItem = Instantiate(itemPrefab, spawnPos, Quaternion.identity);
        
        // Configure the item using Item_Data
        Item_Pickup pickup = newItem.GetComponent<Item_Pickup>();
        if (pickup != null)
        {
            pickup.itemData = itemData;
            pickup.amount = Random.Range(minAmount, maxAmount + 1);
        }
        
        Debug.Log($"Spawned {itemData.item_Name} x{pickup?.amount} at {spawnPos}");
    }
    
    void OnDrawGizmosSelected()
    {
        if (!showGizmo) return;
        
        Gizmos.color = gizmoColor;
        Gizmos.DrawWireCube(transform.position, spawnArea * 2);
    }
}