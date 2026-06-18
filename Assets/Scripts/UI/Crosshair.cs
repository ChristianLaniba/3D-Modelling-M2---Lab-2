using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Crosshair : MonoBehaviour
{
    [Header("Settings")]
    public Color normalColor = Color.white;
    public Color hitColor = Color.red;
    public float hitFlashDuration = 0.1f;
    public float crosshairSize = 20f;
    public float crosshairThickness = 2f;
    
    private Image top, bottom, left, right;
    private Canvas canvas;
    
    void Start()
    {
        // Create a dedicated canvas for crosshair that is completely independent
        GameObject canvasObj = new GameObject("CrosshairCanvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999; // Render on top of everything
        
        // Add required components
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();
        
        // Make sure this canvas persists
        DontDestroyOnLoad(canvasObj);
        
        // Create crosshair container
        GameObject container = new GameObject("CrosshairContainer");
        container.transform.SetParent(canvas.transform, false);
        RectTransform containerRect = container.AddComponent<RectTransform>();
        containerRect.anchorMin = new Vector2(0.5f, 0.5f);
        containerRect.anchorMax = new Vector2(0.5f, 0.5f);
        containerRect.pivot = new Vector2(0.5f, 0.5f);
        containerRect.anchoredPosition = Vector2.zero;
        containerRect.sizeDelta = new Vector2(crosshairSize * 2, crosshairSize * 2);
        
        // Create crosshair parts (just a + sign)
        float halfSize = crosshairSize / 2f;
        float halfThick = crosshairThickness / 2f;
        
        // Top part (goes up from center)
        top = CreatePart("Top", container.transform, new Vector2(0.5f, 1f), new Vector2(crosshairThickness, halfSize));
        // Bottom part (goes down from center)
        bottom = CreatePart("Bottom", container.transform, new Vector2(0.5f, 0f), new Vector2(crosshairThickness, halfSize));
        // Left part (goes left from center)
        left = CreatePart("Left", container.transform, new Vector2(0f, 0.5f), new Vector2(halfSize, crosshairThickness));
        // Right part (goes right from center)
        right = CreatePart("Right", container.transform, new Vector2(1f, 0.5f), new Vector2(halfSize, crosshairThickness));
        
        SetCrosshairColor(normalColor);
        
        // Hide cursor
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        
        Debug.Log($"Simple crosshair created! Size: {crosshairSize}, Thickness: {crosshairThickness}");
    }
    
    Image CreatePart(string name, Transform parent, Vector2 anchor, Vector2 size)
    {
        GameObject part = new GameObject(name);
        part.transform.SetParent(parent, false);
        RectTransform rect = part.AddComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;
        
        Image image = part.AddComponent<Image>();
        image.color = normalColor;
        return image;
    }
    
    void SetCrosshairColor(Color color)
    {
        if (top != null) top.color = color;
        if (bottom != null) bottom.color = color;
        if (left != null) left.color = color;
        if (right != null) right.color = color;
    }
    
    void Update()
    {
        // Keep cursor hidden
        if (Cursor.visible)
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }
    
    public void ShowHitMarker()
    {
        StopAllCoroutines();
        StartCoroutine(HitMarkerFlash());
    }
    
    public void OnShoot()
    {
        // Simple crosshair doesn't need to do anything on shoot
    }
    
    IEnumerator HitMarkerFlash()
    {
        SetCrosshairColor(hitColor);
        yield return new WaitForSeconds(hitFlashDuration);
        SetCrosshairColor(normalColor);
    }

    void OnEnable()
    {
    Cursor.visible = false;
    Cursor.lockState = CursorLockMode.Locked;
    }

    void OnDisable()
    {
        // When crosshair is disabled, don't do anything
    }
}