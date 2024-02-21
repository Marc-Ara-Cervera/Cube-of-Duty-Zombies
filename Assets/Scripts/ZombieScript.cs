using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class ZombieScript : MonoBehaviour
{

    [Header("Scripts")]
    public NavMeshAgent nma;
    private ControladorPartida controlador_Partida;
    private ControladorJugador controlador_Jugador;
    private Animator animator;
    private BarreraScript script_barrera;

    [Header("Objetos")]
    private GameObject GO_jugador;
    public GameObject[] GO_potenciadores;
    public GameObject GO_posicionPotenciador;

    [Header("Audio")]
    private AudioSource AudioSource;
    public AudioClip[] AC_gruñidos;

    [Header("Variables")]
    private Transform transform_Jugador;
    private Transform transform_Barrera;
    private bool bool_perseguirJugador = true;
    private float float_daño;
    private float float_vida;
    public float float_tempAtaque = 5;
    private float float_GSpeed;
    private float float_GDaño;


    void Start()
    {
        animator = this.GetComponent<Animator>();
        GO_jugador = GameObject.Find("Jugador");
        AudioSource = this.GetComponentInChildren<AudioSource>();
        controlador_Jugador = GO_jugador.GetComponent<ControladorJugador>();
        controlador_Partida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();
        transform_Jugador = GO_jugador.transform;
        float_vida = controlador_Partida.getStatsZombies()[0];
        float_daño = controlador_Partida.getStatsZombies()[1];
        nma.speed = controlador_Partida.getStatsZombies()[2];
        InvokeRepeating("gruñir", 3, Random.Range(3f, 30f));

        if (float_GSpeed > 2)
        {
            animator.SetBool("Caminar", false);
            animator.SetBool("Correr", true);
            animator.Play("Correr");
        }
        else
        {
            animator.SetBool("Caminar", true);
            animator.SetBool("Correr", false);
            animator.Play("Caminar");
        }

        float_GSpeed = nma.speed;
        float_GDaño = float_daño;
    }

    // Update is called once per frame
    [System.Obsolete]
    void Update()
    {

        if (controlador_Partida.pausa || controlador_Partida.boolgameOver)
        {
            nma.speed = 0;
            float_daño = 0;
        }
        else
        {
            if (animator.GetCurrentAnimatorStateInfo(0).IsName("Atacar"))
            {
                nma.speed = 0;
            } 
            else if (animator.GetCurrentAnimatorStateInfo(0).IsName("Base"))
            {
                nma.speed = 0;
            }
            else
            {
                nma.speed = float_GSpeed;
            }

            float_daño = float_GDaño;
        }
        
        //Destruir el zombie cuando su vida llegue a 0
        if(float_vida <= 0)
        {
            if(Random.RandomRange(0, 100) <= 5)
            {
                Instantiate(GO_potenciadores[Random.RandomRange(0,GO_potenciadores.Length)], GO_posicionPotenciador.transform.position, Quaternion.identity);
            }
            controlador_Partida.sumarPuntos(100);
            controlador_Partida.zombiesActuales -= 1;
            controlador_Partida.int_killsTotales += 1;
            Destroy(gameObject);

        }
        else
        {
            if(!controlador_Partida.boolgameOver && bool_perseguirJugador)
            {
                //Perseguir al objetivo
                nma.destination = transform_Jugador.position;

            } else if (!controlador_Partida.boolgameOver && !bool_perseguirJugador)
            {
                nma.destination = transform_Barrera.position;
                if (script_barrera.bool_destruida)
                {
                    bool_perseguirJugador = true;
                }
            }
        }
    }

    private void gruñir()
    {
        AudioSource.clip = AC_gruñidos[Random.Range(0, AC_gruñidos.Length)];
        AudioSource.Play();
    }

    public void recibirDaño(float daño)
    {
        float_vida -= daño * controlador_Partida.mult_Daño;
    }

    internal void configurarBarrera(GameObject barrera)
    {
        script_barrera = barrera.GetComponent<BarreraScript>();
        if(barrera != null && !script_barrera.bool_destruida)
        {
            transform_Barrera = barrera.transform;
            bool_perseguirJugador = false;
        }
        else
        {
            bool_perseguirJugador = true;
        }
    }

    internal float getVelocidad()
    {
        return float_GSpeed;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //Temporizador de ataque
            if (float_tempAtaque > 0)
            {
                float_tempAtaque -= Time.deltaTime;
            }
            else
            {
                StartCoroutine(atacar(true));
                float_tempAtaque = 4;
            }
        }else if (other.CompareTag("Barrera") && !(script_barrera.IsUnityNull()))
        {
            //Temporizador de ataque
            if (float_tempAtaque > 0)
            {
                float_tempAtaque -= Time.deltaTime;
            }
            else
            {
                if (!script_barrera.bool_destruida)
                {
                    StartCoroutine(atacar(false));
                    float_tempAtaque = 4;
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Barrera"))
        {
            if (float_GSpeed > 2)
            {
                animator.SetBool("Caminar", false);
                animator.SetBool("Correr", true);
                animator.Play("Correr");
            }
            else
            {
                animator.SetBool("Caminar", true);
                animator.SetBool("Correr", false);
                animator.Play("Caminar");
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            animator.Play("Base");
            animator.SetBool("Caminar", false);
            animator.SetBool("Correr", false);
            float_tempAtaque = 1;
        }
    }

    IEnumerator atacar(bool jugador)
    {
        if (!controlador_Partida.boolgameOver)
        {
            animator.Play("Atacar");
            yield return new WaitForSeconds(0.45f);
            if (jugador)
            {
                controlador_Jugador.restarVida(float_daño);
            }
            else
            {
                script_barrera.restarVida(float_daño);
            }
        }

    }

}
