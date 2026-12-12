using UnityEngine;

// Objeto recogible en el escenario que entrega un extintor equipado al jugador al presionar [E].
public class ExtintorPickup : MonoBehaviour, IInteractable
{
    [SerializeField] float cargaInicial = 100f;
    [SerializeField] string mensaje = "Presiona [E] para recoger Extintor";

    public string MensajeInteraccion => mensaje;

    public void Interactuar(GameObject interactor)
    {
        if (interactor == null)
        {
            return;
        }

        ControladorExtintor controlador = interactor.GetComponentInChildren<ControladorExtintor>(true);
        if (controlador == null)
        {
            return;
        }

        controlador.Equipar(cargaInicial);
        Destroy(gameObject);
    }
}
