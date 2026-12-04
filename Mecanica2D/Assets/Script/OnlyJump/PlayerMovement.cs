using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private int startDirection = 1;

    [Header("Saltos")]
    [SerializeField] private float jumpForce = 11f;
    [SerializeField] private bool allowDoubleJump = true;
    [SerializeField] private float wallJumpForceX = 7f;
    [SerializeField] private float wallJumpForceY = 11f;
    [SerializeField] private float wallJumpControlTime = 0.2f;

    [Header("Agarre pared")]
    [SerializeField] private float wallSlideSpeed = 1.5f;

    [Header("Detecciones")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform wallCheckLeft;
    [SerializeField] private Transform wallCheckRight;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float checkRadius = 0.12f;

    [Header("Input Action")]
    [SerializeField] private InputAction jumpClic;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private int direction;
    private int wallSide;

    private bool isGrounded;
    private bool isWallSliding;
    private bool canDoubleJump;
    private bool jumpRequested;

    private float wallJumpTimer;

    private void OnEnable()
    {
        jumpClic.Enable();
    }

    private void OnDisable()
    {
        jumpClic.Disable();
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (startDirection >= 0)
        {
            direction = 1;
        }
        else
        {
            direction = -1;
        }
        canDoubleJump = allowDoubleJump;

        UpdateFacing();
    }

    private void Update()
    {

        if (jumpClic.WasPressedThisFrame())
        {
            jumpRequested = true;
        }
    }

    private void FixedUpdate()
    {
        CheckSurfaces();

        if (isGrounded)
        {
            canDoubleJump = allowDoubleJump;
        }

        //mientras dura el impulso del wall jump, no aplicamos el movimiento automatico para que no se atore
        if (wallJumpTimer > 0f)
        {
            wallJumpTimer -= Time.fixedDeltaTime;
        }

        if (jumpRequested)
        {
            PerformJump();
            jumpRequested = false;
        }

        HandleMovement();
        HandleWallSlide();
    }

    private void CheckSurfaces()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer) != null;

        bool leftWall = Physics2D.OverlapCircle(wallCheckLeft.position, checkRadius, groundLayer) != null;

        bool rightWall = Physics2D.OverlapCircle(wallCheckRight.position, checkRadius, groundLayer) != null;

        wallSide = 0;

        if (leftWall && !rightWall)
        {
            wallSide = -1;
        }
        else if (rightWall && !leftWall)
        {
            wallSide = 1;
        }

        // Una pared puede sujetarnos y arrastrarnos un poco para abajo si estamos en el aire
        isWallSliding = !isGrounded && wallSide != 0 && rb.linearVelocity.y <= 0f && wallJumpTimer <= 0f;
    }

    private void HandleMovement()
    {
        if (wallJumpTimer > 0f)
        {
            return;
        }

        if (isGrounded && wallSide == direction)
        {
            direction *= -1;
            UpdateFacing();
        }

        if (isWallSliding)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
    }

    private void HandleWallSlide()
    {
        if (!isWallSliding || wallJumpTimer > 0f)
        {
            return;
        }

        if (rb.linearVelocity.y < -wallSlideSpeed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -wallSlideSpeed);
        }
    }

    private void PerformJump()//sistema dividido en 3 prioridades para evitar errores logicos
    {
        if (isWallSliding) //Prioridad 1: saltar desde la pared
        {
            direction = -wallSide;
            UpdateFacing();

            rb.linearVelocity = new Vector2(direction * wallJumpForceX, wallJumpForceY);

            wallJumpTimer = wallJumpControlTime;
            isWallSliding = false;
            canDoubleJump = allowDoubleJump;
            return;
        }

        if (isGrounded) //Prioridad 2: salto desde el suelo
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            canDoubleJump = allowDoubleJump;
            return;
        }

        if (canDoubleJump) //prioridad 3: segundo salto en el aire
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            canDoubleJump = false;
        }
    }

    private void UpdateFacing()
    {
        spriteRenderer.flipX = direction < 0;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
        }

        Gizmos.color = Color.red;
        if (wallCheckLeft != null)
        {
            Gizmos.DrawWireSphere(wallCheckLeft.position, checkRadius);
        }

        if (wallCheckRight != null)
        {
            Gizmos.DrawWireSphere(wallCheckRight.position, checkRadius);
        }
    }
}
