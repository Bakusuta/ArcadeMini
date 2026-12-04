using UnityEngine;
using UnityEngine.InputSystem;

public class ferriController : MonoBehaviour
{
    [Header("Recorrido")]
    [SerializeField] private cablePath path;

    [Header("Física")]
    [SerializeField] private float gravity = 9.81f;
    [SerializeField] private float startingSpeed = 3f;
    [SerializeField] private float maxSpeed = 14f;
    [SerializeField] private float friction = 0.15f;
    [SerializeField] private float motorAcceleration = 5f;

    [Header("Arcade")]
    [SerializeField] private ArcadeVictory victory;

    [Header("Input Action")]
    [SerializeField] private InputAction movimiento;

    private float distance;
    private float speed;
    private bool finished;

    private void OnEnable()
    {
        movimiento.Enable();
    }

    private void OnDisable()
    {
        movimiento.Disable();
    }

    private void Start()
    {
        distance = 0f;
        speed = startingSpeed;
        finished = false;

        transform.position = path.GetPosition(0f);
    }

    private void FixedUpdate()
    {
        if (finished || path == null) return;

        float moveInput = movimiento.ReadValue<float>();

        Vector3 tangent = path.GetTangent(distance);
        float acceleration = -gravity * tangent.y; //esto permite que el carrito descienda dependiendo la pendiente su inclinación

        acceleration += moveInput * motorAcceleration;

        acceleration -= friction * speed;//Le añadimos fricción a la velocidad a la que se mueve
        speed += acceleration * Time.fixedDeltaTime;
        speed = Mathf.Clamp(speed, -maxSpeed, maxSpeed);
        distance += speed * Time.fixedDeltaTime;

        if (distance < 0f)
        {
            distance = 0f;
            speed = 0f;
        }

        if (distance >= path.TotalLength) //Cuando llega ala meta detenemos el ferri y indicamos que gano
        {
            distance = path.TotalLength;
            speed = 0f;
            finished = true;

            transform.position = path.GetPosition(distance);

            if (victory != null)
            {
                victory.Win();
            }

            return;
        }

        transform.position = path.GetPosition(distance);
    }
}
