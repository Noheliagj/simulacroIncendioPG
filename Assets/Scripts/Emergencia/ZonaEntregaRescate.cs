using UnityEngine;

// Zona exclusiva en el patio exterior para entregar personajes rescatados sin terminar la partida.
[RequireComponent(typeof(Collider))]
public class ZonaEntregaRescate : MonoBehaviour
{
    void Awake()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    void OnTriggerEnter(Collider otro)
    {
        PersonaEvacuando npc = otro.GetComponentInParent<PersonaEvacuando>();
        if (npc != null)
        {
            npc.CompletarEntregaEnZona(transform.position);
            return;
        }

        if (otro.CompareTag("Player") || otro.GetComponent<ControladorPrimeraPersona>() != null || otro.GetComponent<SaludJugador>() != null)
        {
            PersonaEvacuando.EntregarSeguidoresEnZona(transform.position);
        }
    }
}
