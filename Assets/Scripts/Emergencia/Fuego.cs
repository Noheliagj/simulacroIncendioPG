using UnityEngine;
 
// Un foco de fuego. Está apagado hasta que empieza la emergencia.
// Encendido, quema al jugador que entra en su zona.
public class Fuego : MonoBehaviour
{
    [Header("Partes del fuego")]
    [SerializeField] ParticleSystem llamas;
    [SerializeField] ParticleSystem humo;
    [SerializeField] Light luz;
    [SerializeField] AudioSource sonido;
 
    [Header("Luz")]
    [SerializeField] float intensidadLuz = 3f;
    [SerializeField] float velocidadParpadeo = 8f;

    [Header("Extinción")]
    [SerializeField] bool esFuegoPequeno = false;
    [SerializeField] float segundosParaApagar = 2f;

    bool encendido;
    float tiempoRestanteApagado;
    float factorIntensidad = 1f;
    Vector3 escalaInicial;
    SaludJugador jugadorDentro;   // el jugador, mientras esté dentro de la zona del fuego

    public bool EsFuegoPequeno => esFuegoPequeno;
    public bool EstaEncendido => encendido;

    void Awake()
    {
        escalaInicial = transform.localScale;
        luz.enabled = false;
        tiempoRestanteApagado = segundosParaApagar;
        ConfigurarParticulas(llamas);
        ConfigurarParticulas(humo);
    }

    void Start()
    {
        if (esFuegoPequeno)
        {
            Encender();
        }
    }

    static void ConfigurarParticulas(ParticleSystem ps)
    {
        if (ps == null)
        {
            return;
        }
        var main = ps.main;
        main.loop = true;
        main.playOnAwake = true;
    }

    // La llama el evento "Al Iniciar Emergencia" del GestorEmergencia.
    public void Encender()
    {
        if (encendido)
        {
            return;
        }
        gameObject.SetActive(true);
        transform.localScale = escalaInicial;
        factorIntensidad = 1f;
        encendido = true;
        tiempoRestanteApagado = segundosParaApagar;
        llamas.Play();
        humo.Play();
        luz.enabled = true;
        sonido.Play();
    }

    // Reduce el fuego progresivamente con el chorro del extintor. Solo apaga focos pequeños.
    public bool IntentarApagar(float potencia = 1f)
    {
        if (!encendido || !esFuegoPequeno)
        {
            return false;
        }

        tiempoRestanteApagado -= potencia * Time.deltaTime;
        float progreso = segundosParaApagar > 0f ? Mathf.Clamp01(tiempoRestanteApagado / segundosParaApagar) : 0f;
        factorIntensidad = progreso;
        transform.localScale = escalaInicial * Mathf.Lerp(0.15f, 1f, progreso);

        if (tiempoRestanteApagado <= 0f)
        {
            Apagar();
        }
        return true;
    }

    public void Apagar()
    {
        encendido = false;
        factorIntensidad = 0f;
        llamas.Stop();
        humo.Stop();
        luz.enabled = false;
        sonido.Stop();
        jugadorDentro = null;
        GestorEvacuacionHUD.Instancia?.MostrarAvisoTemporal("¡Fuego extinguido!", 2.5f);
        gameObject.SetActive(false);
    }
 
    void Update()
    {
        if (!encendido)
        {
            return;
        }
 
        // PerlinNoise da números entre 0 y 1 que cambian suave: la luz titila como una llama.
        float ruido = Mathf.PerlinNoise(Time.time * velocidadParpadeo, 0f);
        luz.intensity = intensidadLuz * factorIntensidad * (0.6f + 0.4f * ruido);
 
        // Mientras el jugador siga dentro, lo mantiene en llamas.
        if (jugadorDentro != null)
        {
            jugadorDentro.Prender();
        }
    }
 
    // Unity llama a estas dos funciones cuando algo entra o sale del Box Collider con Is Trigger.
    void OnTriggerEnter(Collider otro)
    {
        SaludJugador salud = otro.GetComponent<SaludJugador>();
        if (salud != null)
        {
            jugadorDentro = salud;
        }
    }
 
    void OnTriggerExit(Collider otro)
    {
        if (otro.GetComponent<SaludJugador>() != null)
        {
            jugadorDentro = null;
        }
    }
}
