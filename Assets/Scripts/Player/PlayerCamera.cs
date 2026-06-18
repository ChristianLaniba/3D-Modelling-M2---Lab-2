using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [Header("Camera Settings")]
    public Transform playerBody;
    public float mouseSensitivity = 3f;
    public float cameraDistance = 4f;
    public float cameraHeight = 1.6f;
    
    [Header("Camera Transition")]
    public float transitionSpeed = 5f;
    public AnimationCurve transitionCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    
    [Header("Aiming Limits")]
    public float minVerticalAngle = -40f;
    public float maxVerticalAngle = 70f;
    
    [Header("Camera Collision")]
    public float collisionRadius = 0.3f;
    public LayerMask collisionMask = -1;
    
    [Header("Menu Control")]
    public bool lockCameraRotation = false;  // When true, camera won't rotate with mouse
    
    private float currentX = 0f;
    private float currentY = 0f;
    private float targetX = 0f;
    private float targetY = 0f;
    private bool isFirstPerson = false;
    private bool isTransitioning = false;
    private float transitionProgress = 1f;
    private float currentCameraDistance;
    private Vector3 targetPosition;
    private Quaternion targetRotation;
    
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        currentCameraDistance = cameraDistance;
        
        targetX = playerBody.eulerAngles.y;
        targetY = 20f;
        currentX = targetX;
        currentY = targetY;
        
        transform.position = GetThirdPersonPosition();
        transform.LookAt(playerBody.position + Vector3.up * cameraHeight);
        
        targetPosition = transform.position;
        targetRotation = transform.rotation;
    }
    
    void Update()
    {
        if (playerBody == null) return;
        
        // Tab to toggle camera mode with transition
        if (Input.GetKeyDown(KeyCode.Tab) && !isTransitioning)
        {
            isFirstPerson = !isFirstPerson;
            isTransitioning = true;
            transitionProgress = 0f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        
        // ONLY process mouse input if rotation is NOT locked (menu is not open)
        if (!lockCameraRotation)
        {
            // Get mouse input
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
            
            targetX += mouseX;
            targetY -= mouseY;
            
            // Clamp vertical aiming
            targetY = Mathf.Clamp(targetY, minVerticalAngle, maxVerticalAngle);
        }
        
        // Apply rotation to player body (horizontal only)
        playerBody.rotation = Quaternion.Euler(0, targetX, 0);
        
        // Update current angles for camera
        currentX = targetX;
        currentY = targetY;
    }
    
    void LateUpdate()
    {
        if (playerBody == null) return;
        
        if (isTransitioning)
        {
            transitionProgress += Time.deltaTime * transitionSpeed;
            
            if (transitionProgress >= 1f)
            {
                transitionProgress = 1f;
                isTransitioning = false;
            }
            
            float t = transitionCurve.Evaluate(transitionProgress);
            
            Vector3 startPosition;
            Quaternion startRotation;
            Vector3 endPosition;
            Quaternion endRotation;
            
            if (isFirstPerson)
            {
                startPosition = GetThirdPersonPosition();
                startRotation = Quaternion.LookRotation(playerBody.position + Vector3.up * cameraHeight - startPosition);
                endPosition = playerBody.position + Vector3.up * cameraHeight;
                endRotation = Quaternion.Euler(currentY, currentX, 0);
            }
            else
            {
                startPosition = playerBody.position + Vector3.up * cameraHeight;
                startRotation = Quaternion.Euler(currentY, currentX, 0);
                endPosition = GetThirdPersonPosition();
                endRotation = Quaternion.LookRotation(playerBody.position + Vector3.up * cameraHeight - endPosition);
            }
            
            transform.position = Vector3.Lerp(startPosition, endPosition, t);
            transform.rotation = Quaternion.Slerp(startRotation, endRotation, t);
        }
        else
        {
            if (isFirstPerson)
            {
                // First person mode - camera at eye level
                Vector3 eyePosition = playerBody.position + Vector3.up * cameraHeight;
                transform.position = eyePosition;
                transform.rotation = Quaternion.Euler(currentY, currentX, 0);
            }
            else
            {
                // Third person mode - camera follows player but doesn't rotate when locked
                transform.position = GetThirdPersonPosition();
                transform.LookAt(playerBody.position + Vector3.up * cameraHeight);
            }
        }
    }
    
    Vector3 GetThirdPersonPosition()
    {
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
        Vector3 offset = rotation * new Vector3(0, 0, -currentCameraDistance);
        
        Vector3 desiredPosition = playerBody.position + Vector3.up * cameraHeight + offset;
        
        Vector3 playerHead = playerBody.position + Vector3.up * cameraHeight;
        RaycastHit hit;
        
        if (Physics.SphereCast(playerHead, collisionRadius, offset.normalized, out hit, cameraDistance, collisionMask))
        {
            float distance = Mathf.Clamp(hit.distance - collisionRadius, 0.5f, cameraDistance);
            Vector3 newOffset = offset.normalized * distance;
            return playerHead + newOffset;
        }
        
        return desiredPosition;
    }
    
    // Public method to lock/unlock camera rotation (called by Game_Menu_UI)
    public void SetCameraRotationLock(bool locked)
    {
        lockCameraRotation = locked;
        Debug.Log($"Camera rotation lock set to: {locked}");
    }
}