using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GolfBallController : MonoBehaviour
{
    private enum ShotState
    {
        Aiming,
        Charging,
        Moving,
        Victory
    }

    [Header("Disparo")]
    [SerializeField] private float minPower = 2f;
    [SerializeField] private float maxPower = 14f;
    [SerializeField] private float chargeSpeed = 0.7f;

    [Header("Direccion")]
    [SerializeField] private float currentAngle = 45f;
    [SerializeField] private float angleSpeed = 90f;
    [SerializeField] private float minAngle = -15f;
    [SerializeField] private float maxAngle = 85f;

    [Header("Deteccion de reposo")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float stopSpeed = 0.15f;
    [SerializeField] private float stopDelay = 0.6f;

    [Header("Visuales")]
    [SerializeField] private LineRenderer aimLine;
    [SerializeField] private Image powerFill;
    [SerializeField] private float aimLineLength = 1.5f;

    [Header("Victoria")]
    [SerializeField] private ArcadeVictory arcadeVictory;

    [Header("Input Action")]
    [SerializeField] private InputAction moverDireccion;
    [SerializeField] private InputAction disparar;
    [SerializeField] private InputAction cambiarDireccion;
    [SerializeField] private InputAction reiniciar;

    private Rigidbody2D rb;
    private CircleCollider2D ballCollider;
    private ShotState state = ShotState.Aiming;
    private Vector2 startingPosition;
    private float currentPower;
    private float stopTimer;
    private float flightTimer;
    private int facingDirection = 1;

    private void OnEnable()
    {
        moverDireccion.Enable();
        disparar.Enable();
        cambiarDireccion.Enable();
        reiniciar.Enable();
    }

    private void OnDisable()
    {
        moverDireccion.Disable();
        disparar.Disable();
        cambiarDireccion.Disable() ;
        reiniciar.Disable();
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ballCollider = GetComponent<CircleCollider2D>();

        startingPosition = rb.position;
    }

    private void Update()
    {
        if (reiniciar.WasPressedThisFrame())
        {
            ResetBall();
            return;
        }

        if (state == ShotState.Victory)
        {
            return;
        }

        switch (state)
        {
            case ShotState.Aiming:
                HandleAiming();
                break;

            case ShotState.Charging:
                HandleCharging();
                break;
        }

        UpdateVisuals();
    }

    private void FixedUpdate()
    {
        if (state != ShotState.Moving)
        {
            return;
        }

        flightTimer += Time.fixedDeltaTime;

        if (flightTimer < 0.2f)
        {
            return;
        }

        bool slowEnough = rb.linearVelocity.sqrMagnitude <= stopSpeed * stopSpeed;
        Bounds bounds = ballCollider.bounds;
        Vector2 checkPosition = new Vector2(bounds.center.x, bounds.min.y - 0.035f);
        bool touchingGround = Physics2D.OverlapCircle(checkPosition, 0.07f, groundLayer) != null;

        if (slowEnough && touchingGround)
        {
            stopTimer += Time.fixedDeltaTime;

            if (stopTimer >= stopDelay)
            {
                FinishTurn();
            }
        }
        else
        {
            stopTimer = 0f;
        }
    }

    private void HandleAiming()
    {

        float input = moverDireccion.ReadValue<float>();

        currentAngle += input * angleSpeed * Time.deltaTime;

        currentAngle = Mathf.Clamp(currentAngle,minAngle, maxAngle);

        if (cambiarDireccion.WasPressedThisFrame())
        {
            facingDirection *= -1;
        }

        if (disparar.WasPressedThisFrame())
        {
            currentPower = 0f;
            state = ShotState.Charging;
        }
    }

    private void HandleCharging()
    {
        currentPower += chargeSpeed * Time.deltaTime;
        currentPower = Mathf.Clamp01(currentPower);

        if (disparar.WasReleasedThisFrame() || currentPower >= 1f)
        {
            Shoot();
        }
    }

    private Vector2 GetShotDirection()
    {
        float radians = currentAngle * Mathf.Deg2Rad;

        return new Vector2(Mathf.Cos(radians) * facingDirection, Mathf.Sin(radians));
    }

    private void Shoot()
    {
        Vector2 direction = GetShotDirection();

        float force = Mathf.Lerp(minPower, maxPower, currentPower); //interpolamos la cantidad de fuerza limitando minimo y maximo

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        rb.AddForce(direction * force, ForceMode2D.Impulse);

        state = ShotState.Moving;
        stopTimer = 0f;
        flightTimer = 0f;
    }

    private void FinishTurn()
    {
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        currentPower = 0f;
        stopTimer = 0f;

        state = ShotState.Aiming;
    }

    private void UpdateVisuals()
    {
        if (aimLine != null)
        {
            bool aiming = false;
            if (state == ShotState.Aiming || state == ShotState.Charging)
            {
                aiming = true;
            }
            aimLine.enabled = aiming;

            if (aiming)
            {
                Vector3 start = transform.position;
                Vector2 direction = GetShotDirection();

                aimLine.positionCount = 2;
                aimLine.useWorldSpace = true;
                aimLine.SetPosition(0, start);
                aimLine.SetPosition(1, start + (Vector3)direction * aimLineLength);
            }
        }

        if (powerFill != null)
        {
            powerFill.fillAmount = currentPower;
        }
    }

    public void Win()
    {
        if (state == ShotState.Victory)
        {
            return;
        }

        state = ShotState.Victory;
        arcadeVictory.Win();

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.simulated = false;

        currentPower = 0f;
        UpdateVisuals();
    }

    private void ResetBall()
    {
        rb.simulated = true;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.position = startingPosition;
        rb.rotation = 0f;

        currentAngle = 45f;
        facingDirection = 1;
        currentPower = 0f;
        stopTimer = 0f;
        flightTimer = 0f;

        state = ShotState.Aiming;

        UpdateVisuals();
    }
}
