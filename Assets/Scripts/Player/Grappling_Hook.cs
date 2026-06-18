using UnityEngine;

public class Grappling_Hook : MonoBehaviour
{
    [Header("Grapple Settings")]
    public float grapple_Range = 30f;
    public float grapple_Travel_Speed = 80f;
    public float pull_Force = 25f;
    public LayerMask grapple_Layers = -1;
    public KeyCode grapple_Key = KeyCode.R;
    
    [Header("Audio")]
    public AudioClip shoot_Sound;
    public AudioClip latch_Sound;
    public AudioClip pull_Sound;
    
    [Header("Line Renderer")]
    public LineRenderer line_Renderer;
    public Color line_Color = Color.white;
    public float line_Width = 0.1f;
    
    private Player_Controller player_Controller;
    private CharacterController character_Controller;
    private Transform camera_Transform;
    private Vector3 grapple_Point;
    private bool is_Grappling = false;
    private bool is_Hook_Flying = false;
    private float grapple_Start_Time;
    private Vector3 hook_Direction;
    private AudioSource audio_Source;
    private Vector3 pull_Velocity;
    private bool is_Pulling = false;
    
    void Start()
    {
        player_Controller = GetComponent<Player_Controller>();
        character_Controller = GetComponent<CharacterController>();
        camera_Transform = Camera.main.transform;
        
        audio_Source = GetComponent<AudioSource>();
        if (audio_Source == null)
        {
            audio_Source = gameObject.AddComponent<AudioSource>();
            audio_Source.spatialBlend = 1f;
        }
        
        if (line_Renderer == null)
        {
            GameObject line_Obj = new GameObject("Grapple_Line");
            line_Obj.transform.SetParent(transform);
            line_Renderer = line_Obj.AddComponent<LineRenderer>();
        }
        
        line_Renderer.startWidth = line_Width;
        line_Renderer.endWidth = line_Width;
        line_Renderer.material = new Material(Shader.Find("Sprites/Default"));
        line_Renderer.startColor = line_Color;
        line_Renderer.endColor = line_Color;
        line_Renderer.enabled = false;
    }
    
    void Update()
    {
        // Press R while pulling to cancel current pull and shoot new grapple
        if (Input.GetKeyDown(grapple_Key) && is_Pulling)
        {
            CancelCurrentGrappleAndShoot();
        }
        // Normal shoot (not pulling)
        else if (Input.GetKeyDown(grapple_Key) && !is_Grappling && !is_Hook_Flying && !is_Pulling)
        {
            ShootGrapple();
        }
        
        // Release R to pull (only if hook is flying)
        if (Input.GetKeyUp(grapple_Key) && is_Hook_Flying)
        {
            StartPull();
        }
        
        // Update line renderer
        if (is_Hook_Flying || is_Pulling)
        {
            UpdateLineRenderer();
        }
    }
    
    void CancelCurrentGrappleAndShoot()
    {
        // Save current momentum before canceling
        Vector3 current_Momentum = pull_Velocity;
        
        // Cancel current grapple
        is_Pulling = false;
        is_Grappling = false;
        line_Renderer.enabled = false;
        
        if (player_Controller != null)
        {
            player_Controller.SetGrapplePull(false, Vector3.zero);
            // Apply the saved momentum to preserve speed
            if (current_Momentum.magnitude > 0.1f)
            {
                player_Controller.ApplyGrappleMomentum(current_Momentum);
            }
        }
        
        Debug.Log("Grapple cancelled! Shooting new hook...");
        
        // Shoot new grapple immediately
        ShootGrapple();
    }
    
    void ShootGrapple()
    {
        RaycastHit hit;
        Ray ray = new Ray(camera_Transform.position, camera_Transform.forward);
        
        if (Physics.Raycast(ray, out hit, grapple_Range, grapple_Layers))
        {
            grapple_Point = hit.point;
            hook_Direction = (grapple_Point - transform.position).normalized;
            is_Hook_Flying = true;
            grapple_Start_Time = Time.time;
            
            if (shoot_Sound != null && audio_Source != null)
            {
                audio_Source.PlayOneShot(shoot_Sound);
            }
            
            line_Renderer.enabled = true;
            
            Debug.Log($"Grapple shot! Target: {grapple_Point}");
        }
        else
        {
            Debug.Log("Grapple missed!");
        }
    }
    
    void StartPull()
    {
        is_Hook_Flying = false;
        is_Pulling = true;
        
        Vector3 pull_Direction = (grapple_Point - transform.position).normalized;
        pull_Velocity = pull_Direction * pull_Force;
        
        if (player_Controller != null)
        {
            player_Controller.SetGrapplePull(true, pull_Velocity);
        }
        
        if (latch_Sound != null && audio_Source != null)
        {
            audio_Source.PlayOneShot(latch_Sound);
        }
        
        if (pull_Sound != null && audio_Source != null)
        {
            audio_Source.PlayOneShot(pull_Sound);
        }
        
        Debug.Log($"Grapple latched! Pulling to {grapple_Point}");
    }
    
    void UpdateLineRenderer()
    {
        if (line_Renderer != null)
        {
            line_Renderer.SetPosition(0, transform.position);
            
            if (is_Hook_Flying)
            {
                float t = (Time.time - grapple_Start_Time) * grapple_Travel_Speed;
                float distance = Vector3.Distance(transform.position, grapple_Point);
                float progress = Mathf.Min(1f, t / distance);
                Vector3 hook_Position = Vector3.Lerp(transform.position, grapple_Point, progress);
                line_Renderer.SetPosition(1, hook_Position);
            }
            else if (is_Pulling)
            {
                line_Renderer.SetPosition(1, grapple_Point);
            }
        }
    }
    
    void FixedUpdate()
    {
        if (is_Pulling)
        {
            float distance = Vector3.Distance(transform.position, grapple_Point);
            
            if (distance < 1f)
            {
                StopGrapple();
                return;
            }
            
            character_Controller.Move(pull_Velocity * Time.fixedDeltaTime);
        }
    }
    
    public void StopGrapple()
    {
        is_Pulling = false;
        is_Grappling = false;
        is_Hook_Flying = false;
        line_Renderer.enabled = false;
        
        if (player_Controller != null)
        {
            player_Controller.SetGrapplePull(false, Vector3.zero);
        }
        
        Debug.Log("Grapple released!");
    }
    
    public bool IsGrappling()
    {
        return is_Pulling;
    }
    
    public Vector3 GetGrapplePoint()
    {
        return grapple_Point;
    }
    
    public Vector3 GetPullVelocity()
    {
        return pull_Velocity;
    }
}