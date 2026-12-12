using System;
using UnityEngine;
using UnityEngine.Events;

public class GestorEmergencia : MonoBehaviour
{

    [SerializeField] float segundosAntesDeEmpezar = 5f;
    [SerializeField] UnityEvent alIniciarEmergencia;

    bool emergenciaIniciada;

    public bool EmergenciaIniciada => emergenciaIniciada;

    void Start()
    {
        Invoke(nameof(IniciarEmergencia), segundosAntesDeEmpezar);
    }

    public void IniciarEmergencia()
    {
        if (emergenciaIniciada)
        {
            return;
        }

        emergenciaIniciada = true;
        CancelInvoke(nameof(IniciarEmergencia));
        Debug.Log("!Empezo la emergencia!");
        alIniciarEmergencia.Invoke();
    }
}
