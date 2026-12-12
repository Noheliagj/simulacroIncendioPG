using UnityEngine;

// Zona de humo denso que daña al jugador de forma continua mientras permanece dentro.
// Al agacharse, SaludJugador reduce este daño en un 75 %.
[RequireComponent(typeof(Collider))]
public class ZonaHumo : MonoBehaviour
{
    [SerializeField] float danoPorSegundo = 12f;
    [SerializeField] bool activaDesdeInicio = false;

    bool activa;

    void Awake()
    {
        activa = activaDesdeInicio;
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    public void Activar()
    {
        activa = true;
    }

    void OnTriggerStay(Collider otro)
    {
        if (!activa)
        {
            return;
        }

        SaludJugador salud = otro.GetComponent<SaludJugador>();
        if (salud != null)
        {
            salud.AplicarDanoHumo(danoPorSegundo);
        }
    }
}
