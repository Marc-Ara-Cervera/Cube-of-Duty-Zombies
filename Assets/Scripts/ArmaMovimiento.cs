using System.Collections;
using UnityEngine;

public class ArmaMovimiento : MonoBehaviour
{
    private float walkShakeIntensity = 0.4f;
    private float walkShakeSpeed = 3.5f;
    private bool corriendo;
    private bool caminando;
    private Vector3 posicionInicial;
    private Vector3 shakeOffset;
    public ControladorPartida controlador_Partida;

    // Start is called before the first frame update
    void Start()
    {
        posicionInicial = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        if (!controlador_Partida.pausa)
        {
            ShakeMovimiento();

            corriendo = Input.GetKey(KeyCode.LeftShift) && (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D));
            caminando = !(Input.GetKey(KeyCode.LeftShift)) && (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D));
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


