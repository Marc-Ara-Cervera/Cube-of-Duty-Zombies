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
    [Header("Objetos")]
    public CharacterController CharacterController;
    public GameObject GO_camara;

    [Header("Variables")]
    private Transform transform_camara;
    public float float_velocidad = 8;
    public Vector3 v3_vertical;
    public Boolean bool_corriendo = false;

    [Header("Scripts")]
    public ControladorPartida controlador_Partida;
    public ControladorJugador controlador_Jugador;
    internal PlayerInput playerInput;

    void Start()
    {
        transform_camara = GO_camara.transform;
        playerInput = GetComponent<PlayerInput>();
    }

    void Update()
    {
        if (!(controlador_Partida.boolgameOver || controlador_Partida.pausa))
        {
            if (playerInput.actions["Correr"].WasPressedThisFrame())
            {
                bool_corriendo = !bool_corriendo;
            }

            if (playerInput.actions["Movimiento"].ReadValue<Vector2>() == new Vector2(0, 0))
            {
                bool_corriendo = false;
            }

            //Ajustar velocidad al correr
            if (bool_corriendo)
            {
                float_velocidad = 6;
            }
            else
            {
                float_velocidad = 3;
            }

            //Colisión con el suelo
            if (!CharacterController.isGrounded)
            {
                v3_vertical += Physics.gravity * Time.deltaTime;
            }

            //Rotación y Movimiento
            transform.rotation = new Quaternion(0, transform_camara.rotation.y, 0, transform_camara.rotation.w);
            Vector3 vector_movimiento;
            if (playerInput.currentControlScheme.Equals("Táctil"))
            {
                vector_movimiento = new Vector3((playerInput.actions["Movimiento"].ReadValue<Vector2>().x * 0.2f), 0, (playerInput.actions["Movimiento"].ReadValue<Vector2>().y * 0.2f));
            }
            else
            {
                vector_movimiento = new Vector3(playerInput.actions["Movimiento"].ReadValue<Vector2>().x, 0, playerInput.actions["Movimiento"].ReadValue<Vector2>().y);
            }

            CharacterController.Move((transform.TransformVector(vector_movimiento) * controlador_Jugador.float_velocidadFinal * Time.deltaTime) + v3_vertical);
        }
    }
}
