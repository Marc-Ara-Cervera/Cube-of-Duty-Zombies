
using System.Collections;
using UnityEngine;

public class ControladorJugador : MonoBehaviour
{
    public float float_vida;
    public int int_vidaInicial;

    public float float_velocidadFinal;

    private float cont_curación = 4;

    public float mult_velocidad = 1;
    public float mult_recarga = 1;

    public GameObject GO_camara;
    public Movimiento movimiento;
    public ControladorPartida controlador_Partida;
    public ControladorUI controlador_UI;

    public bool ocupado = false;

    void Start()
    {
        int_vidaInicial = 100;
        float_vida = int_vidaInicial;
    }

    void Update()
    {
        float_velocidadFinal = movimiento.velocidad * mult_velocidad;
        
        if (!controlador_Partida.pausa)
        {
            if (cont_curación >= 6)
            {
                StartCoroutine(curarCoroutine());
            }
            else
            {
                cont_curación += Time.deltaTime;
            }
        }
    }

    public void restarVida(float daño)
    {
        float_vida -= daño;
        controlador_UI.animacionGolpe(true);
        cont_curación = 0;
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
