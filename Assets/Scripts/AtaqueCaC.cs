using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class AtaqueCaC : MonoBehaviour
{
    [Header("Scripts")]
    private ControladorJugador controladorJugador;
    private PlayerInput playerInput;

    [Header("Objetos")]
    public Camera cam;
    public Animator animator;
    public MeshRenderer mrCuchillo;
    public GameObject GO_Arma;

    [Header("Variables")]
    private float float_temporizadorAtaque = 3f;

    [Header("Audio")]
    public AudioClip AC_cuchilloAcierto;
    public AudioClip AC_cuchilloFallo;


    // Start is called before the first frame update
    void Start()
    {
        controladorJugador = GameObject.Find("Jugador").GetComponent<ControladorJugador>();
        playerInput = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInput>();
        quitarCuchillo();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerInput.actions["Acuchillar"].WasPressedThisFrame() && float_temporizadorAtaque <= 0 && !(playerInput.actions["Disparar"].WasPressedThisFrame()) && !controladorJugador.bool_ocupado)
        {
            GO_Arma.SetActive(false);
            mrCuchillo.enabled = true;
            animator.SetBool("Acuchillar", true);
        }
        float_temporizadorAtaque -= Time.deltaTime;
    }

    public void ataque()
    {
        Camera camara = cam;
        RaycastHit[] impacto = Physics.RaycastAll(camara.transform.position, camara.transform.forward, 1.3f);

        bool aciertoEncontrado = false;

        for (int i = 0; i < impacto.Length; i++)
        {
            if (impacto[i].transform.CompareTag("Zombie"))
            {
                impacto[i].transform.GetComponent<ZombieScript>().recibirDaño(20f);
                this.GetComponent<AudioSource>().clip = AC_cuchilloAcierto;
                aciertoEncontrado = true;
                break;
            }
        }

        if (!aciertoEncontrado)
        {
            this.GetComponent<AudioSource>().clip = AC_cuchilloFallo;
        }

        this.GetComponent<AudioSource>().Play();
        setTempAtaque();
    }


    public void quitarCuchillo()
    {
        mrCuchillo.enabled = false;
        animator.SetBool("Acuchillar", false);
        GO_Arma.SetActive(true);
    }

    private void setTempAtaque()
    {
        float_temporizadorAtaque = 1;
    }
}
