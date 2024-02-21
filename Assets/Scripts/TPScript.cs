using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class TPScript : MonoBehaviour
{
    [Header ("Scripts")]
    private ControladorPartida controladorPartida;
    private ControladorUI controladorUI;
    private PlayerInput playerInput;

    [Header("Objetos")]
    public GameObject[] GO_teletransportadores;

    [Header("Audio")]
    private AudioSource audioSource;
    public AudioClip[] audiosTeletransporte;

    [Header("Variables")]
    private bool bool_activo = false;
    private bool bool_jugadorDentro = false;   
    private Transform transform_puntoTP;  

    void Start()
    {
        controladorPartida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();    
        controladorUI = controladorPartida.gameObject.GetComponent<ControladorUI>();
        audioSource = GetComponent<AudioSource>();
        playerInput = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInput>();
        GO_teletransportadores = eliminarEste();
        transform_puntoTP = gameObject.transform.parent.transform.GetChild(1).transform;
    }

    private GameObject[] eliminarEste()
    {
        GO_teletransportadores = GameObject.FindGameObjectsWithTag("TP");
        List<GameObject> tps = GO_teletransportadores.ToList();
        tps.Remove(this.gameObject.transform.parent.gameObject);
        return tps.ToArray();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            bool_jugadorDentro = true;
            if (controladorPartida.electricidadActivada && !bool_activo)
            {
                controladorUI.textoTeletransporte(true);
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            bool_jugadorDentro = false;
            controladorUI.textoTeletransporte(false);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (controladorPartida.electricidadActivada && other.CompareTag("Player") && !bool_activo)
        {
            if (playerInput.actions["Interactuar"].WasPressedThisFrame())
            {
                StartCoroutine(activar());
            }
        }
    }

    IEnumerator activar()
    {
        bool_activo = true;
        controladorUI.textoTeletransporte(false);
        audioSource.clip = audiosTeletransporte[0];
        audioSource.loop = false;
        audioSource.Play();
        yield return new WaitForSeconds(4);
        audioSource.clip = audiosTeletransporte[2];
        audioSource.Play();
        yield return new WaitForSeconds(2);
        if (bool_jugadorDentro)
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
            GO_teletransportadores[UnityEngine.Random.Range(0, GO_teletransportadores.Length)].GetComponentInChildren<TPScript>().recibir();
            controladorUI.activarCursor(false);
        }
        else
        {
            audioSource.clip = audiosTeletransporte[4];
            audioSource.loop = false;
            audioSource.Play();
        }
        bool_activo = false;
    }

    public void recibir()
    {
        audioSource.clip = audiosTeletransporte[3];
        audioSource.loop = false;
        audioSource.Play();
        GameObject Jugador = GameObject.Find("Jugador");
        Jugador.transform.position = transform_puntoTP.position;
    }
}
