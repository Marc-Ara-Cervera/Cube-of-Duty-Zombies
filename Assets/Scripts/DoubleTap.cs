using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoubleTap : MonoBehaviour
{
    private ControladorPartida controlador_Partida;
    private ControladorJugador controlador_Jugador;
    public bool comprado = false;
    private GameObject puerta;
    private AudioSource audioSource;
    public AudioClip[] audiosCompra;
    public Sprite imagenVentaja;

    public int coste;
    public string nombre;
    void Start()
    {
        controlador_Jugador = GameObject.Find("Jugador").GetComponent<ControladorJugador>();
        controlador_Partida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();
        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerStay(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            if (!comprado)
            {
                controlador_Partida.textoParaComprar(nombre, coste, false);
                if (Input.GetKeyDown(KeyCode.E))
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
        if(!(controlador_Partida.mult_Daño == 1000))
        {
            controlador_Partida.mult_Daño = 2;
        }
        controlador_Partida.activarVentaja(imagenVentaja);

        comprado = true;
        controlador_Partida.textoParaComprarDesactivar();
    }
}
