using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class BarreraScript : MonoBehaviour
{
    private ControladorUI controladorUI;
    private ControladorPartida controladorPartida;
    private AudioSource audioSource;
    private BoxCollider boxCollider;
    public GameObject[] maderas;
    private bool reparable = true;
    public float vida;
    private float vidaPorMadera;
    public bool destruida = false;
    private PlayerInput playerInput;

    public AudioClip[] audiosRomper;
    public AudioClip audioReparación;
    //Hacer que las maderas se caigan 

    void Start()
    {

        controladorUI = GameObject.Find("ControladorPartida").GetComponent<ControladorUI>();
        controladorPartida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();
        audioSource = GetComponent<AudioSource>();
        boxCollider = GetComponent<BoxCollider>();
        vida = 200;
        maderas = getMaderas();
        vidaPorMadera = vida / maderas.Length;

        playerInput = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInput>();
    }

    private GameObject[] getMaderas()
    {
        List<GameObject> maderasL = new List<GameObject>();

        for (int i = 0; i < gameObject.transform.Find("BarrerasMadera").childCount; i++)
        {
            maderasL.Add(gameObject.transform.Find("BarrerasMadera").GetChild(i).gameObject);
        }

        return maderasL.ToArray();
    }

    public void restarVida(float daño)
    {
        int maderasAdesactivar;
        vida -= daño;
        audioSource.clip = audiosRomper[Random.Range(0, audiosRomper.Length)];
        audioSource.Play();
        maderasAdesactivar = (int)(maderas.Length - (vida / vidaPorMadera));
        for (int i = 0; i < maderasAdesactivar; i++)
        {
            maderas[i].SetActive(false);
        }

        if (vida <= 0)
        {
            destruida = true;
        }
    }

    public void reparar(float num)
    {
        audioSource.clip = audioReparación;
        audioSource.Play();
        if (vida + num > 200)
        {
            vida = 200;
        }
        else
        {
            vida += num;
        }

        if (vida > 0)
        {
            destruida = false;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && vida < 200)
        {
            controladorUI.textoReparar(true);
            if (playerInput.actions["Interactuar"].IsPressed() && reparable)
            {
                StartCoroutine(reparacion());
            }
            if (playerInput.actions["Interactuar"].WasReleasedThisFrame())
            {
                audioSource.Stop();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            controladorUI.textoReparar(false);
        }
    }

    IEnumerator reparacion()
    {
        int maderasAactivar;
        reparable = false;
        reparar(40);
        maderasAactivar = (int)(vida / vidaPorMadera);
        for (int i = 0; i < maderasAactivar; i++)
        {
            if (!maderas[i].active)
            {
                maderas[i].SetActive(true);
                maderas[i].GetComponent<MaderaScript>().colocarMadera();
                controladorPartida.sumarPuntos(10);

            } 
        }
        yield return new WaitForSeconds(3.3f);
        reparable = true;
        if(vida >= 200)
        {
            controladorUI.textoReparar(false);
        }
    }
}
