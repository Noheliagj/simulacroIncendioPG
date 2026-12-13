using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// Controla el comportamiento de cada NPC antes y durante la emergencia:
// - Normal: patrulla su piso antes de la alarma; al sonar, busca la salida más cercana y va a punto_encuentro.
// - Desorientado: tras la alarma se queda confundido hasta que el jugador presiona [E] para guiarlo.
// - Herido: pide ayuda y sigue al jugador al presionar [E] hasta llegar a punto_encuentro.
public class PersonaEvacuando : MonoBehaviour, IInteractable
{
    public enum TipoNPC
    {
        Normal,
        Desorientado,
        Herido
    }

    enum EstadoNPC
    {
        Patrullando,
        Confundido,
        HeridoEsperando,
        EvacuandoHaciaSalida,
        EvacuandoHaciaEncuentro,
        SiguiendoJugador,
        ASalvo
    }

    [Header("Identidad y Referencias")]
    [SerializeField] TipoNPC tipo = TipoNPC.Normal;
    [SerializeField] string nombreRol = "Persona";
    [SerializeField] int puntosRescate = 10;
    [SerializeField] Transform puntoEncuentro;
    [SerializeField] Transform cuerpo;
    [SerializeField] float alturaRebote = 0.12f;
    [SerializeField] float pasosPorSegundo = 3f;

    [Header("Patrulla Previa")]
    [SerializeField] float radioPatrulla = 4.5f;
    [SerializeField] float esperaPatrullaMin = 1.5f;
    [SerializeField] float esperaPatrullaMax = 4f;

    [Header("Rescate y Evacuación")]
    [SerializeField] float distanciaSeguirJugador = 2.2f;
    [SerializeField] float radioLlegadaEncuentro = 4.5f;

    static readonly List<Vector3> salidasPlantaBaja = new List<Vector3>();
    static readonly List<PersonaEvacuando> todosNPCs = new List<PersonaEvacuando>();
    static bool salidasCacheado;

    public static void ResetearCache()
    {
        salidasCacheado = false;
        salidasPlantaBaja.Clear();
        todosNPCs.Clear();
    }

    public static void NotificarSalidaBloqueada(Vector3 posBloqueada, Vector3 posAlternativa)
    {
        for (int i = salidasPlantaBaja.Count - 1; i >= 0; i--)
        {
            if (Vector3.Distance(salidasPlantaBaja[i], posBloqueada) < 8f)
            {
                salidasPlantaBaja.RemoveAt(i);
            }
        }

        if (NavMesh.SamplePosition(new Vector3(posAlternativa.x, 0f, posAlternativa.z), out NavMeshHit hit, 5f, NavMesh.AllAreas))
        {
            posAlternativa = hit.position;
        }

        foreach (PersonaEvacuando npc in todosNPCs)
        {
            if (npc == null || npc.agente == null || !npc.agente.isOnNavMesh)
            {
                continue;
            }

            if (npc.estado == EstadoNPC.EvacuandoHaciaSalida && Vector3.Distance(npc.salidaObjetivo, posBloqueada) < 8f)
            {
                npc.salidaObjetivo = posAlternativa;
                npc.agente.SetDestination(posAlternativa);
            }
        }
    }

    public static void EntregarSeguidoresEnZona(Vector3 centroZona)
    {
        foreach (PersonaEvacuando npc in todosNPCs)
        {
            if (npc != null && npc.estado == EstadoNPC.SiguiendoJugador)
            {
                npc.CompletarEntregaEnZona(centroZona);
            }
        }
    }

    NavMeshAgent agente;
    GestorEmergencia gestorEmergencia;
    Vector3 posicionCuerpo;
    Vector3 posicionInicial;
    Vector3 destinoEncuentro;
    Vector3 salidaObjetivo;
    Transform objetivoJugador;
    EstadoNPC estado;
    float temporizadorPatrulla;
    float temporizadorSeguir;
    bool emergenciaProcesada;
    bool contado;

    public bool EsRescatable => tipo == TipoNPC.Herido;
    public bool EstaASalvo => estado == EstadoNPC.ASalvo;
    public string NombreRol => nombreRol;
    public int PuntosRescate => puntosRescate;

    public Color ObtenerColorDistintivo()
    {
        if (cuerpo != null)
        {
            Renderer r = cuerpo.GetComponent<Renderer>();
            if (r != null && r.sharedMaterial != null)
            {
                if (r.sharedMaterial.HasProperty("_BaseColor"))
                {
                    return r.sharedMaterial.GetColor("_BaseColor");
                }
                return r.sharedMaterial.color;
            }
        }
        return Color.yellow;
    }

