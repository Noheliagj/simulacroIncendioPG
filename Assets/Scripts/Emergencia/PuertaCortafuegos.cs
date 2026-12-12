using UnityEngine;

// Puerta cortafuegos interactuable con [E].
// Al cerrarse bloquea el paso del humo en el sector asociado.
public class PuertaCortafuegos : MonoBehaviour, IInteractable
{
    [SerializeField] Transform hojaPuerta;
    [SerializeField] ZonaHumo zonaHumoSector;
    [SerializeField] Vector3 rotacionAbierta = new Vector3(0f, 90f, 0f);
    [SerializeField] Vector3 rotacionCerrada = Vector3.zero;
    [SerializeField] float velocidadCierre = 6f;

    bool cerrada;

    public string MensajeInteraccion => cerrada ? string.Empty : "Presiona [E] para cerrar puerta cortafuegos";

    void Awake()
    {
        if (hojaPuerta != null)
        {
            hojaPuerta.localRotation = Quaternion.Euler(rotacionAbierta);
        }
    }

    public void Interactuar(GameObject interactor)
    {
        if (cerrada)
        {
            return;
        }

        cerrada = true;
        if (zonaHumoSector != null)
        {
            zonaHumoSector.Desactivar();
        }
    }

    void Update()
    {
        if (hojaPuerta == null)
        {
            return;
        }

        Quaternion objetivo = Quaternion.Euler(cerrada ? rotacionCerrada : rotacionAbierta);
        hojaPuerta.localRotation = Quaternion.Lerp(hojaPuerta.localRotation, objetivo, Time.deltaTime * velocidadCierre);
    }
}
