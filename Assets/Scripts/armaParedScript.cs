using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class armaParedScript : MonoBehaviour
{
    private ControladorUI controladorUI;
    private ControladorPartida controladorPartida;
    private Inventario inventario;
    private GameObject arma;
    private AudioSource audioSource;
    public AudioClip[] audiosCompra;
    public ArmaScript armaScript;
    public GameObject armaGameObject;
    private PlayerInput playerInput;

    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        controladorUI = GameObject.Find("ControladorPartida").GetComponent<ControladorUI>();
        controladorPartida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();
        arma = GameObject.Find("Arma");
        inventario = arma.GetComponent<Inventario>();
        playerInput = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInput>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            controladorUI.interaccionActivo(true);
            controladorUI.cambiarTxtInteraccion("Pulsa E para comprar " + armaScript.getArma().getNombre() + " [" + armaScript.getArma().int_precio + "]");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            controladorUI.interaccionActivo(false);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (playerInput.actions["Interactuar"].WasPressedThisFrame())
            {
                if (controladorPartida.int_puntos >= armaScript.getArma().int_precio)
                {
                    if (!(inventario.ObtenerEquipada().GetComponent<ArmaScript>().getArma().getNombre().Equals(armaScript.getArma().getNombre())))
                    {
                        if (!inventario.ObtenerNoEquipada().IsUnityNull())
                        {
                            if (!(inventario.ObtenerNoEquipada().GetComponent<ArmaScript>().getArma().getNombre().Equals(armaScript.getArma().getNombre())))
                            {
                                inventario.EquiparArma(armaGameObject);
                                controladorPartida.restarPuntos(armaScript.getArma().int_precio);
                                audioSource.clip = audiosCompra[0];
                                controladorUI.interaccionActivo(false);
                            }
                            else
                            {
                                audioSource.clip = audiosCompra[1];
                            }
                        }
                        else
                        {
                            inventario.EquiparArma(armaGameObject);
                            controladorPartida.restarPuntos(armaScript.getArma().int_precio);
                            audioSource.clip = audiosCompra[0];
                            controladorUI.interaccionActivo(false);
                        }
                    }
                    else
                    {
                        audioSource.clip = audiosCompra[1];
                    }
                }
                else
                {
                    audioSource.clip = audiosCompra[1];
                }
            }
        }
    }
}
