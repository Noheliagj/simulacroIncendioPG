using UnityEngine;

// Controla el Shader Graph SG_MarcadorSalida en los carteles Marcador_Salida
// entre Normal (0), Emergencia (1) y Bloqueada (2).
public class ControladorCartelSalida : MonoBehaviour
{
    public enum EstadoSalida
    {
        Normal = 0,
        Emergencia = 1,
        Bloqueada = 2
    }

    static readonly int PropEstado = Shader.PropertyToID("_Estado");

    [SerializeField] Renderer objetivoRenderer;
    [SerializeField] EstadoSalida estadoActual = EstadoSalida.Normal;

    MaterialPropertyBlock mpb;
    GestorEmergencia gestor;
    bool emergenciaAplicada;

    void Awake()
    {
        if (objetivoRenderer == null)
        {
            objetivoRenderer = GetComponent<Renderer>();
        }
        mpb = new MaterialPropertyBlock();
        AplicarEstado();
    }

    void Start()
    {
        gestor = FindFirstObjectByType<GestorEmergencia>();
    }

    void Update()
    {
        if (!emergenciaAplicada && gestor != null && gestor.EmergenciaIniciada)
        {
            emergenciaAplicada = true;
            if (estadoActual == EstadoSalida.Normal)
            {
                EstablecerEstado(EstadoSalida.Emergencia);
            }
        }
    }

    public void EstablecerEstado(EstadoSalida nuevoEstado)
    {
        estadoActual = nuevoEstado;
        AplicarEstado();
    }

    void AplicarEstado()
    {
        if (objetivoRenderer == null)
        {
            return;
        }
        if (mpb == null)
        {
            mpb = new MaterialPropertyBlock();
        }
        objetivoRenderer.GetPropertyBlock(mpb);
        mpb.SetFloat(PropEstado, (float)estadoActual);
        objetivoRenderer.SetPropertyBlock(mpb);
    }
}
