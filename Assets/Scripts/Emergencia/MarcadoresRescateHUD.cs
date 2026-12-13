using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Proyecta marcadores 2D en el Canvas (Screen Space - Overlay) sobre los 6 personajes rescatables
// para que sean visibles a través de las paredes hasta que se entreguen en Zona_Entrega_Rescate.
public class MarcadoresRescateHUD : MonoBehaviour
{
    [SerializeField] TMP_FontAsset fuenteTexto;
    [SerializeField] Vector3 desplazamientoMundo = new Vector3(0f, 2.15f, 0f);

    struct Marcador
    {
        public PersonaEvacuando npc;
        public RectTransform raiz;
        public TMP_Text etiqueta;
    }

    readonly List<Marcador> marcadores = new List<Marcador>();
    Camera camaraPrincipal;

    void Start()
    {
        camaraPrincipal = Camera.main;

        PersonaEvacuando[] todos = FindObjectsByType<PersonaEvacuando>(FindObjectsSortMode.None);
        foreach (PersonaEvacuando npc in todos)
        {
            if (npc != null && npc.EsRescatable)
            {
                CrearMarcador(npc);
            }
        }
    }

    void CrearMarcador(PersonaEvacuando npc)
    {
        GameObject raizGo = new GameObject($"Marcador_{npc.NombreRol}", typeof(RectTransform));
        raizGo.transform.SetParent(transform, false);
        RectTransform raiz = raizGo.GetComponent<RectTransform>();
        raiz.sizeDelta = new Vector2(180f, 60f);

        Color colorNpc = npc.ObtenerColorDistintivo();

        GameObject puntoGo = new GameObject("Punto", typeof(RectTransform), typeof(Image));
        puntoGo.transform.SetParent(raiz, false);
        RectTransform puntoRt = puntoGo.GetComponent<RectTransform>();
        puntoRt.anchoredPosition = new Vector2(0f, -10f);
        puntoRt.sizeDelta = new Vector2(16f, 16f);
        Image img = puntoGo.GetComponent<Image>();
        img.color = colorNpc;
        img.raycastTarget = false;

        GameObject txtGo = new GameObject("Etiqueta", typeof(RectTransform), typeof(TextMeshProUGUI));
        txtGo.transform.SetParent(raiz, false);
        RectTransform txtRt = txtGo.GetComponent<RectTransform>();
        txtRt.anchoredPosition = new Vector2(0f, 16f);
        txtRt.sizeDelta = new Vector2(220f, 40f);

        TextMeshProUGUI tmp = txtGo.GetComponent<TextMeshProUGUI>();
        if (fuenteTexto != null)
        {
            tmp.font = fuenteTexto;
        }
        tmp.fontSize = 15f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = colorNpc;
        tmp.raycastTarget = false;

        marcadores.Add(new Marcador
        {
            npc = npc,
            raiz = raiz,
            etiqueta = tmp
        });
    }

    void LateUpdate()
    {
        if (camaraPrincipal == null)
        {
            camaraPrincipal = Camera.main;
            if (camaraPrincipal == null)
            {
                return;
            }
        }

        for (int i = 0; i < marcadores.Count; i++)
        {
            Marcador m = marcadores[i];
            if (m.npc == null || m.npc.EstaASalvo || !m.npc.gameObject.activeInHierarchy)
            {
                if (m.raiz.gameObject.activeSelf)
                {
                    m.raiz.gameObject.SetActive(false);
                }
                continue;
            }

            Vector3 posMundo = m.npc.transform.position + desplazamientoMundo;
            Vector3 posPantalla = camaraPrincipal.WorldToScreenPoint(posMundo);

            if (posPantalla.z <= 0f)
            {
                if (m.raiz.gameObject.activeSelf)
                {
                    m.raiz.gameObject.SetActive(false);
                }
                continue;
            }

            if (!m.raiz.gameObject.activeSelf)
            {
                m.raiz.gameObject.SetActive(true);
            }

            m.raiz.position = posPantalla;
            float dist = Vector3.Distance(camaraPrincipal.transform.position, m.npc.transform.position);
            m.etiqueta.text = $"{m.npc.NombreRol} ({m.npc.PuntosRescate} pts)\n{Mathf.RoundToInt(dist)} m";
        }
    }
}
