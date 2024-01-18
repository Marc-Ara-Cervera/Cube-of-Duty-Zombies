using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class CameraRotation : MonoBehaviour
{
    // Start is called before the first frame update
    public float sensH = 3.0f;
    public float sensV = 3.0f;
    private float HRotation = 0.0f;
    private float VRotation = 0.0f;
    public Object jugador;
    public ControladorPartida controlador_Partida;
    public DynamicJoystick joystick;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (controlador_Partida.pausa)
        {

        }
        else
        {
            if (Input.GetJoystickNames().Length > 0)
            {
                VRotation -= sensV * Input.GetAxis("Joystick 1");
                Debug.Log(Input.GetAxis("Joystick 1"));
            }
            else
            {
                HRotation += sensH * Input.GetAxis("Mouse X");
                VRotation -= sensV * Input.GetAxis("Mouse Y");
            }

            //if (Input.mousePresent)
            //{
            //    HRotation += sensH * Input.GetAxis("Mouse X");
            //    VRotation -= sensV * Input.GetAxis("Mouse Y");
            //}
            //else
            //{
            //    HRotation += sensH * joystick.Horizontal;
            //    VRotation -= sensV * joystick.Vertical;
            //}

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


