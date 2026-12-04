using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class HomeRunManager : MonoBehaviour
{
    [Header("Pelota")]
    [SerializeField] private Rigidbody2D pelota;

    [Header("Configuracion")]
    [SerializeField] private float tiempoMaximo = 5f;
    [SerializeField] private float fuerzaPorClick = 0.5f;
    [SerializeField] private float fuerzaMaxima = 25f;
    [SerializeField] private float anguloLanzamiento = 45f;
    [SerializeField] private HomeRunWinCondition winCondition;

    [Header("Interfaz")]
    [SerializeField] private TMP_Text textoTiempo;
    [SerializeField] private TMP_Text textoFuerza;
    [SerializeField] private TMP_Text textoDistancia;
    [SerializeField] private Slider barraFuerza;

    [Header("Input Actions")]
    [SerializeField] private InputAction cargarFuerza;
    [SerializeField] private InputAction reiniciar;

    private float tiempo;
    private float fuerza;
    private float posicionInicialX;
    private float distanciaMaxima;
    private bool fueLanzado;
    private Vector2 posicionInicial;

    public Vector2 direccion;

    void OnEnable()
    {
        cargarFuerza.Enable();
        reiniciar.Enable();
    }

    void OnDisable()
    {
        cargarFuerza.Disable();
        reiniciar.Disable();
    }

    private void Start()
    {
        posicionInicial = pelota.position;
        ReiniciarJuego();
    }

    private void Update()
    {
        if (reiniciar.WasPressedThisFrame())
        {
            ReiniciarJuego();
        }

        if (!fueLanzado)
        {
            tiempo -= Time.deltaTime;
            if (tiempo > 0 && cargarFuerza.WasPressedThisFrame()) //Si todavia hay tiempo, puedo cargar más fuerza de clic
            {
                fuerza += fuerzaPorClick;
                fuerza = Mathf.Clamp(fuerza, 0, fuerzaMaxima);
            }

            if (tiempo <= 0) //si el tiempo se acaba, inicia el lanzamiento
            {
                tiempo = 0;
                Lanzar();
            }
        }
        else
        {
            float distancia = pelota.position.x - posicionInicial.x;

            distanciaMaxima = Mathf.Max(distanciaMaxima, distancia);
        }
        ActualizarUI();
    }


    void Lanzar()
    {
        fueLanzado = true;
        pelota.simulated = true;
        winCondition.BeginLaunch();

        float distanciaObjetivoMaxima = 100f;
        float porcentaje = fuerza / fuerzaMaxima; //regla de 3
        float distanciaObjetivo = distanciaObjetivoMaxima * Mathf.Pow(porcentaje, 2);
        float radianes = anguloLanzamiento * Mathf.Deg2Rad;
        float gravedad = Mathf.Abs(Physics2D.gravity.y * pelota.gravityScale);
        float velocidad = Mathf.Sqrt(distanciaObjetivo * gravedad / Mathf.Sin(2f * radianes));

        direccion = new Vector2(Mathf.Cos(radianes), Mathf.Sin(radianes));
        pelota.AddForce(direccion * velocidad * pelota.mass, ForceMode2D.Impulse);
    }


    void ReiniciarJuego()
    {
        pelota.simulated = false;
        pelota.linearVelocity = Vector2.zero;
        pelota.angularVelocity = 0f;
        pelota.transform.position = posicionInicial;
        pelota.transform.rotation = Quaternion.identity;
        Physics2D.SyncTransforms();

        tiempo = tiempoMaximo;
        fuerza = 0f;
        distanciaMaxima = 0f;
        fueLanzado = false;

        ActualizarUI();
    }


    void ActualizarUI()
    {
        textoTiempo.text = "Tiempo: " + tiempo.ToString("F1") + " s";
        textoFuerza.text = "Fuerza: " + fuerza.ToString("F1") + " N";
        textoDistancia.text = "Distancia: " + distanciaMaxima.ToString("F1") + " m";
        barraFuerza.value = fuerza / fuerzaMaxima;
    } 
}
