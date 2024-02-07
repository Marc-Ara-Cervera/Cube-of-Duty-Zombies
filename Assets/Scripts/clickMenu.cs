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
        }
    }

    public void cambiarValor(int num)
    {
        this.gameObject.GetComponent<Slider>().value += num;
    }
}
