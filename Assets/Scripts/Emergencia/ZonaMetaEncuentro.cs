using UnityEngine;

// Detecta cuando el jugador llega a punto_encuentro tras iniciarse la emergencia para finalizar con éxito.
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
        if (finalizado)
        {
            return;
        }
        if (gestorEmergencia != null && !gestorEmergencia.EmergenciaIniciada)
        {
            return;
        }

        if (otro.GetComponent<SaludJugador>() != null || otro.GetComponent<ControladorPrimeraPersona>() != null)
        {
            finalizado = true;
            GestorEvacuacionHUD.Instancia?.FinalizarSimulacro(true);
        }
    }
}
