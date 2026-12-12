using System.Collections;
using UnityEngine;

// Expande progresivamente el incendio hacia puntos cercanos de los pasillos mediante corrutinas.
public class PropagacionFuego : MonoBehaviour
{
    [SerializeField] GameObject prefabFuego;
    [SerializeField] float intervaloSegundos = 10f;
    [SerializeField] Vector3[] puntosPropagacion = new Vector3[]
    {
        new Vector3(0f, 0f, 6f),
        new Vector3(-16f, 0f, 6f),
        new Vector3(2f, 3.01f, 6f),
        new Vector3(-24f, 3.01f, 6f),
        new Vector3(-12f, 6.04f, 6f),
        new Vector3(-18f, 9.02f, 6f)
    };

    bool iniciado;

    public void IniciarPropagacion()
    {
        if (iniciado || prefabFuego == null)
        {
            return;
        }
        iniciado = true;
        StartCoroutine(PropagarCorrutina());
    }

    IEnumerator PropagarCorrutina()
    {
        for (int i = 0; i < puntosPropagacion.Length; i++)
        {
            yield return new WaitForSeconds(intervaloSegundos);

            GameObject nuevo = Instantiate(prefabFuego, puntosPropagacion[i], Quaternion.identity, transform);
            nuevo.name = $"Fuego_Propagado_{i + 1}";
            Fuego fuego = nuevo.GetComponent<Fuego>();
            if (fuego != null)
            {
                fuego.Encender();
            }
        }
    }
}
