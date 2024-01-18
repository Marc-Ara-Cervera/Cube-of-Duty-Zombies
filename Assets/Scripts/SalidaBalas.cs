using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SalidaBalas : MonoBehaviour
{
    public ControladorPartida controlador_Partida;
    public ControladorUI controlador_UI;
    public TMP_Text texto;
    void Start()
    {
        texto = this.GetComponent<TMP_Text>();
        controlador_UI.txt_balas = texto;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
