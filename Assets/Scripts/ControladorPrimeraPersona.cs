using UnityEngine;
using UnityEngine.InputSystem;

// Mueve al jugador en primera persona con CharacterController e Input Actions.
[RequireComponent(typeof(CharacterController))]
public class ControladorPrimeraPersona : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] Transform camara;
    [SerializeField] InputActionReference accionMover;
    [SerializeField] InputActionReference accionMirar;
    [SerializeField] InputActionReference accionCorrer;
    [SerializeField] InputActionReference accionAgacharse;

    [Header("Velocidades (m/s)")]
    [SerializeField] float velocidadCaminar = 3.2f;
    [SerializeField] float velocidadCorrer = 5.4f;
    [SerializeField] float velocidadAgachado = 1.8f;
    [SerializeField] float gravedad = -20f;

    [Header("Agacharse")]
    [SerializeField] float velocidadTransicionAgachado = 10f;
    [SerializeField] GameObject indicadorAgachado;

    [Header("Mirada")]
    [SerializeField] float sensibilidad = 0.12f;
    [SerializeField] float limiteVertical = 85f;

    CharacterController controlador;
    float velocidadVertical;
    float giroVertical;
    bool agachado;
    float alturaDePie;
    Vector3 centroDePie;
    Vector3 posicionCamaraDePie;

    public bool EstaAgachado => agachado;

    void Awake()
    {
        controlador = GetComponent<CharacterController>();
        alturaDePie = controlador.height;
        centroDePie = controlador.center;
        if (camara != null)
        {
            posicionCamaraDePie = camara.localPosition;
        }
        if (indicadorAgachado != null)
        {
            indicadorAgachado.SetActive(false);
        }
    }

    void OnEnable()
    {
        accionMover.action.Enable();
        accionMirar.action.Enable();
        accionCorrer.action.Enable();
        if (accionAgacharse != null)
        {
            accionAgacharse.action.Enable();
        }
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        ActualizarAgachado();
        Mirar();
        Mover();
    }

    void ActualizarAgachado()
    {
        bool pulsoAgacharse = false;
        if (accionAgacharse != null && accionAgacharse.action != null)
        {
            pulsoAgacharse = accionAgacharse.action.WasPressedThisFrame();
        }
        else if (Keyboard.current != null)
        {
            pulsoAgacharse = Keyboard.current.cKey.wasPressedThisFrame
                || Keyboard.current.leftCtrlKey.wasPressedThisFrame;
        }

        if (pulsoAgacharse)
        {
            if (!agachado)
            {
                agachado = true;
            }
            else if (!HayObstaculoArriba())
            {
                agachado = false;
            }

            if (indicadorAgachado != null)
            {
                indicadorAgachado.SetActive(agachado);
            }
        }

        float alturaObjetivo = agachado ? alturaDePie * 0.5f : alturaDePie;
        Vector3 centroObjetivo = agachado ? centroDePie * 0.5f : centroDePie;
        float t = Time.deltaTime * velocidadTransicionAgachado;

        controlador.height = Mathf.Lerp(controlador.height, alturaObjetivo, t);
        controlador.center = Vector3.Lerp(controlador.center, centroObjetivo, t);

        if (camara != null)
        {
            Vector3 camObjetivo = agachado
                ? new Vector3(posicionCamaraDePie.x, posicionCamaraDePie.y * 0.5f, posicionCamaraDePie.z)
                : posicionCamaraDePie;
            camara.localPosition = Vector3.Lerp(camara.localPosition, camObjetivo, t);
        }
    }

    bool HayObstaculoArriba()
    {
        float radio = Mathf.Max(0.05f, controlador.radius - 0.05f);
        float distancia = alturaDePie - controlador.height;
        if (distancia <= 0.01f)
        {
            return false;
        }

        Vector3 origen = transform.position + Vector3.up * (controlador.height - radio);
        return Physics.SphereCast(origen, radio, Vector3.up, out _, distancia, ~0, QueryTriggerInteraction.Ignore);
    }

    void Mirar()
    {
        Vector2 raton = accionMirar.action.ReadValue<Vector2>() * sensibilidad;

        // El cuerpo gira a los lados y solo la cámara mira arriba y abajo.
        transform.Rotate(0f, raton.x, 0f);
        giroVertical = Mathf.Clamp(giroVertical - raton.y, -limiteVertical, limiteVertical);
        camara.localRotation = Quaternion.Euler(giroVertical, 0f, 0f);
    }

    void Mover()
    {
        Vector2 entrada = accionMover.action.ReadValue<Vector2>();
        float velocidad = agachado
            ? velocidadAgachado
            : (accionCorrer.action.IsPressed() ? velocidadCorrer : velocidadCaminar);

        // Convierte la tecla pulsada en una dirección según hacia dónde mira el jugador.
        Vector3 direccion = transform.right * entrada.x + transform.forward * entrada.y;
        Vector3 movimiento = direccion * velocidad;

        // La gravedad acumula velocidad hacia abajo mientras el jugador no toca el suelo.
        if (controlador.isGrounded && velocidadVertical < 0f)
        {
            velocidadVertical = -2f;
        }
        velocidadVertical += gravedad * Time.deltaTime;
        movimiento.y = velocidadVertical;

        controlador.Move(movimiento * Time.deltaTime);
    }

    // CharacterController impide mover al jugador directamente: se apaga, se mueve y se enciende.
    public void Teletransportar(Vector3 posicion)
    {
        controlador.enabled = false;
        transform.position = posicion;
        controlador.enabled = true;
        velocidadVertical = 0f;
    }
}