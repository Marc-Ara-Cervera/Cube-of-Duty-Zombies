using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class HitBoxCaja : MonoBehaviour
{
    [Header("Scripts")]
    private ControladorPartida controlador_Partida;
    private ControladorJugador controlador_Jugador;
    private ControladorUI controlador_UI;
    private Inventario inventario;
    private PlayerInput playerInput;
    private Animator animator;

    [Header("Objetos")]
    public GameObject[] armasdisponibles;
    private GameObject GO_arma;
    private GameObject armaAequipar;

    [Header("Variables")]
    private Transform SpawnArma;
    private bool esperando = false;
    private bool ocupado = false;
    private bool cajaActiva = true;

    private AudioSource audioSource;
    public AudioClip[] audiosCompra;

    void Start()
    {
        GameObject GO_controladorPartida = GameObject.Find("ControladorPartida");
        GameObject GO_jugador = GameObject.Find("Jugador");
        GO_arma = GameObject.Find("Arma");
        inventario = GO_arma.GetComponent<Inventario>();
        controlador_Jugador = GO_jugador.GetComponent<ControladorJugador>();
        controlador_Partida = GO_controladorPartida.GetComponent<ControladorPartida>();
        controlador_UI = GO_controladorPartida.GetComponent<ControladorUI>();
        audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
        SpawnArma = this.transform.GetChild(5).transform;
        playerInput = controlador_Jugador.gameObject.GetComponent<PlayerInput>();
    }

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && !ocupado && cajaActiva)
        {
            if (esperando)
            {
                controlador_UI.interaccionActivo(true);
                controlador_UI.cambiarTxtInteraccion("pulsa E para equipar " + armaAequipar.GetComponent<ArmaScript>().getArma().getNombre());
                if (playerInput.actions["Interactuar"].WasPressedThisFrame())
                {
                    CogerArma();
                }
            }
            else
            {
                controlador_UI.interaccionActivo(true);
                controlador_Partida.textoParaComprar("un arma aleatoria", 950, false);
                if (playerInput.actions["Interactuar"].WasPressedThisFrame())
                {
                    if (controlador_Partida.int_puntos >= 950)
                    {
                        controlador_Partida.restarPuntos(950);
                        audioSource.clip = audiosCompra[0];
                        ocupado = true;
                        animator.SetBool("Comprar", true);
                        controlador_UI.interaccionActivo(false);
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
        int armaAleatoria = Random.Range(0, armasdisponibles.Length);
        armaAequipar = armasdisponibles[armaAleatoria];
        GameObject armaEquipada = inventario.ObtenerEquipada();
        GameObject armaNoEquipada = inventario.ObtenerNoEquipada();

        if (armaNoEquipada.IsUnityNull())
        {
            while ((inventario.ObtenerArmaScript(armaEquipada).getArma().getNombre()).Equals(inventario.ObtenerArmaScript(armaAequipar).getArma().getNombre()))
            {
                armaAleatoria = Random.Range(0, armasdisponibles.Length);
                armaAequipar = armasdisponibles[armaAleatoria];
            }
        }
        else if(!armaNoEquipada.IsUnityNull())
        {
            while ((inventario.ObtenerArmaScript(armaEquipada).getArma().getNombre()).Equals(inventario.ObtenerArmaScript(armaAequipar).getArma().getNombre()) ||
                (inventario.ObtenerArmaScript(armaNoEquipada).getArma().getNombre()).Equals(inventario.ObtenerArmaScript(armaAequipar).getArma().getNombre()))
            {
                armaAleatoria = Random.Range(0, armasdisponibles.Length);
                armaAequipar = armasdisponibles[armaAleatoria];
            }
        }

        armaAequipar = Instantiate(armaAequipar, SpawnArma);

        if (armaAequipar.GetComponent<ArmaScript>().getArma().getNombre().Equals("Osito"))
        {
            if (!desapArma.IsUnityNull())
            {
                StopCoroutine(desapArma);
            }
            animator.SetBool("Desaparecer", true);
            inventario.refrescarMunicion();
        }
        else
        {
            if (!desapArma.IsUnityNull())
            {
                StopCoroutine(desapArma);
            }
            animator.SetBool("Esperar", true);
            esperando = true;
            ocupado = false;
            inventario.refrescarMunicion();
            desapArma = StartCoroutine(desaparecerArma());
        }
    }

    Coroutine desapArma;

    IEnumerator desaparecerArma()
    {
        yield return new WaitForSeconds(30);
        if (!armaAequipar.IsUnityNull())
        {
            animator.SetBool("Esperar", false);
            esperando = false;
            ocupado = true;
            controlador_UI.interaccionActivo(false);
            Destroy(armaAequipar);
        }
    }

    private void CogerArma()
    {
        if (!desapArma.IsUnityNull())
        {
            StopCoroutine(desapArma);
        }
        animator.SetBool("Esperar", false);
        esperando = false;
        ocupado = true;
        controlador_UI.interaccionActivo(false);
        inventario.EquiparArma(armaAequipar);
        Destroy(armaAequipar);
    }

    public void DesactComprar()
    {
        animator.SetBool("Comprar", false);
        StartCoroutine(desactOcupado(2));
    }

    public void DesactDesaparecer()
    {
        animator.SetBool("Desaparecer", false);
        ocupado = false;
        esperando = false;
    }

    private IEnumerator desactOcupado(int segundos)
    {
        yield return new WaitForSeconds(segundos);
        ocupado = false;
    }

    public void cajaActivada(bool bol)
    {
        animator = GetComponent<Animator>();
        cajaActiva = bol;
        animator.SetBool("Desactivada", !cajaActiva);
    }

    internal int getNumCaja()
    {
        return controlador_Partida.getNumCaja(this.gameObject);
    }

    internal void destruirArma()
    {
        Destroy(armaAequipar);
    }
}
