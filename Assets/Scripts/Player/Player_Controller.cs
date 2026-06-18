using UnityEngine;
using System.Collections;

public class Player_Controller : MonoBehaviour
{
    [Header("Movement")]
    public float max_Speed = 10f;
    public float acceleration = 8f;
    public float deceleration = 4f;
    public float opposite_Direction_Penalty = 2f;
    public float air_Control = 2f;
    public float jump_Force = 12f;
    public float gravity = -20f;
    
    [Header("Slide")]
    public KeyCode slide_Key = KeyCode.LeftControl;
    public KeyCode alternate_Slide_Key = KeyCode.C;
    public float slide_Drag = 1.5f;
    public float slide_Height = 0.5f;
    public AudioClip slide_Sound;
    
    [Header("Dash")]
    public float dash_Speed = 25f;
    public float dash_Duration = 0.2f;
    public float dash_Cooldown = 1f;
    public AudioClip dash_Sound;
    
    [Header("Grappling Hook")]
    public Grappling_Hook grappling_Hook;
    public float grapple_Pull_Strength = 25f;
    public float grapple_Speed_Boost = 5f;
    
    [Header("Ground Safety")]
    public float fall_Threshold = -10f;
    public Vector3 respawn_Position = new Vector3(0, 2, -25);
    public LayerMask ground_Layer = -1;
    
    private CharacterController controller;
    private Vector3 velocity;
    private Vector3 move_Direction;
    private float current_Speed;
    private bool is_Grounded;
    private float original_Height;
    private bool is_Sliding = false;
    private bool is_Dashing = false;
    private bool can_Dash = true;
    private float last_Ground_Y = 0f;
    private Vector3 dash_Direction;
    
    // Grapple variables
    private bool is_Grapple_Pulling = false;
    private Vector3 grapple_Pull_Velocity = Vector3.zero;
    private bool has_Applied_Momentum = false;
    private bool is_Just_Cancelled = false;  // NEW: Flag to prevent immediate deceleration
    private float cancel_Timer = 0f;
    
    private AudioSource audioSource;
    
