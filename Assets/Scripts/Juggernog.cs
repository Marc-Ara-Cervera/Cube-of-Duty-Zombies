using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Juggernog : MonoBehaviour
{
    [Header("Scripts")]
    private ControladorPartida controlador_Partida;
    private ControladorJugador controlador_Jugador;
    private PlayerInput playerInput;

    [Header("Objetos")]
    public Sprite img_Ventaja;

    [Header("Variables")]
    private bool bool_comprado = false;
    public int int_coste;
    public string str_nombre;

    [Header("Audio")]
    private AudioSource audioSource;
    public AudioClip[] audiosCompra;
    void Start()
    {
        controlador_Jugador = GameObject.Find("Jugador").GetComponent<ControladorJugador>();
        controlador_Partida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();
        playerInput = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInput>();
        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerStay(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            if (!bool_comprado)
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
        controlador_Jugador.int_vidaInicial = 250;
        controlador_Partida.activarVentaja(img_Ventaja);

        bool_comprado = true;
        controlador_Partida.textoParaComprarDesactivar();
    }
}
