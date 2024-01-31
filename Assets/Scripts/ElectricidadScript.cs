using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ElectricidadScript : MonoBehaviour
{
    private ControladorPartida controladorPartida;
    private ControladorUI controladorUI;
    private AudioSource audioSource;
    private GameObject[] puertasElectricas;
    private PlayerInput playerInput;
    private bool activado = false;

    public AudioClip[] audiosElectricidad;
    //0 Electricidad_activar
    //1 Electricidad_activada

    void Start()
    {
        controladorPartida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();
        controladorUI = GameObject.Find("ControladorPartida").GetComponent<ControladorUI>();
        puertasElectricas = GameObject.FindGameObjectsWithTag("PuertaElectrica");
        playerInput = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInput>();
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!activado && other.CompareTag("Player"))
        {
            controladorUI.textoElectricidad(true);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            controladorUI.textoElectricidad(false);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (!activado && other.CompareTag("Player"))
        {
            if (playerInput.actions["Interactuar"].WasPressedThisFrame())
            {
                StartCoroutine(activar());
            }
        }
    }

    IEnumerator activar()
    {
        this.GetComponentInParent<Animator>().Play("Electricidad_activar");
        audioSource.clip = audiosElectricidad[0];
        audioSource.Play();
        activado = true;
        foreach(GameObject puertaElectrica in puertasElectricas)
        {
            puertaElectrica.GetComponent<puertaElectricaScript>().activar();
        }
        controladorPartida.electricidadActivada = true;
        controladorUI.textoElectricidad(false);
        yield return new WaitForSeconds(10);
        audioSource.clip = audiosElectricidad[1];
        audioSource.loop = true;
        audioSource.volume = 0.1f;
        audioSource.Play();
    }
}
