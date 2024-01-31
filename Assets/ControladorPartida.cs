using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;
using Unity.VisualScripting;
using UnityEngine.InputSystem;

public class ControladorPartida : MonoBehaviour
{
    //Objetos
    public GameObject jugador;
    public GameObject camara;
    public GameObject GO_Arma;
    private GameObject[] GO_cajasM;

    public DoubleTap dtScript;
    private Inventario inventario;

    private Arma arma;
    private ArmaScript armaScript;
    
    private AudioSource AS_GameOver;
    private AudioSource AS_FinPotenciador;
    private AudioSource AS_InicioRonda;

    public ControladorJugador controlador_Jugador;
    public ControladorUI controlador_UI;


    public int ronda = 1;
    public int zombiesRonda = 5;
    public int zombiesSpawneados = 0;
    public int zombiesActuales = 0;
    public bool boolgameOver;
    public bool jugadorDisponible = true;
    public bool pausa = false;
    public int int_puntos = 0;

    private int vidaZombie = 20;
    private bool vidaSumadaEstaRonda = false;
    private bool corPasarRondaIniciada = false;
    private PlayerInput playerInput;
     
    private int mult_Puntuacion = 1;
    public int mult_Daño = 1;
    public bool electricidadActivada = false;

    void Start()
    {
        inventario = GO_Arma.GetComponent<Inventario>();
        AS_FinPotenciador = GameObject.Find("AS_FinPotenciador").GetComponent<AudioSource>();
        AS_GameOver = GameObject.Find("AS_GameOver").GetComponent <AudioSource>();
        AS_InicioRonda = GameObject.Find("AS_Inicio").GetComponent<AudioSource>();
        int_puntos = 500;
        GO_cajasM = GameObject.FindGameObjectsWithTag("Caja misteriosa");

        //Decidir caja
        activarCajaAleatoria(null);
        inventario.ObtenerEquipada().GetComponent<ArmaScript>().getArma().setEquipada(true);

        playerInput = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInput>();
    }