    public string MensajeInteraccion
    {
        get
        {
            if (estado == EstadoNPC.Confundido)
            {
                return "Presiona [E] para guiar hacia punto de encuentro";
            }
            if (estado == EstadoNPC.HeridoEsperando)
            {
                return $"Presiona [E] para rescatar a {nombreRol} (+{puntosRescate} pts)";
            }
            return string.Empty;
        }
    }

    void Awake()
    {
        todosNPCs.Add(this);
        agente = GetComponent<NavMeshAgent>();
        if (agente != null)
        {
            agente.radius = 0.3f;
        }
        if (cuerpo != null)
        {
            posicionCuerpo = cuerpo.localPosition;
        }
        posicionInicial = transform.position;
    }

    void OnDestroy()
    {
        todosNPCs.Remove(this);
    }

    void Start()
    {
        if (puntoEncuentro == null)
        {
            GameObject pe = GameObject.Find("punto_encuentro");
            if (pe != null)
            {
                puntoEncuentro = pe.transform;
            }
        }

        gestorEmergencia = FindFirstObjectByType<GestorEmergencia>();
        CachearSalidasPlantaBaja();

        if (agente != null && !agente.isOnNavMesh)
        {
            if (NavMesh.SamplePosition(transform.position, out NavMeshHit navHit, 4f, NavMesh.AllAreas))
            {
                agente.Warp(navHit.position);
            }
        }

        Vector2 offset = Random.insideUnitCircle * 3.5f;
        Vector3 basePE = puntoEncuentro != null ? puntoEncuentro.position : new Vector3(-52.7f, 0f, -19.8f);
        destinoEncuentro = basePE + new Vector3(offset.x, 0f, offset.y);

        if (tipo == TipoNPC.Herido)
        {
            estado = EstadoNPC.HeridoEsperando;
            GestorEvacuacionHUD.Instancia?.RegistrarRescatable();
        }
        else
        {
            estado = EstadoNPC.Patrullando;
            temporizadorPatrulla = Random.Range(0.2f, esperaPatrullaMax);
            GestorEvacuacionHUD.Instancia?.RegistrarEvacuable();
        }
    }

