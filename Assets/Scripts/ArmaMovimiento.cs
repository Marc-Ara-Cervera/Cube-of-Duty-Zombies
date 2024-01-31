using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ArmaMovimiento : MonoBehaviour
{
    private float walkShakeIntensity = 0.4f;
    private float walkShakeSpeed = 3.5f;
    private bool corriendo;
    private bool caminando;
    private Vector3 posicionInicial;
    private Vector3 shakeOffset;
    public ControladorPartida controlador_Partida;
    private Movimiento movimiento;

    // Start is called before the first frame update
    void Start()
    {
        posicionInicial = transform.localPosition;
        movimiento = GameObject.FindGameObjectWithTag("Player").GetComponent<Movimiento>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!controlador_Partida.pausa)
        {
            ShakeMovimiento();

            corriendo = movimiento.corriendo && movimiento.playerInput.actions["Movimiento"].ReadValue<Vector2>() != new Vector2(0, 0);
            caminando = !movimiento.corriendo && movimiento.playerInput.actions["Movimiento"].ReadValue<Vector2>() != new Vector2(0, 0);
        }
    }

    void ShakeMovimiento()
    {
        if (corriendo)
        {
            walkShakeIntensity = 0.04f;
            walkShakeSpeed = 5f;
        }
        else if(caminando)
        {
            walkShakeIntensity = 0.017f;
            walkShakeSpeed = 2f;
        }
        else
        {
            walkShakeIntensity = 0.01f;
            walkShakeSpeed = 1f;
        }

        float shakeAmountX = Mathf.Cos(Time.time * walkShakeSpeed) * walkShakeIntensity;
        float shakeAmountY = Mathf.Cos(Time.time * walkShakeSpeed) * walkShakeIntensity;

        // Aplicar el temblor al arma
        shakeOffset = new Vector3(shakeAmountX, shakeAmountY, 0.0f);
        transform.localPosition = posicionInicial + shakeOffset;
    }
}


