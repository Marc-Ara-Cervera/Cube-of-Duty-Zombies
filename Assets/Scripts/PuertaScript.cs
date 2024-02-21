using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PuertaScript : MonoBehaviour
{

    [Header("Scripts")]
    private ControladorPartida controlador_Partida;
    private PlayerInput playerInput;

    [Header("Variables")]
    private bool bool_comprado = false;
    private Animator animator_puerta;

    [Header("Audio")]
    private AudioSource audioSource;
    public AudioClip[] audiosCompra;

    public int coste;
    void Start()
    {
        controlador_Partida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();
        audioSource = GetComponent<AudioSource>();
        playerInput = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInput>();
        animator_puerta = this.GetComponentInChildren<Animator>();
    }

    void OnTriggerStay(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            if (!bool_comprado)
            {
                controlador_Partida.textoParaComprar("", coste, true);
                if (playerInput.actions["Interactuar"].WasPressedThisFrame())
                {
                    if (controlador_Partida.int_puntos >= coste)
                    {
                        controlador_Partida.restarPuntos(coste);
                        audioSource.clip = audiosCompra[0];
                        comprar();

                    }
                    else
                    {
                        audioSource.clip = audiosCompra[1];
                    }
                    audioSource.Play();
                }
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

    private void comprar()
    {
        animator_puerta.SetBool("PuertaAbierta", true);
        bool_comprado = true;
        controlador_Partida.textoParaComprarDesactivar();
    }
}
