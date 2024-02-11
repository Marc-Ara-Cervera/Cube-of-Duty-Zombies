
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

public class ControladorUI : MonoBehaviour
{
    public GameObject GO_ImgDP;
    public GameObject GO_ImgIK;
    public GameObject GO_menuPausa;
    public GameObject GO_rojoSangre;
    public GameObject GO_imagenFinalGameOver;

    public TMP_Text txt_balas;
    public TMP_Text txt_GameOver;
    public TMP_Text txt_GameOverRondas;
    public TMP_Text txt_ronda;
    public TMP_Text txt_mira;
    public TMP_Text txt_puntos;
    public TMP_Text txt_interacción;
    public TMP_Text txt_puntosFinal;
    public TMP_Text txt_killsFinal;
    public TMP_Text txt_rondasFinal;

    public Animator animator_daño;
    public Animator animator_ronda;
    public Animator animator_golpe;
    public Animator animator_camaras;
    public Animator animator_negro;

    public VideoPlayer efectoTP;

    public Image[] imagenesVentajas;

    public GameObject[] controlesMovil;

    public ControladorPartida controlador_Partida;
    public ControladorJugador controlador_Jugador;

    private PlayerInput playerInput;

    public GameObject[] elementosMenu;
    private int seleccionMenu = 0;
    private float tempMenu = 0.2f;


    void Start()
    {
        activarCursor(false);

        txt_GameOver.enabled = false;
        txt_GameOverRondas.enabled = false;
        txt_interacción.enabled = false;
        GO_menuPausa.SetActive(false);
        GO_ImgDP.SetActive(false);
        GO_ImgIK.SetActive(false);
        playerInput = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInput>();

        elementosMenu[seleccionMenu].GetComponent<EfectoHoverTexto>().Hover();

        QualitySettings.vSyncCount = 1;
        Application.targetFrameRate = 60;
        Screen.SetResolution(1920, 1080, Screen.fullScreen);
        Graphics.activeTier = UnityEngine.Rendering.GraphicsTier.Tier2;

        if (!playerInput.currentControlScheme.Equals("Táctil"))
        {
            foreach (GameObject control in controlesMovil)
            {
                control.SetActive(false);
            }
        }

    }

    void Update()
    {
        txt_puntos.text = controlador_Partida.getPuntos() + "";

        if (controlador_Partida.pausa) 
        {
            if (playerInput.currentControlScheme.Equals("Teclado y ratón"))
            {
                activarCursor(true);
            }

            if(tempMenu <= 0)
            {
                if (playerInput.actions["NavegaciónPausa"].ReadValue<float>() > 0)
                {
                    elementosMenu[seleccionMenu].GetComponent<EfectoHoverTexto>().OutHover();
                    seleccionMenu += 1;
                    if(seleccionMenu > 3)
                    {
                        seleccionMenu = 0;
                    }
                    elementosMenu[seleccionMenu].GetComponent<EfectoHoverTexto>().Hover();
                    tempMenu = 0.2f;
                } 
                else if (playerInput.actions["NavegaciónPausa"].ReadValue<float>() < 0)
                {
                    elementosMenu[seleccionMenu].GetComponent<EfectoHoverTexto>().OutHover();
                    seleccionMenu -= 1;
                    if (seleccionMenu < 0)
                    {
                        seleccionMenu = 3;
                    }
                    elementosMenu[seleccionMenu].GetComponent<EfectoHoverTexto>().Hover();
                    tempMenu = 0.2f;
                }

                if (playerInput.actions["NavegaciónPausaID"].ReadValue<float>() > 0)
                {
                    if (elementosMenu[seleccionMenu].gameObject.name.Equals("Slider"))
                    {
                        elementosMenu[seleccionMenu].GetComponent<clickMenu>().cambiarValor(1);
                        tempMenu = 0.2f;
                    }
                }
                else if (playerInput.actions["NavegaciónPausaID"].ReadValue<float>() < 0)
                {
                    if (elementosMenu[seleccionMenu].gameObject.name.Equals("Slider"))
                    {
                        elementosMenu[seleccionMenu].GetComponent<clickMenu>().cambiarValor(-1);
                        tempMenu = 0.2f;
                    }
                }

            }
            else
            {
                tempMenu -= Time.deltaTime;
            }

            if (playerInput.actions["NavegaciónConfirmar"].WasPressedThisFrame())
            {
                elementosMenu[seleccionMenu].SendMessage("accionClick");
            }
        }

    }

    internal void menuActivo(bool activo)
    {
        GO_menuPausa.SetActive(activo);
    }

