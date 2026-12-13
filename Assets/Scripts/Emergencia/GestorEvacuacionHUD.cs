using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Gestiona y muestra en el HUD los contadores en tiempo real y la Pantalla Final de Resultados.
public class GestorEvacuacionHUD : MonoBehaviour
{
    public static GestorEvacuacionHUD Instancia { get; private set; }

    [Header("HUD en Tiempo Real")]
    [SerializeField] TMP_Text textoTiempo;
    [SerializeField] TMP_Text textoEvacuados;
    [SerializeField] TMP_Text textoRescatados;
    [SerializeField] TMP_Text textoPuntaje;
    [SerializeField] TMP_Text textoConfirmacionRescate;

    [Header("Pantalla Final de Resultados")]
    [SerializeField] GameObject panelResultados;
    [SerializeField] TMP_Text textoEstadoFinal;
    [SerializeField] TMP_Text textoResultadoTiempo;
    [SerializeField] TMP_Text textoResultadoEvacuados;
    [SerializeField] TMP_Text textoResultadoRescatados;
    [SerializeField] TMP_Text textoResultadoPuntaje;
    [SerializeField] TMP_Text textoResultadoSalud;

    [Header("Pantalla de Muerte")]
    [SerializeField] GameObject panelMuerte;
    [SerializeField] TMP_Text textoTituloMuerte;
    [SerializeField] TMP_Text textoMotivoMuerte;
    [SerializeField] TMP_Text textoPuntajeMuerte;

    const int PuntajeMaximo = 100;

    int evacuados;
    int totalEvacuables;
    int rescatados;
    int totalRescatables;
    int puntajeTotal;
    float tiempoTranscurrido;
    bool simulacroTerminado;

    void Awake()
    {
        Instancia = this;
        Time.timeScale = 1f;
        if (panelResultados != null)
        {
            panelResultados.SetActive(false);
        }
        if (panelMuerte != null)
        {
            panelMuerte.SetActive(false);
        }
        if (textoConfirmacionRescate != null)
        {
            textoConfirmacionRescate.gameObject.SetActive(false);
        }
        ActualizarUI();
    }

    void Update()
    {
        if (simulacroTerminado)
        {
            return;
        }

        tiempoTranscurrido += Time.deltaTime;
        ActualizarTextoTiempo();
    }

    public void RegistrarEvacuable()
    {
        totalEvacuables++;
        ActualizarUI();
    }

    public void RegistrarRescatable()
    {
        totalRescatables++;
        ActualizarUI();
    }

    public void NotificarEvacuado()
    {
        evacuados++;
        ActualizarUI();
    }

    public void NotificarRescatado(int puntos = 0, string nombreRol = "")
    {
        rescatados++;
        puntajeTotal += puntos;
        ActualizarUI();
        MostrarConfirmacionRescate(puntos, nombreRol);
    }

    void MostrarConfirmacionRescate(int puntos, string nombreRol)
    {
        string detalle = string.IsNullOrEmpty(nombreRol) ? "" : $" ({nombreRol})";
        MostrarAvisoTemporal($"¡Rescate completado!{detalle} +{puntos} pts", 3f);
    }

    public void MostrarAvisoTemporal(string mensaje, float duracion = 2.5f)
    {
        if (textoConfirmacionRescate == null)
        {
            return;
        }
        StopCoroutine(nameof(OcultarConfirmacionCorrutina));
        textoConfirmacionRescate.text = mensaje;
        textoConfirmacionRescate.gameObject.SetActive(true);
        StartCoroutine(OcultarConfirmacionCorrutina(duracion));
    }

    System.Collections.IEnumerator OcultarConfirmacionCorrutina(float duracion)
    {
        yield return new WaitForSeconds(duracion);
        if (textoConfirmacionRescate != null)
        {
            textoConfirmacionRescate.gameObject.SetActive(false);
        }
    }

