using UnityEngine;

// Pulsador manual de alarma interactuable con [E].
// Dispara la emergencia de inmediato si se activa antes de los 5 segundos iniciales.
public class PulsadorAlarma : MonoBehaviour, IInteractable
{
    [SerializeField] GestorEmergencia gestorEmergencia;
    [SerializeField] Renderer indicadorLuz;
    [SerializeField] string mensaje = "Presiona [E] para activar alarma manual";

    bool activado;

    public string MensajeInteraccion
    {
        get
        {
            if (activado || (gestorEmergencia != null && gestorEmergencia.EmergenciaIniciada))
            {
                return string.Empty;
            }
            return mensaje;
        }
    }

    void Start()
    {
        if (gestorEmergencia == null)
        {
            gestorEmergencia = FindFirstObjectByType<GestorEmergencia>();
        }
    }

    public void Interactuar(GameObject interactor)
    {
        if (activado)
        {
            return;
        }

        activado = true;
        if (gestorEmergencia != null)
        {
            gestorEmergencia.IniciarEmergencia();
        }
        if (indicadorLuz != null)
        {
            indicadorLuz.material.color = Color.green;
        }
    }
}
