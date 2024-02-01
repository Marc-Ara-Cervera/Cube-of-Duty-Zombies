using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public class CameraRotation : MonoBehaviour
{
    // Start is called before the first frame update
    private float sensH = 2.5f;
    private float sensV = 2.5f;
    public float multSensH = 5;
    public float multSensV = 5;
    private float HRotation = 0.0f;
    private float VRotation = 0.0f;
    public Object jugador;
    private ControladorPartida controlador_Partida;
    private ControladorUI controlador_UI;
    private PlayerInput playerInput;
    public Slider barraSensivilidad;
    public TMP_Text textoSensibilidad;
    void Start()
    {
        controlador_UI = GameObject.Find("ControladorPartida").GetComponent<ControladorUI>();
        controlador_Partida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();
        controlador_UI.cambiarTxtInteraccion(Input.touchSupported + "");
        controlador_UI.interaccionActivo(true);
        playerInput = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInput>();
    }
        // Update is called once per frame
    void Update()
    {
        if (!controlador_Partida.pausa)
        {
            try
            {
                if (playerInput.actions["Camara"].activeControl.ToString().Contains("Mouse"))
                {
                    sensH = 0.5f * multSensH;
                    sensV = 0.5f * multSensV;
                }
                else
                {
                    sensH = 12f * multSensH;
                    sensV = 12f * multSensV;
                }
            }
            catch
            {
            }

            HRotation += sensH * playerInput.actions["Camara"].ReadValue<Vector2>().x * Time.deltaTime;
            VRotation -= sensV * playerInput.actions["Camara"].ReadValue<Vector2>().y * Time.deltaTime;

            if (VRotation > 50)
            {
                VRotation = 50;
            }
            else if (VRotation < -50)
            {
                VRotation = -50;
            }

            transform.eulerAngles = new Vector3(VRotation, HRotation, 0.0f);
        }
    }

    public void CambiarMultSensivilidad()
    {
        multSensH = barraSensivilidad.value;
        multSensV = barraSensivilidad.value;
        textoSensibilidad.text = ((int) barraSensivilidad.value ) + "";
    }
}


