using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DoubleTap : MonoBehaviour
{
    [Header("Scripts")]
    private ControladorPartida controlador_Partida;
    private PlayerInput playerInput;
    public Sprite imagenVentaja;

    [Header("Audio")]
    private AudioSource audioSource;
    public AudioClip[] audiosCompra;

    [Header("Variables")]
    public bool boo_comprado = false;
    public int int_coste;
    public string str_nombre;

    void Start()
    {
        controlador_Partida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();
        audioSource = GetComponent<AudioSource>();
        playerInput = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInput>();
    }

    void OnTriggerStay(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            if (!boo_comprado)
            {
                controlador_Partida.textoParaComprar(str_nombre, int_coste, false);
                if (playerInput.actions["Interactuar"].WasPressedThisFrame())
                {
                    if (controlador_Partida.int_puntos >= int_coste)
                    {
                        controlador_Partida.restarPuntos(int_coste);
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
        controlador_Partida.textoParaComprarDesactivar();
    }

    private void comprar()
    {
        if(!(controlador_Partida.mult_Daño == 1000))
        {
            controlador_Partida.mult_Daño = 2;
        }
        controlador_Partida.activarVentaja(imagenVentaja);

        boo_comprado = true;
        controlador_Partida.textoParaComprarDesactivar();
    }
}
