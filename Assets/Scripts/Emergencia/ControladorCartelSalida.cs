using UnityEngine;

// Mantiene los carteles Marcador_Salida en un color verde sólido y estático permanente
// tanto antes como durante toda la emergencia.
public class ControladorCartelSalida : MonoBehaviour
{
    public enum EstadoSalida
    {
        Normal = 0,
        Emergencia = 1,
        Bloqueada = 2
    }

    static readonly int PropBaseColor = Shader.PropertyToID("_BaseColor");
    static readonly int PropEmissionColor = Shader.PropertyToID("_EmissionColor");
    static readonly Color VerdeEstatico = new Color(0f, 0.9f, 0.25f, 1f);

    [SerializeField] Renderer objetivoRenderer;
    [SerializeField] EstadoSalida estadoActual = EstadoSalida.Normal;

    void Awake()
    {
        if (objetivoRenderer == null)
        {
            objetivoRenderer = GetComponent<Renderer>();
        }
        AplicarVerdeEstatico();
    }

    public void EstablecerEstado(EstadoSalida nuevoEstado)
    {
        estadoActual = nuevoEstado;
        AplicarVerdeEstatico();
    }

    void AplicarVerdeEstatico()
    {
        if (objetivoRenderer == null)
        {
            return;
        }
        Material mat = objetivoRenderer.material;
        mat.EnableKeyword("_EMISSION");
        mat.SetColor(PropBaseColor, VerdeEstatico);
        mat.SetColor(PropEmissionColor, VerdeEstatico);
    }
}
