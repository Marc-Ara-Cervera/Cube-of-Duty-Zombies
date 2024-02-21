using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

public class Bonificaciones : MonoBehaviour
{
    [Header("Scripts")]
    private ControladorPartida controlador_Partida;

    [Header("Variabes")]
    private float float_contDestruccion = 60;

    [Header("Audio")]
    private AudioSource AS_Potenciador;
    public AudioClip AC_Coger;

    void Start()
    {
        AS_Potenciador = GameObject.Find("AS_Potenciador").GetComponent<AudioSource>();
        controlador_Partida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();
    }

    // Update is called once per frame
    void Update()
    {
        if (controlador_Partida.pausa)
        {

        }
        else
        {
            float_contDestruccion -= Time.deltaTime;
            transform.Rotate(0, 1, 0);
        }

        if(float_contDestruccion <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (this.name.Contains("MuniciónMáxima"))
            {
                controlador_Partida.municionMaxima();
            
            } else if (this.name.Contains("Nuclear"))
            {
                controlador_Partida.nuclear();

            }
            else if (this.name.Contains("DoblePuntuación"))
            {
                controlador_Partida.EmpezarCorrutinaDP();
            }
            else if (this.name.Contains("BajaInstantanea"))
            {
                controlador_Partida.EmpezarCorrutinaIK();
            }

            AS_Potenciador.clip = AC_Coger;
            AS_Potenciador.Play();
            Destroy(gameObject);
        }

    }

}
