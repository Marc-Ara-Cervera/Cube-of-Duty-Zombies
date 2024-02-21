using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ElectricidadScript : MonoBehaviour
{
    [Header("Scripts")]
    private ControladorPartida controladorPartida;
    private ControladorUI controladorUI;
    private PlayerInput playerInput;

    [Header("Objetos")]
    private GameObject[] GO_puertasElectricas;

    private bool bool_activado = false;

    [Header("Audio")]
    private AudioSource audioSource;
    public AudioClip[] audiosElectricidad;

    void Start()
    {
        controladorPartida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();
        controladorUI = GameObject.Find("ControladorPartida").GetComponent<ControladorUI>();
        GO_puertasElectricas = GameObject.FindGameObjectsWithTag("PuertaElectrica");
        playerInput = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInput>();
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!bool_activado && other.CompareTag("Player"))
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
        if (!bool_activado && other.CompareTag("Player"))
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
        bool_activado = true;
        foreach(GameObject puertaElectrica in GO_puertasElectricas)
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
