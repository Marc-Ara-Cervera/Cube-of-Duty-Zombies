
using System.Collections;
using UnityEngine;

public class ControladorJugador : MonoBehaviour
{
    [Header("Variables")]
    private float float_contcuración = 4;
    public float float_velocidadFinal;
    public float float_vida;
    public float float_multVelocidad = 1;
    public float float_multRecarga = 1;
    public int int_vidaInicial;
    public bool bool_ocupado = false;

    [Header("Scripts")]
    public GameObject GO_camara;
    public Movimiento movimiento;
    public ControladorPartida controlador_Partida;
    public ControladorUI controlador_UI;

    void Start()
    {
        int_vidaInicial = 100;
        float_vida = int_vidaInicial;
    }

    void Update()
    {
        float_velocidadFinal = movimiento.float_velocidad * float_multVelocidad;
        
        if (!controlador_Partida.pausa)
        {
            if (float_contcuración >= 5)
            {
                StartCoroutine(curarCoroutine());
            }
            else
            {
                float_contcuración += Time.deltaTime;
            }
        }
    }

    public void restarVida(float daño)
    {
        float_vida -= daño;
        controlador_UI.animacionGolpe(true);
        float_contcuración = 0;
        if (float_vida <= 0)
        {
            controlador_Partida.gameOver();
        }
        if (float_vida <= int_vidaInicial / 1.5)
        {
            controlador_UI.desactivarAnimacionCuracion();
            controlador_UI.activarAnimacionDaño();
        }
        if (float_vida <= int_vidaInicial / 3) 
        {
            controlador_UI.desactivarAnimacionDaño();
            controlador_UI.desactivarAnimacionCuracion();
            controlador_UI.desactivarAnimacionCuracion2();
            controlador_UI.activarAnimacionDaño2();
        }

    }

    IEnumerator curarCoroutine()
    {
        if(float_vida < int_vidaInicial)
        {
            float_vida += 10 * Time.deltaTime;
            if (float_vida < int_vidaInicial / 2)
            {
                controlador_UI.desactivarAnimacionDaño2();
                controlador_UI.activarAnimacionCuracion2();
            }
        }
        else
        {
            controlador_UI.desactivarAnimacionDaño();
            controlador_UI.activarAnimacionCuracion();
            yield return null;
        }
    }

}
