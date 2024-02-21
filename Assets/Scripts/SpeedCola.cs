using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpeedCola : MonoBehaviour
{
    [Header("Script")]
    private ControladorPartida controlador_Partida;
    private ControladorJugador controlador_Jugador;
    private PlayerInput playerInput;

    [Header("GameObject")]
    private GameObject puerta;
    public Sprite imagenVentaja;

    [Header("Audio")]
    public AudioSource AS_Recarga;
    private AudioSource audioSource;
    public AudioClip[] audiosCompra;

    [Header("Variables")]
    private bool bool_comprado = false;
    public int int_coste;
    public string string_nombre;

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
                controlador_Partida.textoParaComprar(string_nombre, int_coste, false);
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
        controlador_Jugador.float_multRecarga = 2;
        AS_Recarga.pitch = 2;
        controlador_Partida.activarVentaja(imagenVentaja);

        bool_comprado = true;
        controlador_Partida.textoParaComprarDesactivar();
    }
}
