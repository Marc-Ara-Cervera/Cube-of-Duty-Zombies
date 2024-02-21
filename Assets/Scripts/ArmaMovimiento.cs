using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ArmaMovimiento : MonoBehaviour
{
    private float float_walkShakeIntensity = 0.4f;
    private float float_walkShakeSpeed = 3.5f;
    private bool bool_corriendo;
    private bool bool_caminando;
    private Vector3 v3_posicionInicial;
    private Vector3 v3_shakeOffset;
    public ControladorPartida controlador_Partida;
    private Movimiento movimiento;

    void Start()
    {
        v3_posicionInicial = transform.localPosition;
        movimiento = GameObject.FindGameObjectWithTag("Player").GetComponent<Movimiento>();
    }

    void Update()
    {
        if (!controlador_Partida.pausa)
        {
            ShakeMovimiento();

            bool_corriendo = movimiento.bool_corriendo && movimiento.playerInput.actions["Movimiento"].ReadValue<Vector2>() != new Vector2(0, 0);
            bool_caminando = !movimiento.bool_corriendo && movimiento.playerInput.actions["Movimiento"].ReadValue<Vector2>() != new Vector2(0, 0);
        }
    }

    void ShakeMovimiento()
    {
        if (bool_corriendo)
        {
            float_walkShakeIntensity = 0.04f;
            float_walkShakeSpeed = 5f;
        }
        else if(bool_caminando)
        {
            float_walkShakeIntensity = 0.017f;
            float_walkShakeSpeed = 2f;
        }
        else
        {
            float_walkShakeIntensity = 0.01f;
            float_walkShakeSpeed = 1f;
        }

        float shakeAmountX = Mathf.Cos(Time.time * float_walkShakeSpeed) * float_walkShakeIntensity;
        float shakeAmountY = Mathf.Cos(Time.time * float_walkShakeSpeed) * float_walkShakeIntensity;

        // Aplicar el temblor al arma
        v3_shakeOffset = new Vector3(shakeAmountX, shakeAmountY, 0.0f);
        transform.localPosition = v3_posicionInicial + v3_shakeOffset;
    }
}


