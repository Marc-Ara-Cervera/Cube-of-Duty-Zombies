using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

public class Bonificaciones : MonoBehaviour
{
    private ControladorPartida controlador_Partida;
    private float cont_Destruccion = 60;
    private AudioSource AS_Potenciador;
    public AudioClip sonidoCoger;
    // Start is called before the first frame update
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
            cont_Destruccion -= Time.deltaTime;
            transform.Rotate(0, 1, 0);
        }

        if(cont_Destruccion <= 0)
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

            AS_Potenciador.clip = sonidoCoger;
            AS_Potenciador.Play();
            Destroy(gameObject);
        }

    }

}