    internal void gameOverActivo(bool activo)
    {
        txt_GameOver.enabled = activo;
        txt_GameOverRondas.enabled = activo;
        txt_GameOverRondas.text = "has sobrevivido " + controlador_Partida.ronda + " rondas";
        txt_killsFinal.enabled = activo;
        txt_puntosFinal.enabled = activo;
        txt_rondasFinal.enabled = activo;
        txt_killsFinal.text = controlador_Partida.int_killsTotales + "";
        txt_puntosFinal.text = controlador_Partida.int_puntosTotales + "";
        txt_rondasFinal.text = controlador_Partida.ronda + "";
        GO_imagenFinalGameOver.SetActive(activo);
    }

    internal void balasActivo(bool activo)
    {
        txt_balas.enabled = activo;
    }

    internal void miraActivo(bool activo)
    {
        txt_mira.enabled = activo;
    }

    internal void activarCursor(bool activo)
    {
        if (activo)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }

    public void activarUIPartida(bool activar)
    {
        txt_balas.enabled = activar;
        txt_mira.enabled = activar;
        txt_ronda.enabled = activar;
        txt_puntos.enabled = activar;
    }

    internal void textoReparar(bool activar)
    {
        if (activar)
        {
            cambiarTxtInteraccion("Mantén E para reparar la barrera");
            interaccionActivo(true);
        }
        else
        {
            interaccionActivo(false);
        }

    }

    internal void textoElectricidad(bool activar)
    {
        if (activar)
        {
            cambiarTxtInteraccion("Pulsa E para activar la electricidad");
            interaccionActivo(true);
        }
        else
        {
            interaccionActivo(false);
        }
    }

    internal void cambiarRonda(int ronda)
    {
        txt_ronda.text = ronda + "";
    }

    internal void cambiarTxtBalas(int balas, int cargadores)
    {
        txt_balas.text = balas + "/" + cargadores;
    }

    internal void cambiarTxtInteraccion(string texto)
    {
        if(texto.Contains(" E ")){
            if (playerInput.currentControlScheme.Equals("Mando"))
            {
                string parte1 = texto.Substring(0, texto.IndexOf(" "));
                string parte2 = texto.Substring(texto.IndexOf(" ") + 2);
                texto = parte1 + " A" + parte2;
            }
            else if (playerInput.currentControlScheme.Equals("Táctil"))
            {
                string parte1 = texto.Substring(0, texto.IndexOf(" "));
                string parte2 = texto.Substring(texto.IndexOf(" ") + 2);
                texto = parte1 + " LA PANTALLA" + parte2;
            }
        }

        txt_interacción.text = texto;
    }

    internal void interaccionActivo(bool activo)
    {
        txt_interacción.enabled = activo;
    }

    internal void activarAnimacionDaño()
    {
        animator_daño.SetBool("Daño", true);
    }

    internal void desactivarAnimacionDaño()
    {
        animator_daño.SetBool("Daño", false);
    }

    internal void activarAnimacionCuracion()
    {
        animator_daño.SetBool("Curación", true);
    }

    internal void desactivarAnimacionCuracion()
    {
        animator_daño.SetBool("Curación", false);
    }

    internal void activarAnimacionDaño2()
    {
        animator_daño.SetBool("Daño2", true);
    }

    internal void desactivarAnimacionDaño2()
    {
        animator_daño.SetBool("Daño2", false);
    }

    internal void activarAnimacionCuracion2()
    {
        animator_daño.SetBool("Curación2", true);
    }

    internal void desactivarAnimacionCuracion2()
    {
        animator_daño.SetBool("Curación2", false);
    }

    internal void ImgDPActivo(bool activo)
    {
        GO_ImgDP.SetActive(activo);
    }

    internal void ImgIKActivo(bool activo)
    {
        GO_ImgIK.SetActive(activo);
    }

    internal void animacionCambioRonda(bool v)
    {
        animator_ronda.SetBool("CambiarRonda", v);
    }

    internal void animacionGolpe(bool v)
    {
        animator_golpe.SetBool("Golpeado", v);
    }

    internal void activarVentaja(Sprite imagenVentaja)
    {
        for (int i = 0; i < imagenesVentajas.Length; i++)
        {
            if (!imagenesVentajas[i].IsActive())
            {
                imagenesVentajas[i].enabled = true;
                imagenesVentajas[i].sprite = imagenVentaja;
                break;
            }
        }
    }

    internal void textoTeletransporte(bool activar)
    {
        if (activar)
        {
            cambiarTxtInteraccion("Pulsa E para usar el teletransportador");
            interaccionActivo(true);
        }
        else
        {
            interaccionActivo(false);
        }
    }

    internal void activarEfectoTP(bool v)
    {
        efectoTP.enabled = v;
    }

    internal IEnumerator animacionGameOver()
    {
        gameOverActivo(true);
        activarUIPartida(false);
        activarCursor(false);
        GO_rojoSangre.SetActive(false);
        animator_camaras.Play("Cámaras_final");
        yield return new WaitForSeconds(14);
        animator_negro.Play("FadeInFinal");
        yield return new WaitForSeconds(7);
        SceneManager.LoadScene("MenuPrincipal");
    }
}