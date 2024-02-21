using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventario : MonoBehaviour
{
    [Header("Scripts")]
    private ControladorUI controladorUI;
    private ControladorJugador controladorJugador;
    private PlayerInput playerInput;

    [Header("GameObject")]
    private List<GameObject> armasEquipadas = new List<GameObject>();

    [Header("Variables")]
    public bool bool_permitirCambioArma;

    private void Start()
    {
        controladorUI = GameObject.Find("ControladorPartida").GetComponent<ControladorUI>();
        controladorJugador = GameObject.Find("Jugador").GetComponent<ControladorJugador>();
        playerInput = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInput>();
        if (ObtenerArmas().Length < 2)
        {
            bool_permitirCambioArma = false;
        }
    }

    private void Update()
    {
        if (playerInput.actions["CambiarArma"].WasPressedThisFrame() && bool_permitirCambioArma && !controladorJugador.bool_ocupado)
        {
            CambiarArmaEquipada();
        }
    }

    public GameObject[] ObtenerArmas()
    {
        armasEquipadas.Clear();
        for (int i = 0; i < this.transform.childCount; i++)
        {
            if (this.transform.GetChild(i).gameObject.CompareTag("Arma"))
            {
                armasEquipadas.Add(this.transform.GetChild(i).gameObject);
            }
        }
        return armasEquipadas.ToArray();
    }

    public GameObject ObtenerEquipada()
    {
        ObtenerArmas();
        for (int i = 0; i < armasEquipadas.Count; i++)
        {
            if (armasEquipadas[i].active)
            {
                return armasEquipadas[i];
            }
        }
        return null;
    }

    public GameObject ObtenerNoEquipada()
    {
        ObtenerArmas();
        for (int i = 0; i < armasEquipadas.Count; i++)
        {
            if (!armasEquipadas[i].active)
            {
                return armasEquipadas[i];
            }
        }
        return null;
    }

    public void EquiparArma(GameObject armaAequipar)
    {
        if(ObtenerArmas().Length > 1)
        {
            GameObject armaEquipada = ObtenerEquipada();
            Instantiate(armaAequipar, this.transform).SetActive(true);
            armaAequipar.GetComponent<ArmaScript>().getArma().setEquipada(true);
            armaEquipada.GetComponent<ArmaScript>().getArma().setEquipada(false);
            armaAequipar.GetComponent<ArmaScript>().getArma().definirAudioSources(armaEquipada.GetComponent<ArmaScript>().devolverAudioSourceDisparo(), armaEquipada.GetComponent<ArmaScript>().devolverAudioSourceRecarga());
            armaAequipar.GetComponent<ArmaScript>().getArma().definirControladores(armaEquipada.GetComponent<ArmaScript>().devolverControladorJugador(), armaEquipada.GetComponent<ArmaScript>().devolverControladorPartida(), armaEquipada.GetComponent<ArmaScript>().devolverControladorUI());
            Destroy(armaEquipada);
            controladorUI.cambiarTxtBalas(armaAequipar.GetComponent<ArmaScript>().getArma().getBalas(), armaAequipar.GetComponent<ArmaScript>().getArma().getCargadores());
        }
        else
        {
            GameObject armaEquipada = ObtenerEquipada();
            Instantiate(armaAequipar, this.transform).SetActive(true);
            armaAequipar.GetComponent<ArmaScript>().getArma().setEquipada(true);
            if (!armaEquipada.IsUnityNull())
            {
                armaEquipada.SetActive(false);
            }
            controladorUI.cambiarTxtBalas(armaAequipar.GetComponent<ArmaScript>().getArma().getBalas(), armaAequipar.GetComponent<ArmaScript>().getArma().getCargadores());
        }

        if (ObtenerArmas().Length > 1)
        {
            bool_permitirCambioArma = true;
        }

    }

    public void refrescarMunicion()
    {
        ObtenerEquipada().GetComponent<ArmaScript>().refrescarMunicion();   
    }

    public ArmaScript ObtenerArmaScript(GameObject arma)
    {
        if (arma.IsUnityNull())
        {
            return null;
        }
        else
        {
            return arma.GetComponent<ArmaScript>();
        }
    }

    private void CambiarArmaEquipada()
    {
        GameObject armaEquipada = ObtenerEquipada();
        GameObject armaNoEquipada = ObtenerNoEquipada();
        if (!armaNoEquipada.IsUnityNull())
        {
            if (!armaEquipada.IsUnityNull())
            {
                armaEquipada.SetActive(false);
            }
            armaNoEquipada.SetActive(true);
            controladorUI.cambiarTxtBalas(armaNoEquipada.GetComponent<ArmaScript>().getArma().getBalas(), armaNoEquipada.GetComponent<ArmaScript>().getArma().getCargadores());
        }
        else
        {
            if (!armaEquipada.IsUnityNull())
            {
                armaEquipada.SetActive(false);
            }
            controladorUI.cambiarTxtBalas(0, 0);
        }
    }

    internal void desactivarArma(GameObject arma)
    {
        CambiarArmaEquipada();
        bool_permitirCambioArma = false;
    }

    internal void ActivarArma(GameObject armaEquipada)
    {
        CambiarArmaEquipada();
        if(ObtenerArmas().Length > 1)
        {
            bool_permitirCambioArma = true;
        }
    }
}
