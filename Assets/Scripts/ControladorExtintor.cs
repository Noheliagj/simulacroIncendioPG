using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Controla el extintor equipado en mano: dispara partículas de espuma/polvo,
// consume carga en el HUD y apaga focos de fuego pequeños.
public class ControladorExtintor : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] Transform camara;
    [SerializeField] ControladorPrimeraPersona controladorJugador;
    [SerializeField] GameObject modeloExtintorMano;
    [SerializeField] ParticleSystem particulasEspuma;
    [SerializeField] InputActionReference accionDisparar;

    [Header("HUD")]
    [SerializeField] GameObject panelExtintor;
    [SerializeField] Slider barraCarga;
    [SerializeField] TMP_Text textoPorcentaje;

    [Header("Extinción")]
    [SerializeField] float cargaMaxima = 100f;
    [SerializeField] float consumoPorSegundo = 12f;
    [SerializeField] float alcanceChorro = 4.2f;
    [SerializeField] float radioChorro = 0.6f;
    [SerializeField] float potenciaExtintor = 1f;

    readonly RaycastHit[] impactos = new RaycastHit[16];
    bool tieneExtintor;
    bool estabaDisparando;
    float cargaActual;

    void Awake()
    {
        if (modeloExtintorMano != null)
        {
            modeloExtintorMano.SetActive(false);
        }
        if (particulasEspuma != null)
        {
            var main = particulasEspuma.main;
            main.loop = true;
            particulasEspuma.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
        if (panelExtintor != null)
        {
            panelExtintor.SetActive(false);
        }
    }

    void OnEnable()
    {
        if (accionDisparar != null && accionDisparar.action != null)
        {
            accionDisparar.action.Enable();
        }
    }

    public void Equipar(float carga)
    {
        tieneExtintor = true;
        estabaDisparando = false;
        cargaActual = Mathf.Clamp(carga, 0f, cargaMaxima);

        if (modeloExtintorMano != null)
        {
            modeloExtintorMano.SetActive(true);
        }
        if (particulasEspuma != null)
        {
            var main = particulasEspuma.main;
            main.loop = true;
        }
        if (panelExtintor != null)
        {
            panelExtintor.SetActive(true);
        }

        ActualizarHUD();
    }

    void Update()
    {
        if (!tieneExtintor || (controladorJugador != null && !controladorJugador.enabled))
        {
            if (estabaDisparando)
            {
                DetenerEspuma();
                estabaDisparando = false;
            }
            return;
        }

        bool disparando = ManteniendoDisparo() && cargaActual > 0f;
        if (disparando)
        {
            if (!estabaDisparando)
            {
                IniciarEspuma();
                estabaDisparando = true;
            }
            cargaActual = Mathf.Max(0f, cargaActual - consumoPorSegundo * Time.deltaTime);
            ActualizarHUD();
            AplicarChorroAlFuego();
        }
        else if (estabaDisparando)
        {
            DetenerEspuma();
            estabaDisparando = false;
        }
    }

    bool ManteniendoDisparo()
    {
        if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            return true;
        }

        return accionDisparar != null
            && accionDisparar.action != null
            && accionDisparar.action.IsPressed();
    }

    void IniciarEspuma()
    {
        if (particulasEspuma != null)
        {
            var main = particulasEspuma.main;
            main.loop = true;
            particulasEspuma.Play(true);
        }
    }

    void DetenerEspuma()
    {
        if (particulasEspuma != null)
        {
            particulasEspuma.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    void AplicarChorroAlFuego()
    {
        if (camara == null)
        {
            return;
        }

        int cantidad = Physics.SphereCastNonAlloc(
            camara.position,
            radioChorro,
            camara.forward,
            impactos,
            alcanceChorro,
            ~0,
            QueryTriggerInteraction.Collide);

        for (int i = 0; i < cantidad; i++)
        {
            RaycastHit hit = impactos[i];
            if (hit.collider == null || hit.collider.transform.IsChildOf(transform))
            {
                continue;
            }

            Fuego fuego = hit.collider.GetComponentInParent<Fuego>();
            if (fuego != null)
            {
                fuego.IntentarApagar(potenciaExtintor);
            }
        }
    }

    void ActualizarHUD()
    {
        float porcentaje = cargaMaxima > 0f ? (cargaActual / cargaMaxima) * 100f : 0f;
        if (barraCarga != null)
        {
            barraCarga.maxValue = cargaMaxima;
            barraCarga.value = cargaActual;
        }
        if (textoPorcentaje != null)
        {
            textoPorcentaje.text = $"{Mathf.CeilToInt(porcentaje)}%";
        }
    }
}
