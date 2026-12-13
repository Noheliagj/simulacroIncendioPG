using UnityEngine;
using UnityEngine.UI;

// Controla el color y la escala de Mira_Centro en el HUD según el objetivo al que apunta el jugador.
public class ControladorMiraHUD : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] InteractorJugador interactor;
    [SerializeField] ControladorExtintor controladorExtintor;
    [SerializeField] RectTransform miraTransform;
    [SerializeField] Graphic[] graficosMira;

    [Header("Colores")]
    [SerializeField] Color colorNormal = new Color(1f, 1f, 1f, 0.55f);
    [SerializeField] Color colorInteractuable = new Color(0.15f, 0.95f, 1f, 1f);
    [SerializeField] Color colorFuego = new Color(1f, 0.35f, 0.1f, 1f);

    [Header("Escala")]
    [SerializeField] float escalaNormal = 1f;
    [SerializeField] float escalaObjetivo = 1.35f;
    [SerializeField] float velocidadTransicion = 14f;

    void Reset()
    {
        miraTransform = GetComponent<RectTransform>();
    }

    void Start()
    {
        if (miraTransform == null)
        {
            miraTransform = GetComponent<RectTransform>();
        }
        if (interactor == null)
        {
            interactor = FindFirstObjectByType<InteractorJugador>();
        }
        if (controladorExtintor == null)
        {
            controladorExtintor = FindFirstObjectByType<ControladorExtintor>();
        }
    }

    void Update()
    {
        Color colorDestino = colorNormal;
        float escalaDestino = escalaNormal;

        if (controladorExtintor != null && controladorExtintor.ApuntandoAFuego)
        {
            colorDestino = colorFuego;
            escalaDestino = escalaObjetivo;
        }
        else if (interactor != null && interactor.TieneInteractuable)
        {
            colorDestino = colorInteractuable;
            escalaDestino = escalaObjetivo;
        }

        float t = Time.unscaledDeltaTime * velocidadTransicion;

        if (miraTransform != null)
        {
            miraTransform.localScale = Vector3.Lerp(miraTransform.localScale, Vector3.one * escalaDestino, t);
        }

        if (graficosMira != null)
        {
            for (int i = 0; i < graficosMira.Length; i++)
            {
                if (graficosMira[i] != null)
                {
                    graficosMira[i].color = Color.Lerp(graficosMira[i].color, colorDestino, t);
                }
            }
        }
    }
}
