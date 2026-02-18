using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private CharacterStats stats;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    [Header("Platformer Physics")]
    public float jumpForce = 10f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    private bool isGrounded;

    // Movement smoothing
    private float horizontalVelocity;
    [Range(0, .3f)] public float movementSmoothing = .05f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        stats = GetComponent<CharacterStats>();
        
        // Ensure gravity is on for side-view
        rb.gravityScale = 2f; 
        rb.freezeRotation = true;
    }

    void Update()
    {
        // State check
        if (GameManager.Instance.CurrentState != GameState.Playing)
        {
            moveInput = Vector2.zero;
            return;
        }

        float moveX = 0;
        if (Keyboard.current.aKey.isPressed) moveX = -1;
        if (Keyboard.current.dKey.isPressed) moveX = 1;

        moveInput = new Vector2(moveX, 0);

        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            Jump();
        }
    }

    void FixedUpdate()
    {
        if (GameManager.Instance.CurrentState != GameState.Playing) return;

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        Move(moveInput.x);
    }

    void Move(float move)
    {
        float speed = (stats != null) ? stats.MoveSpeed.Value : 5f;
        float targetVelocityX = move * speed;
        
        Vector2 targetVelocity = new Vector2(targetVelocityX, rb.linearVelocity.y);
        Vector3 velocity = Vector3.zero; // Ref for SmoothDamp

        // Manual smoothing for tighter feel
        rb.linearVelocity = new Vector2(Mathf.SmoothDamp(rb.linearVelocity.x, targetVelocityX, ref horizontalVelocity, movementSmoothing), rb.linearVelocity.y);

        // Flip character
        if (move > 0 && transform.localScale.x < 0) Flip();
        else if (move < 0 && transform.localScale.x > 0) Flip();
    }

    void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        isGrounded = false;
    }

    void Flip()
    {
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }
}