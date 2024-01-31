using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.OnScreen;
using Object = UnityEngine.Object;

public class CameraRotation : MonoBehaviour
{
    // Start is called before the first frame update
    private float sensH = 3.0f;
    private float sensV = 3.0f;
    public float multSensH = 1;
    public float multSensV = 1;
    private float HRotation = 0.0f;
    private float VRotation = 0.0f;
    public Object jugador;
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
        // Update is called once per frame
    void Update()
    {
        if (!controlador_Partida.pausa)
        {
            try
            {
                if (playerInput.actions["Camara"].activeControl.ToString().Contains("Mouse"))
                {
                    sensH = 0.3f * multSensH;
                    sensV = 0.3f * multSensV;
                }
                else
                {
                    sensH = 3 * multSensH;
                    sensV = 3 * multSensV;
                }
            }
            catch
            {
            }

            HRotation += sensH * playerInput.actions["Camara"].ReadValue<Vector2>().x;
            VRotation -= sensV * playerInput.actions["Camara"].ReadValue<Vector2>().y;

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
}


