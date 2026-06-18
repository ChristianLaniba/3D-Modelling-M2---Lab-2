using UnityEngine;

public class AmmoSpawner : MonoBehaviour
{
    public GameObject ammoPickupPrefab;
    public float spawnInterval = 10f;
    public Vector3 spawnArea = new Vector3(20f, 5f, 20f);
    
    void Start()
    {
        InvokeRepeating("SpawnAmmo", 2f, spawnInterval);
    }
    
    void SpawnAmmo()
    {
        if (ammoPickupPrefab == null)
        {
            Debug.LogWarning("No ammo pickup prefab assigned to AmmoSpawner!");
            return;
        }
        
        Vector3 randomPos = new Vector3(
            Random.Range(-spawnArea.x, spawnArea.x),
            Random.Range(0, spawnArea.y),
            Random.Range(-spawnArea.z, spawnArea.z)
        );
        
        Instantiate(ammoPickupPrefab, randomPos, Quaternion.identity);
        Debug.Log("Spawned ammo at: " + randomPos);
    }
}