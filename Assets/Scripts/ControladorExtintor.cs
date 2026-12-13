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
    [SerializeField] float alcanceChorro = 5.5f;
    [SerializeField] float radioChorro = 0.6f;
    [SerializeField] float potenciaExtintor = 1f;

    readonly RaycastHit[] impactos = new RaycastHit[16];
    readonly Collider[] cercanos = new Collider[16];
    bool tieneExtintor;
    bool estabaDisparando;
    bool apuntandoAFuego;
    float cargaActual;

    public bool TieneExtintor => tieneExtintor;
    public bool ApuntandoAFuego => apuntandoAFuego;

    void Awake()
    {
        if (modeloExtintorMano != null)
        {
            modeloExtintorMano.SetActive(false);
        }
        if (particulasEspuma != null)
        {
            ConfigurarParticulasEspuma();
            particulasEspuma.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
        if (panelExtintor != null)
        {
            panelExtintor.SetActive(false);
        }
    }

    void ConfigurarParticulasEspuma()
    {
        var main = particulasEspuma.main;
        main.loop = true;
        main.startColor = Color.white;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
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
            ConfigurarParticulasEspuma();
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
            apuntandoAFuego = false;
            if (estabaDisparando)
            {
                DetenerEspuma();
                estabaDisparando = false;
            }
            return;
        }

        apuntandoAFuego = DetectarFuegoEnMira();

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
            ConfigurarParticulasEspuma();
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

    bool DetectarFuegoEnMira()
    {
        if (camara == null || cargaActual <= 0f)
        {
            return false;
        }

        int cantidadCercanos = Physics.OverlapSphereNonAlloc(
            camara.position + camara.forward * 1.1f,
            radioChorro * 1.5f,
            cercanos,
            ~0,
            QueryTriggerInteraction.Collide);

        for (int i = 0; i < cantidadCercanos; i++)
        {
            Collider col = cercanos[i];
            if (col == null || col.transform.IsChildOf(transform)) continue;
            Fuego fuego = col.GetComponentInParent<Fuego>();
            if (fuego != null && fuego.EstaEncendido && fuego.EsFuegoPequeno)
            {
                return true;
            }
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
            if (hit.collider == null || hit.collider.transform.IsChildOf(transform)) continue;
            Fuego fuego = hit.collider.GetComponentInParent<Fuego>();
            if (fuego != null && fuego.EstaEncendido && fuego.EsFuegoPequeno)
            {
                return true;
            }
        }

        return false;
    }

    void AplicarChorroAlFuego()
    {
        if (camara == null)
        {
            return;
        }

        int cantidadCercanos = Physics.OverlapSphereNonAlloc(
            camara.position + camara.forward * 1.1f,
            radioChorro * 1.5f,
            cercanos,
            ~0,
            QueryTriggerInteraction.Collide);

        for (int i = 0; i < cantidadCercanos; i++)
        {
            Collider col = cercanos[i];
            if (col == null || col.transform.IsChildOf(transform))
            {
                continue;
            }

            Fuego fuego = col.GetComponentInParent<Fuego>();
            if (fuego != null)
            {
                fuego.IntentarApagar(potenciaExtintor);
            }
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
