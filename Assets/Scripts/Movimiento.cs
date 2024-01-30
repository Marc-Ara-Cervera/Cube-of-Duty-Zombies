using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Animations;

public class Movimiento : MonoBehaviour
{
    public float velocidad = 7;
    public CharacterController cc;
    public GameObject camara;
    private Transform t_camara;
    public Correr correr;
    public Vector3 v_vertical;
    public ControladorPartida controlador_Partida;
    public ControladorJugador controlador_Jugador;
    public Boolean corriendo = false;
    public DynamicJoystick joystickI;
    public DynamicJoystick joystickD;
    void Start()
    {
        t_camara = camara.transform;
    }

    void Update()
    {
        if (!(controlador_Partida.boolgameOver || controlador_Partida.pausa))
        {
            if (Input.GetKeyDown(KeyCode.LeftShift) && corriendo == false)
            {
                corriendo = true;
            }
            else if (Input.GetKeyUp(KeyCode.LeftShift) && corriendo == true)
            {
                corriendo = false;
            }

            //Ajustar velocidad al correr
            if (corriendo)
            {
                if ((Input.GetAxis("Horizontal") != 0 && (Input.GetAxis("Vertical") != 0)))
                    velocidad = 6;
                else
                    velocidad = 7;
            }
            else
            {
                if ((Input.GetAxis("Horizontal") != 0 && (Input.GetAxis("Vertical") != 0)))
                    velocidad = 3;
                else
                    velocidad = 4;
            }

            //Colisión con el suelo
            if (!cc.isGrounded)
                v_vertical += Physics.gravity * Time.deltaTime;

            if (Input.touchSupported == true)
            {
                //Rotación y Movimiento
                transform.rotation = new Quaternion(0, t_camara.rotation.y, 0, t_camara.rotation.w);
                Vector3 vector_movimiento;
                vector_movimiento = new Vector3(joystickI.Horizontal, 0, joystickI.Vertical);
                cc.Move((transform.TransformVector(vector_movimiento) * controlador_Jugador.float_velocidadFinal * Time.deltaTime) + v_vertical);
            }
            else
            {
                //Rotación y Movimiento
                transform.rotation = new Quaternion(0, t_camara.rotation.y, 0, t_camara.rotation.w);
                Vector3 vector_movimiento;
                vector_movimiento = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
                cc.Move((transform.TransformVector(vector_movimiento) * controlador_Jugador.float_velocidadFinal * Time.deltaTime) + v_vertical);
            }

            

        }
    }
        

}
