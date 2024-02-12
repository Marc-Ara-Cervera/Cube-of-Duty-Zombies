using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.OnScreen;

public class Movimiento : MonoBehaviour
{
    public float velocidad = 8;
    public CharacterController cc;
    public GameObject camara;
    private Transform t_camara;
    public Correr correr;
    public Vector3 v_vertical;
    public ControladorPartida controlador_Partida;
    public ControladorJugador controlador_Jugador;
    public Boolean corriendo = false;
    public OnScreenStick joystickI;
    public OnScreenStick joystickD;
    internal PlayerInput playerInput;
    void Start()
    {
        t_camara = camara.transform;
        playerInput = GetComponent<PlayerInput>();
    }

    void Update()
    {
        if (!(controlador_Partida.boolgameOver || controlador_Partida.pausa))
        {
            if (playerInput.actions["Correr"].WasPressedThisFrame())
            {
                corriendo = !corriendo;
            }

            if (playerInput.actions["Movimiento"].ReadValue<Vector2>() == new Vector2(0, 0))
            {
                corriendo = false;
            }

            //Ajustar velocidad al correr
            if (corriendo)
            {
                velocidad = 6;
            }
            else
            {
                velocidad = 3;
            }

            //Colisión con el suelo
            if (!cc.isGrounded)
            {
                v_vertical += Physics.gravity * Time.deltaTime;
            }

            //Rotación y Movimiento
            transform.rotation = new Quaternion(0, t_camara.rotation.y, 0, t_camara.rotation.w);
            Vector3 vector_movimiento;
            if (playerInput.currentControlScheme.Equals("Táctil"))
            {
                vector_movimiento = new Vector3((playerInput.actions["Movimiento"].ReadValue<Vector2>().x * 0.2f), 0, (playerInput.actions["Movimiento"].ReadValue<Vector2>().y * 0.2f));
            }
            else
            {
                vector_movimiento = new Vector3(playerInput.actions["Movimiento"].ReadValue<Vector2>().x, 0, playerInput.actions["Movimiento"].ReadValue<Vector2>().y);
            }

            cc.Move((transform.TransformVector(vector_movimiento) * controlador_Jugador.float_velocidadFinal * Time.deltaTime) + v_vertical);
        }
    }
}
