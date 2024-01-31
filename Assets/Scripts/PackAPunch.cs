using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PackAPunch : MonoBehaviour
{
    private ControladorPartida controlador_Partida;
    private Inventario inventario;
    private GameObject puerta;
    private AudioSource audioSource;
    private PlayerInput playerInput;
    public AudioClip[] audiosCompra;
    //0 terminado
    //1 denegado
    //2 mejorando
    //3 devolver

    public int coste;
    public string nombre;
    void Start()
    {
        inventario = GameObject.Find("Arma").GetComponent<Inventario>();
        controlador_Partida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();
        audioSource = GetComponent<AudioSource>();
        playerInput = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInput>();
    }

    void OnTriggerStay(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            int costeini = coste;
            bool comprado = false;
            if (!inventario.ObtenerArmaScript(inventario.ObtenerEquipada()).IsUnityNull())
            {
                if (inventario.ObtenerArmaScript(inventario.ObtenerEquipada()).getArma().getNivelArma() < 3 && !comprado)
                {
                    if (inventario.ObtenerArmaScript(inventario.ObtenerEquipada()).getArma().getNivelArma() == 2)
                    {
                        coste = 30000;
                    }

                    controlador_Partida.textoParaComprar(nombre, coste, false);
                    if (playerInput.actions["Interactuar"].WasPressedThisFrame())
                    {
                        if (inventario.ObtenerArmaScript(inventario.ObtenerEquipada()).getArma().getNivelArma() == 2)
                        {
                            coste = 30000;
                        }

                        if (controlador_Partida.int_puntos >= coste && coroutine_Comprar == null)
                        {
                            Debug.Log("Entra");
                            controlador_Partida.restarPuntos(coste);
                            coroutine_Comprar = StartCoroutine(Comprar());
                            comprado = true;

                        }
                        else
                        {
                            audioSource.clip = audiosCompra[1];
                            audioSource.Play();
                        }
                    }
                }
            }
            coste = costeini;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        controlador_Partida.textoParaComprarDesactivar();
    }

    Coroutine coroutine_Comprar = null;

    IEnumerator Comprar()
    {
        controlador_Partida.textoParaComprarDesactivar();

        GameObject armaEquipada = inventario.ObtenerEquipada();
        inventario.desactivarArma(armaEquipada);
        audioSource.clip = audiosCompra[2];
        audioSource.Play();
        yield return new WaitForSeconds(3);

        audioSource.clip = audiosCompra[0];
        audioSource.Play();
        yield return new WaitForSeconds(2);

        audioSource.clip = audiosCompra[3];
        audioSource.Play();
        inventario.ActivarArma(armaEquipada);
        inventario.ObtenerArmaScript(armaEquipada).getArma().mejorarArma();
        Debug.Log(inventario.ObtenerArmaScript(inventario.ObtenerEquipada()).getArma().getNivelArma());
        Debug.Log(inventario.ObtenerArmaScript(inventario.ObtenerEquipada()).getArma().getDaño());

        yield return new WaitForSeconds(1f);
        coroutine_Comprar = null;
    }
}