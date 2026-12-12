using TMPro;
using UnityEngine;

// Gestiona y muestra en el HUD los contadores de NPCs evacuados y rescatados.
public class GestorEvacuacionHUD : MonoBehaviour
{
    public static GestorEvacuacionHUD Instancia { get; private set; }

    [SerializeField] TMP_Text textoEvacuados;
    [SerializeField] TMP_Text textoRescatados;

    int evacuados;
    int totalEvacuables;
    int rescatados;
    int totalRescatables;

    void Awake()
    {
        Instancia = this;
        ActualizarUI();
    }

    public void RegistrarEvacuable()
    {
        totalEvacuables++;
        ActualizarUI();
    }

    public void RegistrarRescatable()
    {
        totalRescatables++;
        ActualizarUI();
    }

    public void NotificarEvacuado()
    {
        evacuados++;
        ActualizarUI();
    }

    public void NotificarRescatado()
    {
        rescatados++;
        ActualizarUI();
    }

    void ActualizarUI()
    {
        if (textoEvacuados != null)
        {
            textoEvacuados.text = $"Evacuados: {evacuados}/{totalEvacuables}";
        }
        if (textoRescatados != null)
        {
            textoRescatados.text = $"Rescatados: {rescatados}/{totalRescatables}";
        }
    }
}
