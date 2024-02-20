
using System;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Nueva Arma", menuName = "Arma")]
public class Arma : ScriptableObject {

    [Header ("Variables de arma")]
    public string str_nombre;
    public int int_daño;
    public int int_balas;
    public int int_cargadores;
    public int int_balasMax;
    public int int_balasMaxFin;
    public int int_cargadoresMax;
    public int int_cargadoresMaxFin;
    public int int_nivelArma;
    public int int_precio;
    public bool bool_automatica;

    private bool bool_equipada;

    [Header("Sonido")]
    private AudioSource AS_sonidoDisparo;
    private AudioSource AS_sonidoRecarga;
    public AudioClip AC_sonidoDisparo;
    public AudioClip AC_quitarCargador;
    public AudioClip AC_ponerCargador;
    public AudioClip AC_cerrojo;

    private Camera camara;

    private ControladorUI controlador_UI;
    private ControladorPartida controlador_Partida;
    private ControladorJugador controlador_Jugador;

    public void definirControladores(ControladorJugador cj, ControladorPartida cp, ControladorUI cui)
    {
        controlador_Jugador = cj;
        controlador_Partida = cp;
        controlador_UI = cui;
    }
    
    public void definirAudioSources(AudioSource sd, AudioSource sr)
    {
        AS_sonidoDisparo = sd;
        AS_sonidoRecarga = sr;
    }

    public int getBalas()
    {
        return int_balas;
    }

    public int getCargadores()
    {
        return int_cargadores;
    }
    
    
    public bool getAtomatica()
    {
        return bool_automatica;
    }

    public float getDaño()
    {
        return int_daño * int_nivelArma;
    }

    public string getNombre()
    {
        return this.str_nombre;
    }

    public void resetMunicion()
    {
        int_balas = int_balasMax;
        int_cargadores = int_cargadoresMax;

        controlador_UI.cambiarTxtBalas(int_balas, int_cargadores);
    }

    public void refrescarMunicion()
    {
        controlador_UI.cambiarTxtBalas(int_balas, int_cargadores);
    }

    public void resetNivelArma()
    {
        int_nivelArma = 1;
    }

    public int getNivelArma()
    {
        return int_nivelArma;
    }

    public void mejorarArma()
    {
        this.int_nivelArma++;
        int_balasMax += int_balasMax / 2;
        int_cargadoresMax += int_nivelArma;
        resetMunicion();
    }

    public void disparo(Camera? camara)
    {
        if (!camara.IsUnityNull())
        {
            AS_sonidoDisparo.clip = AC_sonidoDisparo;

            RaycastHit[] impacto = Physics.RaycastAll(camara.transform.position, camara.transform.forward, 900f, Physics.AllLayers, QueryTriggerInteraction.Ignore);
            playSonidoDisparo();
            restarBalas(1);

            for (int i = 0; i < impacto.Length; i++)
            {
                if (impacto[i].transform.CompareTag("Zombie"))
                {
                    Debug.Log(impacto[i].transform.gameObject.name);
                    impacto[i].transform.GetComponent<ZombieScript>().recibirDaño(this.getDaño());
                    break;
                }
            }
        }   
    }

    public void restablecerCargadores()
    {
        int_cargadores = int_cargadoresMax;
        controlador_UI.cambiarTxtBalas(int_balas, int_cargadores);
    }

    public void restarBalas(int balasArestar)
    {
        int_balas = int_balas - balasArestar;
        controlador_UI.cambiarTxtBalas(int_balas, int_cargadores);
    }

    public void EsperarRecarga()
    {
        int_balas = int_balasMax;
        int_cargadores--;
        controlador_UI.cambiarTxtBalas(int_balas, int_cargadores);
        controlador_Partida.jugadorDisponible = true;
    }

    internal void playSonidoDisparo()
    {
        AS_sonidoDisparo.Play();

    }

    internal void stopSonidoDisparo()
    {
        AS_sonidoDisparo.Stop();
    }

    internal void quitarCargador()
    {
        AS_sonidoRecarga.clip = AC_quitarCargador;
        AS_sonidoRecarga.Play();
    }
    
    internal void ponerCargador()
    {
        AS_sonidoRecarga.clip = AC_ponerCargador;
        AS_sonidoRecarga.Play();
    }
    
    internal void ponerCerrojo()
    {
        AS_sonidoRecarga.clip = AC_cerrojo;
        AS_sonidoRecarga.Play();
    }

    internal void municionMaxima()
    {
        int_balas = int_balasMax;
        int_cargadores = int_cargadoresMax;
        controlador_UI.cambiarTxtBalas(int_balas, int_cargadores);
    }

    internal void resetMunicionMax()
    {
        int_balasMax = int_balasMaxFin;
        int_cargadoresMax = int_cargadoresMaxFin;
    }

    internal void setEquipada(bool v)
    {
        bool_equipada = v;
    }
}
