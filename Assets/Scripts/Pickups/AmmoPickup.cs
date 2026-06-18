using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    public int ammoAmount = 3; // Picking up gives 3 enhanced shots
    public float rotationSpeed = 90f;
    public float bobSpeed = 2f;
    public float bobHeight = 0.5f;
    
    private Vector3 startPosition;
    private float bobOffset;
    
    void Start()
    {
        startPosition = transform.position;
        bobOffset = Random.Range(0f, Mathf.PI * 2f);
    }
    
    void Update()
    {
        // Rotate
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        
        // Bob up and down
        float newY = startPosition.y + Mathf.Sin((Time.time + bobOffset) * bobSpeed) * bobHeight;
        transform.position = new Vector3(startPosition.x, newY, startPosition.z);
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Slingshot weapon = other.GetComponentInChildren<Slingshot>();
            if (weapon != null)
            {
                weapon.AddEnhancedAmmo(ammoAmount);
                Destroy(gameObject);
            }
        }
    }
}