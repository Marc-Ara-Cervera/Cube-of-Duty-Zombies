using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ArmaScript : MonoBehaviour
{
    [Header ("Scripts")]
    private ControladorUI controlador_UI;
    private ControladorPartida controlador_Partida;
    private ControladorJugador controlador_Jugador;
    private Inventario inventario;
    private PlayerInput playerInput;
    public Arma arma;

    [Header ("Audio")]
    internal AudioSource AS_sonidoDisparo;
    internal AudioSource AS_sonidoRecarga;

    [Header ("Animación")]
    private Animator animator;

    [Header ("Variables")]
    private bool bool_disparando = false;
    private bool bool_recargando = false;

    // Start is called before the first frame update
    void Start()
    {
        playerInput = GetComponentInParent<PlayerInput>();
        AS_sonidoDisparo = GameObject.Find("SonidoDisparo").GetComponent<AudioSource>();
        AS_sonidoRecarga = GameObject.Find("SonidoRecarga").GetComponent<AudioSource>();
        controlador_Jugador = GetComponentInParent<ControladorJugador>();
        GameObject cp = GameObject.Find("ControladorPartida");
        controlador_Partida = cp.GetComponent<ControladorPartida>();
        controlador_UI = cp.GetComponent<ControladorUI>();
        animator = this.GetComponent<Animator>();
        inventario = GetComponentInParent<Inventario>();
        try
        {
            if (inventario.ObtenerEquipada().GetComponent<ArmaScript>().getArma().getNombre().Equals(this.getArma().getNombre()))
            {
                arma.resetNivelArma();
                arma.definirControladores(controlador_Jugador, controlador_Partida, controlador_UI);
                arma.definirAudioSources(AS_sonidoDisparo, AS_sonidoRecarga);
                arma.resetMunicionMax();
                arma.resetMunicion();
            }
        }
        catch {}
    }

    // Update is called once per frame
    void Update()
    {
        if (bool_disparando || bool_recargando)
        {
            try
            {
                controlador_Jugador.bool_ocupado = true;
            }
            catch { }
        }
        else
        {
            try
            {
                controlador_Jugador.bool_ocupado= false;
            }
            catch { }

        }

        if (controlador_Partida.boolgameOver || controlador_Partida.pausa)
        {

        }
        else
        {
            if (controlador_Partida.jugadorDisponible)
            {

                //Disparar
                if (!arma.getAtomatica())
                {
                    if (!bool_disparando && !bool_recargando)
                    {
                        if (playerInput.actions["Disparar"].WasPressedThisFrame() && arma.getBalas() > 0)
                        {
                            try
                            {
                                if (inventario.ObtenerEquipada().GetComponent<ArmaScript>().getArma().getNombre().Equals(this.getArma().getNombre()))
                                {
                                    animator.Play("Disparar");
                                    bool_disparando = true;
                                }
                            }
                            catch { }
                        }
                        else if (playerInput.actions["Disparar"].WasPressedThisFrame() && arma.getBalas() <= 0)
                        {
                            recargar();
                        }
                    }
                    
                }
                else
                {
                    if (!bool_disparando && !bool_recargando)
                    {
                        if (playerInput.actions["Disparar"].IsPressed() && arma.getBalas() > 0)
                        {
                            try
                            {
                                if (inventario.ObtenerEquipada().GetComponent<ArmaScript>().getArma().getNombre().Equals(this.getArma().getNombre()))
                                {
                                    animator.Play("Disparar");
                                    bool_disparando = true;
                                }
                            }
                            catch {}
                        }
                        else if (playerInput.actions["Disparar"].WasPressedThisFrame() && arma.getBalas() <= 0)
                        {
                            recargar();
                        }
                        else if (playerInput.actions["Disparar"].WasReleasedThisFrame() && arma.getBalas() <= 0)
                        {
                            arma.stopSonidoDisparo();
                        }
                        else
                        {
                            
                        }
                    }
                }

                if (playerInput.actions["Disparar"].WasPressedThisFrame() && arma.int_balas > 0 && arma.bool_automatica)
                {
                    AS_sonidoDisparo.Stop();
                    bool_disparando = false;
                }

                //Recargar
                if (playerInput.actions["Recargar"].WasPressedThisFrame() && !playerInput.actions["Disparar"].WasPressedThisFrame() && !bool_disparando && !bool_recargando)
                {
                    recargar();
                }
            }

        }
    }

    public void recargar()
    {
        if (arma.getCargadores() < 1 || arma.int_balas == arma.int_balasMax)
        {
            //Sonido de sin munición, munición al máximo
        }
        else
        {
            controlador_Partida.jugadorDisponible = false;
            AS_sonidoDisparo.Stop();
            animator.speed = 1 * controlador_Jugador.float_multRecarga;
            animator.Play("Recargar");
            bool_recargando = true;
        }
    }

    public void cancRecarga()
    {
        arma.EsperarRecarga();
        animator.speed = 1;
        bool_recargando = false;
    }

    public void refrescarMunicion()
    {
        arma.refrescarMunicion();
    }

    internal Arma getArma()
    {   
        return this.arma;
    }

    public void Disparar()
    {

        arma.disparo(GetComponentInParent<Camera>());
        bool_disparando = true;
    }

    public void desactDisparar()
    {
        bool_disparando = false;
    }

    public void desactRecargar()
    {
        bool_recargando = false;
    }

    internal void quitarCargador()
    {
        arma.quitarCargador();
    }

    internal void ponerCargador()
    {
        arma.ponerCargador();
    }

    internal void ponerCerrojo()
    {
        arma.ponerCerrojo();
    }

    public AudioSource devolverAudioSourceDisparo()
    {
        return AS_sonidoDisparo;
    }

    public AudioSource devolverAudioSourceRecarga()
    {
        return AS_sonidoRecarga;
    }

    internal ControladorJugador devolverControladorJugador()
    {
        return controlador_Jugador;
    }

    internal ControladorPartida devolverControladorPartida()
    {
        return controlador_Partida;
    }

    internal ControladorUI devolverControladorUI()
    {
        return controlador_UI;
    }
}
