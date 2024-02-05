
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Video;

public class ControladorUI : MonoBehaviour
{
    public GameObject GO_botonVolverAlMenu;
    public GameObject GO_ImgDP;
    public GameObject GO_ImgIK;
    public GameObject GO_menuPausa;

    public TMP_Text txt_balas;
    public TMP_Text txt_GameOver;
    public TMP_Text txt_GameOverRondas;
    public TMP_Text txt_ronda;
    public TMP_Text txt_mira;
    public TMP_Text txt_puntos;
    public TMP_Text txt_interacción;

    public Animator animator_daño;
    public Animator animator_ronda;
    public Animator animator_golpe;

    public VideoPlayer efectoTP;

    public Image[] imagenesVentajas;

    public GameObject[] controlesMovil;

    public ControladorPartida controlador_Partida;
    public ControladorJugador controlador_Jugador;

    private PlayerInput playerInput;


    void Start()
    {
        activarCursor(false);

        txt_GameOver.enabled = false;
        txt_GameOverRondas.enabled = false;
        txt_interacción.enabled = false;
        GO_menuPausa.SetActive(false);
        GO_botonVolverAlMenu = GameObject.Find("Button");
        GO_botonVolverAlMenu.SetActive(false);
        GO_ImgDP.SetActive(false);
        GO_ImgIK.SetActive(false);
        playerInput = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInput>();

        QualitySettings.vSyncCount = 1;
        Application.targetFrameRate = 60;
        Screen.SetResolution(1920, 1080, Screen.fullScreen);
        Graphics.activeTier = UnityEngine.Rendering.GraphicsTier.Tier2;

        if (!Input.touchSupported)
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

        //if (GO_menuPausa.active)
        //{
        //    //try
        //    //{
        //    //    Vector2 cursorPosition = Input.mousePosition;
        //    //    if (playerInput.actions["Camara"].activeControl.ToString().Contains("Mouse"))
        //    //    {
        //    //        cursorPosition += playerInput.actions["Navegación"].ReadValue<Vector2>() * 1;
        //    //    }
        //    //    else
        //    //    {
        //    //        cursorPosition += playerInput.actions["Navegación"].ReadValue<Vector2>() * 12;
        //    //    }
        //    //    //Mouse.current.WarpCursorPosition(cursorPosition);
        //    //}
        //    //catch
        //    //{}

        //    //if (playerInput.actions["NavegaciónClick"].WasPressedThisFrame())
        //    //{

        //    //    SimulateMouseClick();
        //    //}

        //}

    }

    void SimulateMouseClick()
    {
        //// Get the current mouse position
        //Vector3 mousePosition = Input.mousePosition;

        //// Create a ray from the camera to the mouse position
        //Ray ray = Camera.main.ScreenPointToRay(mousePosition);

        //// Perform a raycast to check for objects at the mouse position
        //RaycastHit hit;
        //if (Physics.Raycast(ray, out hit, 999999, LayerMask.NameToLayer("UI")))
        //{
        //    Debug.Log(LayerMask.NameToLayer("UI"));
        //    // Check if the ray hits a collider
        //    if (hit.collider != null)
        //    {
        //        // Perform actions on the object that was clicked
        //        hit.collider.gameObject.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
        //        Debug.Log(hit.collider.gameObject.name);
        //    }
        //}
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
    }

    internal void balasActivo(bool activo)
    {
        txt_balas.enabled = activo;
    }

    internal void miraActivo(bool activo)
    {
        txt_mira.enabled = activo;
    }

    internal void volverAlMenuActivo(bool activo)
    {
        GO_botonVolverAlMenu.SetActive(activo);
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
}