    public void activarCajaAleatoria(int? numCaja)
    {
        int numAleatorio = Random.Range(0, GO_cajasM.Length);
        if (!numCaja.IsUnityNull())
        {
            while (numAleatorio == numCaja)
            {
                numAleatorio = Random.Range(0, GO_cajasM.Length);
            }
        }
        
        for (int i = 0; i < GO_cajasM.Length; i++)
        {
            if(i == numAleatorio)
            {
                GO_cajasM[i].GetComponent<HitBoxCaja>().cajaActivada(true);
            }
            else
            {
                GO_cajasM[i].GetComponent<HitBoxCaja>().cajaActivada(false);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!corPasarRondaIniciada && (zombiesActuales == 0 && zombiesSpawneados == zombiesRonda))
        {
            StartCoroutine(corPasarRonda());
            corPasarRondaIniciada = true;
        }

        if (!boolgameOver)
        {
            if (playerInput.actions["Pausar"].WasPressedThisFrame())
            {
                ActPausa();
            }
        }
    }

    //Partida
    public void ActPausa()
    {
        if (pausa)
        {
            pausa = false;
            jugadorDisponible = true;
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
            controlador_UI.menuActivo(false);
            controlador_UI.activarUIPartida(true);
        }
        else
        {
            pausa = true;
            jugadorDisponible = false;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            controlador_UI.menuActivo(true);
            controlador_UI.activarUIPartida(false);

        };
    }

    //Partida
    public void reiniciarPartida()
    {
        SceneManager.LoadScene("Partida");
    }

    public void gameOver()
    {
        if(pausa == true)
        {
            ActPausa();
        }
        if (!AS_GameOver.isPlaying)
        {
            AS_GameOver.Play();
        }
        boolgameOver = true;
        GO_Arma.SetActive(false);
        controlador_UI.gameOverActivo(true);
        controlador_UI.activarUIPartida(false);
        controlador_UI.activarCursor(true);
        controlador_UI.volverAlMenuActivo(true);
    }

    IEnumerator corPasarRonda()
    {
        controlador_UI.animacionCambioRonda(true);
        yield return new WaitForSeconds(8);
        AS_InicioRonda.Play();
        yield return new WaitForSeconds(4);
        pasarRonda();
        controlador_UI.animacionCambioRonda(false);
        corPasarRondaIniciada = false;
    }

    //Partida
    public void pasarRonda()
    {
        zombiesRonda += 3;
        ronda += 1;
        zombiesSpawneados = 0;
        zombiesActuales = 0;
        vidaSumadaEstaRonda = false;
        controlador_UI.cambiarRonda(ronda);
    }

    //Partida
    internal void sumarPuntos(int puntos)
    {
        this.int_puntos += puntos * mult_Puntuacion;
    }

    //Partida
    internal void restarPuntos(int puntos)
    {
        this.int_puntos -= puntos;
    }

    internal void textoParaComprar(string nombre, int puntos, bool puerta)
    {
        if (puerta)
        {
            controlador_UI.cambiarTxtInteraccion("Pulsa E para abrir la puerta [" + puntos + "]");
            controlador_UI.interaccionActivo(true);
        }
        else
        {
            controlador_UI.cambiarTxtInteraccion("Pulsa E para comprar " + nombre + " [" + puntos + "]");
            controlador_UI.interaccionActivo(true);
        }

    }

    internal void textoParaComprarDesactivar()
    {
        controlador_UI.interaccionActivo(false);
    }
    

    //Zombies
    internal int getVidaZombies()
    {
        if (!vidaSumadaEstaRonda)
        {
            if (ronda%2 == 0)
            {
                //Es par
                vidaZombie += 6;
            }
            else
            {
                //No es par
                vidaZombie += 0;
            }
            vidaSumadaEstaRonda = true;
            
        }
        return vidaZombie;
    }



    //Partida
    internal void nuclear()
    {
        GameObject[] zombiesEnElMomento = GameObject.FindGameObjectsWithTag("Zombie");
        int cont = zombiesEnElMomento.Length - 1;
        while (cont >= 0)
        {
            Destroy(zombiesEnElMomento[cont]);
            zombiesActuales--;
            cont--;
            sumarPuntos(25);
        }
        
    }

    Coroutine crr_DP;

    public void EmpezarCorrutinaDP()
    {
        if (crr_DP != null)
            StopCoroutine(doblePuntuacion());
        StartCoroutine(doblePuntuacion());
    }

    Coroutine crr_IK;

    public void EmpezarCorrutinaIK()
    {
        if(crr_IK != null)
            StopCoroutine(crr_IK);
        crr_IK = StartCoroutine(BajaInstantanea());
    }

    //Partida
    IEnumerator doblePuntuacion()
    {
        controlador_UI.ImgDPActivo(true);
        mult_Puntuacion = 2;
        yield return new WaitForSeconds(30f);
        controlador_UI.ImgDPActivo(false);
        mult_Puntuacion = 1;
        AS_FinPotenciador.Play();
        yield return null;
    }

    //Partida
    IEnumerator BajaInstantanea()
    {
        controlador_UI.ImgIKActivo(true);
        mult_Daño = 1000;
        Debug.Log("Esperar");
        yield return new WaitForSeconds(30f);
        Debug.Log("Fin de espera");
        controlador_UI.ImgIKActivo(false);
        if (dtScript.comprado)
        {
            mult_Daño = 2;
        }
        else
        {
            mult_Daño = 1;
        }
        
        AS_FinPotenciador.Play();
        yield return null;
    }

    internal void municionMaxima()
    {
        resetArma();
        arma.municionMaxima();
    }

    internal int getPuntos()
    {
        return int_puntos;
    }

    private void resetArma()
    {
        armaScript = GO_Arma.GetComponentInChildren<ArmaScript>();
        arma = armaScript.getArma();
    }

    internal void activarVentaja(Sprite imagenVentaja)
    {
        controlador_UI.activarVentaja(imagenVentaja);
    }

    internal int getNumCaja(GameObject caja)
    {
        for (int i = 0; i < GO_cajasM.Length - 1; i++)
        {
            if (caja == GO_cajasM[i])
            {
                return i;
            }

        }

        return -1;
    }
}
