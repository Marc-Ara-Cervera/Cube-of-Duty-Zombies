using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PuertaScript : MonoBehaviour
{
    private ControladorPartida controlador_Partida;
    private bool comprado = false;
    private Animator anim_puerta;
    private AudioSource audioSource;
    public AudioClip[] audiosCompra;
    private PlayerInput playerInput;

    public int coste;
    void Start()
    {
        controlador_Partida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();
        audioSource = GetComponent<AudioSource>();
        playerInput = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInput>();
        anim_puerta = this.GetComponentInChildren<Animator>();
    }

    void OnTriggerStay(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            if (!comprado)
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
        anim_puerta.SetBool("PuertaAbierta", true);
        comprado = true;
        controlador_Partida.textoParaComprarDesactivar();
    }
}
