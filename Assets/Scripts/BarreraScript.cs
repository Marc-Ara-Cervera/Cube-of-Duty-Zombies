using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class BarreraScript : MonoBehaviour
{
    [Header("Scripts")]
    private ControladorUI controladorUI;
    private ControladorPartida controladorPartida;
    private PlayerInput playerInput;

    [Header("Objetos")]
    public GameObject[] GO_maderas;

    [Header("Variables")]
    private bool bool_reparable = true;
    public bool bool_destruida = false;
    public float float_vida;
    private float float_vidaPorMadera;

    [Header("Audio")]
    private AudioSource audioSource;
    public AudioClip[] audiosRomper;
    public AudioClip audioReparación;
    //Hacer que las maderas se caigan 

    void Start()
    {
        controladorUI = GameObject.Find("ControladorPartida").GetComponent<ControladorUI>();
        controladorPartida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();
        audioSource = GetComponent<AudioSource>();
        float_vida = 200;
        GO_maderas = getMaderas();
        float_vidaPorMadera = float_vida / GO_maderas.Length;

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
        float_vida -= daño;
        audioSource.clip = audiosRomper[Random.Range(0, audiosRomper.Length)];
        audioSource.Play();
        maderasAdesactivar = (int)(GO_maderas.Length - (float_vida / float_vidaPorMadera));
        for (int i = 0; i < maderasAdesactivar; i++)
        {
            GO_maderas[i].SetActive(false);
        }

        if (float_vida <= 0)
        {
            bool_destruida = true;
        }
    }

    public void reparar(float num)
    {
        audioSource.clip = audioReparación;
        audioSource.Play();
        if (float_vida + num > 200)
        {
            float_vida = 200;
        }
        else
        {
            float_vida += num;
        }

        if (float_vida > 0)
        {
            bool_destruida = false;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && float_vida < 200)
        {
            controladorUI.textoReparar(true);
            if (playerInput.actions["Interactuar"].IsPressed() && bool_reparable)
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
        bool_reparable = false;
        reparar(40);
        maderasAactivar = (int)(float_vida / float_vidaPorMadera);
        for (int i = 0; i < maderasAactivar; i++)
        {
            if (!GO_maderas[i].active)
            {
                GO_maderas[i].SetActive(true);
                GO_maderas[i].GetComponent<MaderaScript>().colocarMadera();
                controladorPartida.sumarPuntos(10);

            } 
        }
        yield return new WaitForSeconds(3.3f);
        bool_reparable = true;
        if(float_vida >= 200)
        {
            controladorUI.textoReparar(false);
        }
    }
}