    void Start()
    {
        controller = GetComponent<CharacterController>();
        original_Height = controller.height;
        last_Ground_Y = transform.position.y;
        current_Speed = 0f;
        move_Direction = Vector3.zero;
        
        if (grappling_Hook == null)
        {
            grappling_Hook = GetComponent<Grappling_Hook>();
        }
        
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f;
            audioSource.minDistance = 2f;
            audioSource.maxDistance = 20f;
        }
    }
    
    void Update()
    {
        is_Grounded = controller.isGrounded;
        
        if (is_Grounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        
        if (is_Grounded)
        {
            last_Ground_Y = transform.position.y;
        }
        
        if (transform.position.y < fall_Threshold)
        {
            Debug.Log("Player fell through ground! Respawning...");
            RespawnPlayer();
        }
        
        // Update cancel timer
        if (is_Just_Cancelled)
        {
            cancel_Timer -= Time.deltaTime;
            if (cancel_Timer <= 0f)
            {
                is_Just_Cancelled = false;
            }
        }
        
        // Get input
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        
        Camera cam = Camera.main;
        Vector3 forward = cam.transform.forward;
        Vector3 right = cam.transform.right;
        
        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();
        
        Vector3 input_Direction = (forward * z + right * x).normalized;
        
        // Handle slide
        bool slide_Input = Input.GetKey(slide_Key) || Input.GetKey(alternate_Slide_Key);
        
        if (slide_Input && is_Grounded && !is_Dashing && !is_Grapple_Pulling)
        {
            if (!is_Sliding)
            {
                StartSlide();
            }
        }
        else if (is_Sliding)
        {
            StopSlide();
        }
        
        // Handle dash
        if (Input.GetKeyDown(KeyCode.LeftShift) && can_Dash && !is_Dashing && !is_Sliding && !is_Grapple_Pulling)
        {
            if (input_Direction.magnitude > 0.1f)
            {
                dash_Direction = input_Direction.normalized;
            }
            else
            {
                dash_Direction = transform.forward;
            }
            StartCoroutine(Dash());
        }
        
        // Jump
        if (Input.GetButtonDown("Jump") && is_Grounded && !is_Sliding && !is_Dashing && !is_Grapple_Pulling && !is_Just_Cancelled)
        {
            velocity.y = Mathf.Sqrt(jump_Force * -2f * gravity);
            current_Speed *= 0.9f;
        }
        
        // Cancel grapple with Space - PRESERVE MOMENTUM
        if (Input.GetKeyDown(KeyCode.Space) && is_Grapple_Pulling && !has_Applied_Momentum)
        {
            Vector3 saved_Momentum = grapple_Pull_Velocity;
            
            has_Applied_Momentum = true;
            is_Grapple_Pulling = false;
            grapple_Pull_Velocity = Vector3.zero;
            
            if (grappling_Hook != null)
            {
                grappling_Hook.StopGrapple();
            }
            
            if (saved_Momentum.magnitude > 0.1f)
            {
                move_Direction = saved_Momentum.normalized;
                current_Speed = saved_Momentum.magnitude;
                is_Just_Cancelled = true;
                cancel_Timer = 0.5f; // Prevent deceleration for 0.5 seconds
                Debug.Log($"Grapple cancelled! Momentum preserved: {current_Speed}");
            }
        }
        
        if (!is_Grapple_Pulling && has_Applied_Momentum)
        {
            has_Applied_Momentum = false;
        }
        
        // Update movement based on state
        if (is_Dashing)
        {
            // Dash movement handled in coroutine
        }
        else if (is_Grapple_Pulling)
        {
            controller.Move(grapple_Pull_Velocity * Time.deltaTime);
            velocity.y = 0;
        }
        else if (is_Sliding)
        {
            current_Speed = Mathf.Lerp(current_Speed, 0, slide_Drag * Time.deltaTime);
            
            if (input_Direction.magnitude > 0.1f)
            {
                move_Direction = Vector3.Lerp(move_Direction, input_Direction, 1.5f * Time.deltaTime);
                move_Direction.Normalize();
            }
        }
        else if (is_Grounded)
        {
            // If just cancelled, ignore input and preserve momentum
            if (is_Just_Cancelled)
            {
                // No acceleration or deceleration - just keep current speed
                // (current_Speed and move_Direction unchanged)
            }
            else if (input_Direction.magnitude > 0.1f)
            {
                float direction_Dot = Vector3.Dot(move_Direction.normalized, input_Direction.normalized);
                
                if (direction_Dot < -0.3f && current_Speed > 0.5f)
                {
                    float reverse_Decel = deceleration * opposite_Direction_Penalty;
                    current_Speed = Mathf.Max(0, current_Speed - reverse_Decel * Time.deltaTime);
                    
                    if (current_Speed < 0.5f)
                    {
                        move_Direction = input_Direction;
                        current_Speed = Mathf.Min(max_Speed, current_Speed + acceleration * Time.deltaTime);
                    }
                }
                else
                {
                    move_Direction = Vector3.Lerp(move_Direction, input_Direction, 5f * Time.deltaTime);
                    move_Direction.Normalize();
                    current_Speed = Mathf.Min(max_Speed, current_Speed + acceleration * Time.deltaTime);
                }
            }
            else
            {
                current_Speed = Mathf.Max(0, current_Speed - deceleration * Time.deltaTime);
                
                if (current_Speed < 0.1f)
                {
                    move_Direction = Vector3.zero;
                    current_Speed = 0f;
                }
            }
        }
        else if (!is_Grounded)
        {
            // If just cancelled, ignore air control
            if (!is_Just_Cancelled && input_Direction.magnitude > 0.1f)
            {
                move_Direction = Vector3.Lerp(move_Direction, input_Direction, air_Control * Time.deltaTime);
                move_Direction.Normalize();
                current_Speed = Mathf.Min(max_Speed * 0.7f, current_Speed + air_Control * Time.deltaTime);
            }
        }
        
        // Apply movement
        if (!is_Dashing && !is_Grapple_Pulling)
        {
            Vector3 move = move_Direction * current_Speed;
            controller.Move(move * Time.deltaTime);
        }
        
        // Apply gravity
        if (!is_Grapple_Pulling && !is_Just_Cancelled)
        {
            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);
        }
        else if (!is_Grapple_Pulling)
        {
            // Still apply gravity but less during the cancel grace period
            velocity.y += gravity * 0.5f * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);
        }
    }
    
    void StartSlide()
    {
        is_Sliding = true;
        controller.height = slide_Height;
        
        if (slide_Sound != null && audioSource != null)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(slide_Sound);
            audioSource.pitch = 1f;
        }
        
        Debug.Log("SLIDE!");
    }
    
    void StopSlide()
    {
        is_Sliding = false;
        controller.height = original_Height;
        current_Speed = Mathf.Max(current_Speed, 3f);
    }
    
    IEnumerator Dash()
    {
        is_Dashing = true;
        can_Dash = false;
        
        current_Speed = dash_Speed;
        move_Direction = dash_Direction;
        
        Debug.Log($"DASH! Direction: {dash_Direction}");
        
        if (dash_Sound != null && audioSource != null)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(dash_Sound);
            audioSource.pitch = 1f;
        }
        
        float dash_Time = 0f;
        while (dash_Time < dash_Duration)
        {
            controller.Move(dash_Direction * dash_Speed * Time.deltaTime);
            dash_Time += Time.deltaTime;
            yield return null;
        }
        
        current_Speed = max_Speed * 0.6f;
        is_Dashing = false;
        
        yield return new WaitForSeconds(dash_Cooldown);
        can_Dash = true;
    }
    
    public void SetGrapplePull(bool isPulling, Vector3 pullVelocity)
    {
        is_Grapple_Pulling = isPulling;
        grapple_Pull_Velocity = pullVelocity;
        
        if (isPulling)
        {
            velocity.y = 0;
            current_Speed = 0;
            move_Direction = Vector3.zero;
            has_Applied_Momentum = false;
        }
    }
    
    public bool IsGrapplePulling()
    {
        return is_Grapple_Pulling;
    }

    public void ApplyGrappleMomentum(Vector3 momentum)
{
    if (momentum.magnitude > 0.1f)
    {
        move_Direction = momentum.normalized;
        current_Speed = momentum.magnitude;
        is_Just_Cancelled = true;
        cancel_Timer = 0.5f;
        Debug.Log($"Applied grapple momentum: {current_Speed}");
    }
}
    
    void RespawnPlayer()
    {
        controller.enabled = false;
        transform.position = respawn_Position;
        controller.enabled = true;
        
        velocity = Vector3.zero;
        current_Speed = 0f;
        move_Direction = Vector3.zero;
        is_Sliding = false;
        is_Dashing = false;
        is_Grapple_Pulling = false;
        grapple_Pull_Velocity = Vector3.zero;
        has_Applied_Momentum = false;
        is_Just_Cancelled = false;
        controller.height = original_Height;
        
        if (grappling_Hook != null)
        {
            grappling_Hook.StopGrapple();
        }
        
        Player_Health playerHealth = GetComponent<Player_Health>();
        if (playerHealth != null && playerHealth.current_Health <= 0)
        {
            playerHealth.current_Health = playerHealth.max_Health;
        }
        
        Debug.Log($"Player respawned at {respawn_Position}");
    }
}