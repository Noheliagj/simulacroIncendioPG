using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Lanza un Raycast frontal desde la cámara para detectar IInteractable y mostrar el aviso en el HUD.
public class InteractorJugador : MonoBehaviour
{
    [Header("Detección")]
    [SerializeField] Transform camara;
    [SerializeField] float distanciaInteraccion = 3.5f;
    [SerializeField] float radioDeteccion = 0.25f;
    [SerializeField] LayerMask capasInteractuables = ~0;
    [SerializeField] InputActionReference accionInteractuar;

    [Header("HUD")]
    [SerializeField] GameObject contenedorMensaje;
    [SerializeField] TMP_Text textoMensaje;

    readonly RaycastHit[] impactos = new RaycastHit[8];
    IInteractable interactuableActual;

    public bool TieneInteractuable => interactuableActual != null;

    void Awake()
    {
        OcultarMensaje();
    }

    void OnEnable()
    {
        if (accionInteractuar != null && accionInteractuar.action != null)
        {
            accionInteractuar.action.Enable();
        }
    }

    void Update()
    {
        DetectarInteractuable();

        if (interactuableActual != null && PulsoInteractuar())
        {
            interactuableActual.Interactuar(gameObject);
        }
    }

    void DetectarInteractuable()
    {
        if (camara == null)
        {
            OcultarMensaje();
            return;
        }

        int cantidad = Physics.SphereCastNonAlloc(
            camara.position,
            radioDeteccion,
            camara.forward,
            impactos,
            distanciaInteraccion,
            capasInteractuables,
            QueryTriggerInteraction.Collide);

        float menorDistancia = float.MaxValue;
        IInteractable masCercano = null;

        for (int i = 0; i < cantidad; i++)
        {
            RaycastHit hit = impactos[i];
            if (hit.collider == null || hit.collider.transform.IsChildOf(transform))
            {
                continue;
            }

            if (hit.distance < menorDistancia)
            {
                IInteractable candidato = hit.collider.GetComponentInParent<IInteractable>();
                menorDistancia = hit.distance;
                masCercano = (candidato != null && !string.IsNullOrEmpty(candidato.MensajeInteraccion))
                    ? candidato
                    : null;
            }
        }

        interactuableActual = masCercano;

        if (interactuableActual != null)
        {
            MostrarMensaje(interactuableActual.MensajeInteraccion);
        }
        else
        {
            OcultarMensaje();
        }
    }

    bool PulsoInteractuar()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            return true;
        }

        return accionInteractuar != null
            && accionInteractuar.action != null
            && accionInteractuar.action.WasPressedThisFrame();
    }

    void MostrarMensaje(string mensaje)
    {
        if (contenedorMensaje != null && !contenedorMensaje.activeSelf)
        {
            contenedorMensaje.SetActive(true);
        }
        if (textoMensaje != null)
        {
            textoMensaje.text = mensaje;
        }
    }

    void OcultarMensaje()
    {
        interactuableActual = null;
        if (contenedorMensaje != null && contenedorMensaje.activeSelf)
        {
            contenedorMensaje.SetActive(false);
        }
    }
}
