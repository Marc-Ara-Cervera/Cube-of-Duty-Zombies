using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class TPScript : MonoBehaviour
{
    private ControladorPartida controladorPartida;
    private ControladorUI controladorUI;

    private AudioSource audioSource;
    public GameObject[] teletransportadores;
    private Transform puntoTP;
    private bool activo = false;
    private bool jugadorDentro = false;
    private PlayerInput playerInput;              

    public AudioClip[] audiosTeletransporte;
    //0 activar
    //1 teletransporte
    //2 enviar
    //3 recibir
    //4 fallo

    void Start()
    {
        controladorPartida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();    
        controladorUI = controladorPartida.gameObject.GetComponent<ControladorUI>();
        audioSource = GetComponent<AudioSource>();
        playerInput = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInput>();
        teletransportadores = eliminarEste();
        puntoTP = gameObject.transform.parent.transform.GetChild(1).transform;
    }

    private GameObject[] eliminarEste()
    {
        teletransportadores = GameObject.FindGameObjectsWithTag("TP");
        List<GameObject> tps = teletransportadores.ToList();
        tps.Remove(this.gameObject.transform.parent.gameObject);
        return tps.ToArray();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorDentro = true;
            if (controladorPartida.electricidadActivada && !activo)
            {
                controladorUI.textoTeletransporte(true);
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorDentro = false;
            controladorUI.textoTeletransporte(false);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (controladorPartida.electricidadActivada && other.CompareTag("Player") && !activo)
        {
            if (playerInput.actions["Interactuar"].WasPressedThisFrame())
            {
                StartCoroutine(activar());
            }
        }
    }

    IEnumerator activar()
    {
        activo = true;
        controladorUI.textoTeletransporte(false);
        audioSource.clip = audiosTeletransporte[0];
        audioSource.loop = false;
        audioSource.Play();
        yield return new WaitForSeconds(4);
        audioSource.clip = audiosTeletransporte[2];
        audioSource.Play();
        yield return new WaitForSeconds(2);
        if (jugadorDentro)
        {
            controladorUI.activarEfectoTP(true);
            audioSource.clip = audiosTeletransporte[1];
            audioSource.loop = true;
            audioSource.Play();
            controladorPartida.pausa = true;
            yield return new WaitForSeconds(3.5f);
            audioSource.Stop();
            controladorUI.activarEfectoTP(false);
            controladorPartida.pausa = false;
            teletransportadores[UnityEngine.Random.Range(0, teletransportadores.Length)].GetComponentInChildren<TPScript>().recibir();
            controladorUI.activarCursor(false);
        }
        else
        {
            audioSource.clip = audiosTeletransporte[4];
            audioSource.loop = false;
            audioSource.Play();
        }
        activo = false;
    }

    public void recibir()
    {
        audioSource.clip = audiosTeletransporte[3];
        audioSource.loop = false;
        audioSource.Play();
        GameObject Jugador = GameObject.Find("Jugador");
        Jugador.transform.position = puntoTP.position;
    }
}
