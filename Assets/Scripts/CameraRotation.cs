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
    [Header("Variables")]
    private float float_sensH = 2.5f;
    private float float_sensV = 2.5f;
    public float float_multSensH = 7;
    public float float_multSensV = 7;
    private float float_HRotation = 0.0f;
    private float float_VRotation = 0.0f;
    private float float_sensBase;

    [Header("Objetos")]
    public Object jugador;
    public Slider barraSensivilidad;
    public TMP_Text textoSensibilidad;

    [Header("Scripts")]
    private ControladorPartida controlador_Partida;
    private ControladorUI controlador_UI;
    private PlayerInput playerInput;

    void Start()
    {
        controlador_UI = GameObject.Find("ControladorPartida").GetComponent<ControladorUI>();
        controlador_Partida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();
        controlador_UI.cambiarTxtInteraccion(Input.touchSupported + "");
        controlador_UI.interaccionActivo(true);
        playerInput = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInput>();
    }


    void Update()
    {
        if (!controlador_Partida.boolgameOver)
        {
            if (!controlador_Partida.pausa)
            {
                if (playerInput.currentControlScheme.Equals("Mando"))
                {
                    float_sensBase = 20f;
                }
                else if (playerInput.currentControlScheme.Equals("Táctil"))
                {
                    float_sensBase = 2f;
                }
                else
                {
                    float_sensBase = 0.5f;
                }

                float_sensH = float_sensBase * float_multSensH;
                float_sensV = float_sensBase * float_multSensV;

                float_HRotation += float_sensH * playerInput.actions["Camara"].ReadValue<Vector2>().x * Time.deltaTime;
                float_VRotation -= float_sensV * playerInput.actions["Camara"].ReadValue<Vector2>().y * Time.deltaTime;

                if (float_VRotation > 50)
                {
                    float_VRotation = 50;
                }
                else if (float_VRotation < -50)
                {
                    float_VRotation = -50;
                }

                transform.eulerAngles = new Vector3(float_VRotation, float_HRotation, 0.0f);
            }
        }
    }

    public void CambiarMultSensivilidad()
    {
        float_multSensH = barraSensivilidad.value;
        float_multSensV = barraSensivilidad.value;
        textoSensibilidad.text = ((int) barraSensivilidad.value ) + "";
    }
}


