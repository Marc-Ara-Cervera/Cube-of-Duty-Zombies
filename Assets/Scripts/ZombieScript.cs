using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class ZombieScript : MonoBehaviour
{
    //public CharacterController zcc;
    public NavMeshAgent nma;
    public Transform transformJugador;
    private Transform transformBarrera;
    public GameObject jugador;
    public ControladorPartida controlador_Partida;
    public ControladorJugador controlador_Jugador;
    public Arma arma;
    private Vector3 v_vertical;
    private float vida;
    private float tempAtaque = 2;
    public AudioClip[] gruñidos;
    public AudioSource AudioSource;
    private float daño;
    public GameObject[] potenciadores;
    public GameObject posicionPotenciador;
    
    private BarreraScript script_barrera;
    private bool perseguirJugador = true;

    private float GSpeed;
    private float GDaño;

    // Start is called before the first frame update
    void Start()
    {
        jugador = GameObject.Find("Jugador");
        controlador_Jugador = jugador.GetComponent<ControladorJugador>();
        controlador_Partida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();
        transformJugador = jugador.transform;
        vida = controlador_Partida.getVidaZombies();
        daño = 15;
        nma.speed = 1;
        InvokeRepeating("gruñir", 3, Random.Range(3f, 30f));

        if (controlador_Partida.ronda >= 1 && controlador_Partida.ronda < 3)
        {
            nma.speed = Random.Range(0.8f, 1);
            daño = Random.Range(13, 15);
        }
        else if (controlador_Partida.ronda >= 3 && controlador_Partida.ronda < 6)
        {
            nma.speed = Random.Range(1.5f, 2);
            daño = Random.Range(14, 17);
        }
        else if (controlador_Partida.ronda >= 6 && controlador_Partida.ronda < 9)
        {
            nma.speed = Random.Range(2.2f, 3);
            daño = Random.Range(20, 26);
        }
        else if (controlador_Partida.ronda >= 9 && controlador_Partida.ronda < 12)
        {
            nma.speed = Random.Range(3.2f, 4.2f);
            daño = Random.Range(25, 35);
        }
        else if (controlador_Partida.ronda >= 12 && controlador_Partida.ronda < 16)
        {
            nma.speed = Random.Range(3.8f, 5);
            daño = Random.Range(30, 40);
        }
        else if (controlador_Partida.ronda >= 16 && controlador_Partida.ronda < 24)
        {
            nma.speed = Random.Range(4, 6);
            daño = Random.Range(38, 50);
        }
        else
        {
            nma.speed = Random.Range(5, 9);
            daño = Random.Range(45, 55);
        }

        GSpeed = nma.speed;
        GDaño = daño;
    }

    // Update is called once per frame
    [System.Obsolete]
    void Update()
    {

        if (controlador_Partida.pausa || controlador_Partida.boolgameOver)
        {
            nma.speed = 0;
            daño = 0;
        }
        else
        {
            nma.speed = GSpeed;
            daño = GDaño;
        }
        //else
        //{
        //    //Aumentar la velocidad conforme a la ronda
        //    if (controlador_Partida.ronda >= 1 && controlador_Partida.ronda < 3)
        //    {
        //        nma.speed = Random.Range(0.8f, 1);
        //        daño = Random.Range(13, 15);
        //    } 
        //    else if (controlador_Partida.ronda >= 3 && controlador_Partida.ronda < 6)
        //    {
        //        nma.speed = Random.Range(1.5f, 2);
        //        daño = Random.Range(14, 17);
        //    }
        //    else if (controlador_Partida.ronda >= 6 && controlador_Partida.ronda < 9)
        //    {
        //        nma.speed = Random.Range(2.2f, 3);
        //        daño = Random.Range(20, 26);
        //    }
        //    else if (controlador_Partida.ronda >= 9 && controlador_Partida.ronda < 12)
        //    {
        //        nma.speed = Random.Range(3.2f, 4.2f);
        //        daño = Random.Range(25, 35);
        //    }
        //    else if (controlador_Partida.ronda >= 12 && controlador_Partida.ronda < 16)
        //    {
        //        nma.speed = Random.Range(3.8f, 5);
        //        daño = Random.Range(30, 40);
        //    }
        //    else if (controlador_Partida.ronda >= 16 && controlador_Partida.ronda < 24)
        //    {
        //        nma.speed = Random.Range(4, 6);
        //        daño = Random.Range(38, 50);
        //    }
        //    else
        //    {
        //        nma.speed = Random.Range(5, 9);
        //        daño = Random.Range(45, 55);
        //    }
        //}
        

        //Destruir el zombie cuando su vida llegue a 0
        if(vida <= 0)
        {
            if(Random.RandomRange(0, 100) <= 5)
            {
                Instantiate(potenciadores[Random.RandomRange(0,potenciadores.Length)], posicionPotenciador.transform.position, Quaternion.identity);
            }
            Destroy(gameObject);
            controlador_Partida.sumarPuntos(100);
            controlador_Partida.zombiesActuales -= 1;

        }
        else
        {
            if(!controlador_Partida.boolgameOver && perseguirJugador)
            {
                //Perseguir al objetivo
                nma.destination = transformJugador.position;

            } else if (!controlador_Partida.boolgameOver && !perseguirJugador)
            {
                nma.destination = transformBarrera.position;
                if (script_barrera.destruida)
                {
                    perseguirJugador = true;
                }
            }
            else
            {

            }
            
        }

    }

    private void gruñir()
    {
        AudioSource.clip = gruñidos[Random.Range(0, gruñidos.Length)];
        AudioSource.Play();
    }

    public void recibirDaño(float daño)
    {
        vida -= daño * controlador_Partida.mult_Daño;
    }

    internal void configurarBarrera(GameObject barrera)
    {
        script_barrera = barrera.GetComponent<BarreraScript>();
        if(barrera != null && !script_barrera.destruida)
        {
            transformBarrera = barrera.transform;
            perseguirJugador = false;
        }
        else
        {
            perseguirJugador = true;
        }
    }

    internal float getVelocidad()
    {
        return nma.speed;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //Temporizador de ataque
            if (tempAtaque > 0)
            {
                tempAtaque -= Time.deltaTime;
            }
            else
            {
                controlador_Jugador.restarVida(daño);
                tempAtaque = 6;
            }
        }else if (other.CompareTag("Barrera") && !(script_barrera.IsUnityNull()))
        {
            //Temporizador de ataque
            if (tempAtaque > 0)
            {
                tempAtaque -= Time.deltaTime;
            }
            else
            {
                if (!script_barrera.destruida)
                {
                    script_barrera.restarVida(daño);
                    tempAtaque = 6;
                }
            }
        }
    }

}