    static void CachearSalidasPlantaBaja()
    {
        if (salidasCacheado)
        {
            return;
        }
        salidasCacheado = true;
        salidasPlantaBaja.Clear();

        GameObject[] todos = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        foreach (GameObject go in todos)
        {
            if (!go.name.StartsWith("Marcador_Salida"))
            {
                continue;
            }

            Vector3 enSuelo = new Vector3(go.transform.position.x, 0f, go.transform.position.z);
            if (NavMesh.SamplePosition(enSuelo, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            {
                salidasPlantaBaja.Add(hit.position);
            }
        }
    }

    public void Evacuar()
    {
        if (emergenciaProcesada)
        {
            return;
        }
        emergenciaProcesada = true;

        if (tipo == TipoNPC.Normal)
        {
            IniciarRutaEvacuacion();
        }
        else if (tipo == TipoNPC.Desorientado)
        {
            estado = EstadoNPC.Confundido;
            if (agente != null && agente.isOnNavMesh)
            {
                agente.ResetPath();
            }
        }
    }

    public void Interactuar(GameObject interactor)
    {
        if (estado == EstadoNPC.Confundido)
        {
            IniciarRutaEvacuacion();
        }
        else if (estado == EstadoNPC.HeridoEsperando && interactor != null)
        {
            objetivoJugador = interactor.transform;
            estado = EstadoNPC.SiguiendoJugador;
            if (agente != null && agente.isOnNavMesh)
            {
                agente.stoppingDistance = distanciaSeguirJugador;
                agente.SetDestination(objetivoJugador.position);
            }
        }
    }

    void IniciarRutaEvacuacion()
    {
        if (agente == null || !agente.isOnNavMesh)
        {
            return;
        }

        agente.stoppingDistance = 0.5f;

        if (salidasPlantaBaja.Count > 0 && ObtenerSalidaMasCercana(out salidaObjetivo))
        {
            float distSalida = Vector3.Distance(transform.position, salidaObjetivo);
            float distEncuentro = Vector3.Distance(transform.position, destinoEncuentro);
            if (distSalida < distEncuentro)
            {
                estado = EstadoNPC.EvacuandoHaciaSalida;
                agente.SetDestination(salidaObjetivo);
                return;
            }
        }

        estado = EstadoNPC.EvacuandoHaciaEncuentro;
        agente.SetDestination(destinoEncuentro);
    }

    bool ObtenerSalidaMasCercana(out Vector3 mejorSalida)
    {
        mejorSalida = Vector3.zero;
        float mejorDist = float.MaxValue;
        foreach (Vector3 s in salidasPlantaBaja)
        {
            float d = Vector3.SqrMagnitude(transform.position - s);
            if (d < mejorDist)
            {
                mejorDist = d;
                mejorSalida = s;
            }
        }
        return mejorDist < float.MaxValue;
    }

    void Update()
    {
        if (!emergenciaProcesada && gestorEmergencia != null && gestorEmergencia.EmergenciaIniciada)
        {
            Evacuar();
        }

        ActualizarEstado();
        AnimarCuerpo();
    }

    void ActualizarEstado()
    {
        if (agente == null || !agente.isOnNavMesh)
        {
            return;
        }

        switch (estado)
        {
            case EstadoNPC.Patrullando:
                if (!agente.pathPending && agente.remainingDistance <= agente.stoppingDistance + 0.1f)
                {
                    temporizadorPatrulla -= Time.deltaTime;
                    if (temporizadorPatrulla <= 0f)
                    {
                        IrAPuntoAleatorioMismoPiso();
                        temporizadorPatrulla = Random.Range(esperaPatrullaMin, esperaPatrullaMax);
                    }
                }
                break;

            case EstadoNPC.EvacuandoHaciaSalida:
                if (Vector3.Distance(transform.position, salidaObjetivo) <= 2.5f)
                {
                    estado = EstadoNPC.EvacuandoHaciaEncuentro;
                    agente.SetDestination(destinoEncuentro);
                }
                break;

            case EstadoNPC.EvacuandoHaciaEncuentro:
                if (!contado && puntoEncuentro != null && Vector3.Distance(transform.position, puntoEncuentro.position) <= radioLlegadaEncuentro)
                {
                    contado = true;
                    estado = EstadoNPC.ASalvo;
                    GestorEvacuacionHUD.Instancia?.NotificarEvacuado();
                }
                break;

            case EstadoNPC.SiguiendoJugador:
                if (objetivoJugador != null)
                {
                    temporizadorSeguir -= Time.deltaTime;
                    if (temporizadorSeguir <= 0f)
                    {
                        temporizadorSeguir = 0.25f;
                        agente.SetDestination(objetivoJugador.position);
                    }
                }
                break;
        }
    }

    public void CompletarEntregaEnZona(Vector3 centroZona)
    {
        if (contado || estado != EstadoNPC.SiguiendoJugador)
        {
            return;
        }

        contado = true;
        estado = EstadoNPC.ASalvo;
        if (agente != null && agente.isOnNavMesh)
        {
            agente.stoppingDistance = 0.4f;
            Vector2 offset = Random.insideUnitCircle * 2.2f;
            Vector3 destino = centroZona + new Vector3(offset.x, 0f, offset.y);
            if (NavMesh.SamplePosition(destino, out NavMeshHit hit, 3f, NavMesh.AllAreas))
            {
                agente.SetDestination(hit.position);
            }
            else
            {
                agente.SetDestination(centroZona);
            }
        }

        GestorEvacuacionHUD.Instancia?.NotificarRescatado(puntosRescate, nombreRol);
    }

    public void NotificarLlegadaPuntoEncuentro()
    {
        if (contado || tipo == TipoNPC.Herido)
        {
            return;
        }
        if (estado == EstadoNPC.EvacuandoHaciaSalida || estado == EstadoNPC.EvacuandoHaciaEncuentro)
        {
            contado = true;
            estado = EstadoNPC.ASalvo;
            GestorEvacuacionHUD.Instancia?.NotificarEvacuado();
        }
    }

    void IrAPuntoAleatorioMismoPiso()
    {
        Vector2 random2D = Random.insideUnitCircle * radioPatrulla;
        Vector3 candidato = posicionInicial + new Vector3(random2D.x, 0f, random2D.y);

        if (NavMesh.SamplePosition(candidato, out NavMeshHit hit, 2.5f, NavMesh.AllAreas))
        {
            if (Mathf.Abs(hit.position.y - posicionInicial.y) < 1.0f)
            {
                agente.SetDestination(hit.position);
            }
        }
    }

    void AnimarCuerpo()
    {
        if (cuerpo == null || agente == null || agente.speed <= 0.01f)
        {
            return;
        }

        float rapidez = agente.velocity.magnitude / agente.speed;
        float rebote = Mathf.Abs(Mathf.Sin(Time.time * pasosPorSegundo * Mathf.PI)) * alturaRebote * rapidez;
        cuerpo.localPosition = posicionCuerpo + Vector3.up * rebote;
    }
}
