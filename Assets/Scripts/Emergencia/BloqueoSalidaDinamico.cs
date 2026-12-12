using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// A los 15 segundos de iniciada la emergencia, bloquea una salida con un derrumbe/incendio,
// activa un NavMeshObstacle con Carve = true y redirige a los NPCs hacia la salida alternativa.
public class BloqueoSalidaDinamico : MonoBehaviour
{
    [SerializeField] float segundosTrasEmergencia = 15f;
    [SerializeField] NavMeshObstacle obstaculoNavMesh;
    [SerializeField] GameObject visualDerrumbe;
    [SerializeField] Fuego fuegoDerrumbe;
    [SerializeField] ControladorCartelSalida cartelSalidaBloqueada;
    [SerializeField] Transform salidaAlternativa;

    bool iniciado;

    void Awake()
    {
        if (obstaculoNavMesh != null)
        {
            obstaculoNavMesh.carving = true;
            obstaculoNavMesh.enabled = false;
        }
        if (visualDerrumbe != null)
        {
            visualDerrumbe.SetActive(false);
        }
        if (cartelSalidaBloqueada == null)
        {
            ControladorCartelSalida[] carteles = FindObjectsByType<ControladorCartelSalida>(FindObjectsSortMode.None);
            float mejor = float.MaxValue;
            foreach (ControladorCartelSalida c in carteles)
            {
                float d = Vector3.SqrMagnitude(c.transform.position - transform.position);
                if (d < mejor)
                {
                    mejor = d;
                    cartelSalidaBloqueada = c;
                }
            }
        }
    }

    public void IniciarTemporizador()
    {
        if (iniciado)
        {
            return;
        }
        iniciado = true;
        StartCoroutine(ActivarBloqueoCorrutina());
    }

    IEnumerator ActivarBloqueoCorrutina()
    {
        yield return new WaitForSeconds(segundosTrasEmergencia);

        if (visualDerrumbe != null)
        {
            visualDerrumbe.SetActive(true);
        }
        if (fuegoDerrumbe != null)
        {
            fuegoDerrumbe.Encender();
        }
        if (obstaculoNavMesh != null)
        {
            obstaculoNavMesh.carving = true;
            obstaculoNavMesh.enabled = true;
        }
        if (cartelSalidaBloqueada != null)
        {
            cartelSalidaBloqueada.EstablecerEstado(ControladorCartelSalida.EstadoSalida.Bloqueada);
        }

        Vector3 alt = salidaAlternativa != null ? salidaAlternativa.position : new Vector3(-48f, 0f, 4.8f);
        PersonaEvacuando.NotificarSalidaBloqueada(transform.position, alt);
        Debug.Log("Salida bloqueada dinámicamente: NPCs recalculando ruta hacia salida de emergencia.");
    }
}
