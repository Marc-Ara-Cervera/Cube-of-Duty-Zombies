using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class clickMenu : MonoBehaviour
{

    public ControladorPartida controladorPartida;

    public void accionClick()
    {
        if (this.gameObject.name.Equals("ReanudarPartida"))
        {
            controladorPartida.ActPausa();

        } else if (this.gameObject.name.Equals("ReiniciarPartida"))
        {
            controladorPartida.reiniciarPartida();

        } else if (this.gameObject.name.Equals("TerminarPartida"))
        {
            controladorPartida.gameOver();

        } else if (this.gameObject.name.Equals("Comenzar"))
        {
            this.GetComponent<Comenzarpartida>().Comenzar();
        
        }
        else if (this.gameObject.name.Equals("Cachondeo"))
        {
            this.GetComponent<Comenzarpartida>().ComenzarCachondeo();

        }
        else if (this.gameObject.name.Equals("Cerrar"))
        {
            this.GetComponent<Salir>().cerrar();
        }
    }

    public void cambiarValor(int num)
    {
        this.gameObject.GetComponent<Slider>().value += num;
    }
}
