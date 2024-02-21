using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OsitoScript : MonoBehaviour
{
    private ControladorPartida controlador_Partida;

    // Start is called before the first frame update
    void Start()
    {
        controlador_Partida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();
        controlador_Partida.activarCajaAleatoria(GetComponentInParent<HitBoxCaja>().getNumCaja());
    } 
}
