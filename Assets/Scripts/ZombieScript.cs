using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class ZombieScript : MonoBehaviour
{
    //public CharacterController zcc;
    public NavMeshAgent nma;
    private Transform transformJugador;
    private Transform transformBarrera;
    private GameObject jugador;
    private ControladorPartida controlador_Partida;
    private ControladorJugador controlador_Jugador;
    private float vida;
    public float tempAtaque = 6;
    public AudioClip[] gruñidos;
    private AudioSource AudioSource;
    private Animator animator;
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
        animator = this.GetComponent<Animator>();
        jugador = GameObject.Find("Jugador");
        AudioSource = this.GetComponentInChildren<AudioSource>();
        controlador_Jugador = jugador.GetComponent<ControladorJugador>();
        controlador_Partida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();
        transformJugador = jugador.transform;
        vida = controlador_Partida.getStatsZombies()[0];
        daño = controlador_Partida.getStatsZombies()[1];
        nma.speed = controlador_Partida.getStatsZombies()[2];
        InvokeRepeating("gruñir", 3, Random.Range(3f, 30f));

        if (GSpeed > 2)
        {
            animator.SetBool("Caminar", false);
            animator.SetBool("Correr", true);
        }
        else
        {
            animator.SetBool("Caminar", true);
            animator.SetBool("Correr", false);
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
                nma.speed = GSpeed;
            }

            daño = GDaño;
        }
        
        //Destruir el zombie cuando su vida llegue a 0
        if(vida <= 0)
        {
            if(Random.RandomRange(0, 100) <= 5)
            {
                Instantiate(potenciadores[Random.RandomRange(0,potenciadores.Length)], posicionPotenciador.transform.position, Quaternion.identity);
            }
            controlador_Partida.sumarPuntos(100);
            controlador_Partida.zombiesActuales -= 1;
            controlador_Partida.int_killsTotales += 1;
            Destroy(gameObject);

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
                    if(nma.speed > 2)
                    {
                        animator.SetBool("Caminar", false);
                        animator.SetBool("Correr", true);

                    }
                    else
                    {
                        animator.SetBool("Caminar", true);
                        animator.SetBool("Correr", false);
                    }
                    perseguirJugador = true;
                }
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
        return GSpeed;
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
                StartCoroutine(atacar(true));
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
                    StartCoroutine(atacar(false));
                    tempAtaque = 6;
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Barrera"))
        {
            if (GSpeed > 2)
            {
                animator.SetBool("Caminar", false);
                animator.SetBool("Correr", true);
            }
            else
            {
                animator.SetBool("Caminar", true);
                animator.SetBool("Correr", false);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            animator.Play("Base");
            tempAtaque = 3;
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
                controlador_Jugador.restarVida(daño);
            }
            else
            {
                script_barrera.restarVida(daño);
            }
        }

    }

}
