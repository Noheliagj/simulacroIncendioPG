using UnityEngine;

// Controla punto_encuentro:
// - Los NPCs regulares blancos suman +1 a Evacuados al tocar el trigger sin terminar la partida.
// - Solo el jugador finaliza la simulación al entrar tras iniciarse la alarma,
//   contabilizando primero cualquier rescatado que aún lo esté siguiendo.
[RequireComponent(typeof(Collider))]
public class ZonaMetaEncuentro : MonoBehaviour
{
    [SerializeField] GestorEmergencia gestorEmergencia;

    bool finalizado;

    void Awake()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    void Start()
    {
        if (gestorEmergencia == null)
        {
            gestorEmergencia = FindFirstObjectByType<GestorEmergencia>();
        }
    }

    void OnTriggerEnter(Collider otro)
    {
        PersonaEvacuando npc = otro.GetComponentInParent<PersonaEvacuando>();
        if (npc != null)
        {
            npc.NotificarLlegadaPuntoEncuentro();
            return;
        }

        if (finalizado)
        {
            return;
        }
        if (gestorEmergencia != null && !gestorEmergencia.EmergenciaIniciada)
        {
            return;
        }

        if (otro.CompareTag("Player") || otro.GetComponent<ControladorPrimeraPersona>() != null || otro.GetComponent<SaludJugador>() != null)
        {
            finalizado = true;
            PersonaEvacuando.EntregarSeguidoresEnZona(transform.position);
            GestorEvacuacionHUD.Instancia?.FinalizarSimulacro(true);
        }
    }
}
