using UnityEngine;

// Contrato para objetos del escenario con los que el jugador puede interactuar usando [E].
public interface IInteractable
{
    string MensajeInteraccion { get; }
    void Interactuar(GameObject interactor);
}
