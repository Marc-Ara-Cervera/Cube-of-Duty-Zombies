using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpeedCola : MonoBehaviour
{
    private ControladorPartida controlador_Partida;
    private ControladorJugador controlador_Jugador;
    private bool comprado = false;
    private GameObject puerta;
    public AudioSource AS_Recarga;
    private AudioSource audioSource;
    public AudioClip[] audiosCompra;
    public Sprite imagenVentaja;
    private PlayerInput playerInput;

    public int coste;
    public string nombre;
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
            if (!comprado)
            {
                controlador_Partida.textoParaComprar(nombre, coste, false);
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
        controlador_Partida.textoParaComprarDesactivar();
    }

    private void comprar()
    {
        controlador_Jugador.mult_recarga = 2;
        AS_Recarga.pitch = 2;
        controlador_Partida.activarVentaja(imagenVentaja);

        comprado = true;
        controlador_Partida.textoParaComprarDesactivar();
    }
}