    public void MostrarPantallaMuerte(string motivo)
    {
        if (simulacroTerminado)
        {
            return;
        }

        if (panelMuerte == null)
        {
            FinalizarSimulacro(false);
            return;
        }

        simulacroTerminado = true;
        Time.timeScale = 0f;

        ControladorPrimeraPersona controlador = FindFirstObjectByType<ControladorPrimeraPersona>();
        if (controlador != null)
        {
            controlador.enabled = false;
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        panelMuerte.SetActive(true);
        if (textoTituloMuerte != null)
        {
            textoTituloMuerte.text = "HAS MUERTO";
        }
        if (textoMotivoMuerte != null)
        {
            textoMotivoMuerte.text = string.IsNullOrEmpty(motivo) ? "Fuiste alcanzado por el fuego o el humo" : motivo;
        }
        if (textoPuntajeMuerte != null)
        {
            textoPuntajeMuerte.text = $"Puntaje alcanzado: {puntajeTotal} / {PuntajeMaximo} pts";
        }
    }

    public void FinalizarSimulacro(bool exito)
    {
        if (simulacroTerminado)
        {
            return;
        }

        simulacroTerminado = true;
        Time.timeScale = 0f;

        ControladorPrimeraPersona controlador = FindFirstObjectByType<ControladorPrimeraPersona>();
        if (controlador != null)
        {
            controlador.enabled = false;
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (panelResultados != null)
        {
            panelResultados.SetActive(true);
        }
        if (textoEstadoFinal != null)
        {
            textoEstadoFinal.text = exito ? "ÉXITO EN LA EVACUACIÓN" : "FALLO EN LA EVACUACIÓN";
            textoEstadoFinal.color = exito ? new Color(0.2f, 0.95f, 0.35f, 1f) : new Color(1f, 0.25f, 0.2f, 1f);
        }

        string tiempoFmt = FormatearTiempo(tiempoTranscurrido);
        if (textoResultadoTiempo != null)
        {
            textoResultadoTiempo.text = $"Tiempo total: {tiempoFmt}";
        }
        if (textoResultadoEvacuados != null)
        {
            textoResultadoEvacuados.text = $"Personas evacuadas: {evacuados} / {totalEvacuables}";
        }
        if (textoResultadoRescatados != null)
        {
            textoResultadoRescatados.text = $"Personas rescatadas: {rescatados} / {totalRescatables}";
        }
        if (textoResultadoPuntaje != null)
        {
            textoResultadoPuntaje.text = $"Puntaje Total: {puntajeTotal} / {PuntajeMaximo} pts";
        }

        SaludJugador salud = FindFirstObjectByType<SaludJugador>();
        float pctSalud = (salud != null && salud.VidaMaxima > 0f)
            ? Mathf.Clamp(salud.VidaActual / salud.VidaMaxima * 100f, 0f, 100f)
            : 0f;
        if (textoResultadoSalud != null)
        {
            textoResultadoSalud.text = $"Salud restante: {Mathf.CeilToInt(pctSalud)}%";
        }
    }

    public void ReiniciarSimulacro()
    {
        Time.timeScale = 1f;
        PersonaEvacuando.ResetearCache();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void ActualizarUI()
    {
        ActualizarTextoTiempo();
        if (textoEvacuados != null)
        {
            textoEvacuados.text = $"Evacuados: {evacuados} / {totalEvacuables}";
        }
        if (textoRescatados != null)
        {
            textoRescatados.text = $"Rescatados: {rescatados} / {totalRescatables}";
        }
        if (textoPuntaje != null)
        {
            textoPuntaje.text = $"Puntaje: {puntajeTotal} / {PuntajeMaximo} pts";
        }
    }

    void ActualizarTextoTiempo()
    {
        if (textoTiempo != null)
        {
            textoTiempo.text = $"Tiempo: {FormatearTiempo(tiempoTranscurrido)}";
        }
    }

    static string FormatearTiempo(float segundos)
    {
        int totalSeg = Mathf.FloorToInt(segundos);
        int min = totalSeg / 60;
        int seg = totalSeg % 60;
        return $"{min:00}:{seg:00}";
    }
}
