using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class puertaElectricaScript : MonoBehaviour
{
    private ControladorPartida controlador_Partida;
    private ControladorUI controlador_UI;
    private bool activado = false;
    private GameObject puerta;
    private AudioSource audioSource;
    public AudioClip[] audiosActivación;

    void Start()
    {
        controlador_Partida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();
        controlador_UI = GameObject.Find("ControladorPartida").GetComponent<ControladorUI>();
        audioSource = GetComponent<AudioSource>();
        puerta = this.transform.GetChild(3).gameObject;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (!activado)
            {
                controlador_UI.cambiarTxtInteraccion("Antes debes activar la electricidad");
                controlador_UI.txt_interacción.enabled = true;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            controlador_Partida.textoParaComprarDesactivar();
        }
    }

    internal void activar()
    {
        activado = true;
        controlador_UI.controlador_Partida.textoParaComprarDesactivar();
        puerta.SetActive(false);
    }
}
