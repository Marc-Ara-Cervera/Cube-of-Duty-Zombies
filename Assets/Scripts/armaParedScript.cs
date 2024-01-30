using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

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

    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        controladorUI = GameObject.Find("ControladorPartida").GetComponent<ControladorUI>();
        controladorPartida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();
        arma = GameObject.Find("Arma");
        inventario = arma.GetComponent<Inventario>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            controladorUI.interaccionActivo(true);
            controladorUI.cambiarTxtInteraccion("Pulsa E para comprar " + armaScript.getArma().getNombre() + " [" + armaScript.getArma().precio + "]");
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
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (controladorPartida.int_puntos >= armaScript.getArma().precio)
                {
                    if (!(inventario.ObtenerEquipada().GetComponent<ArmaScript>().getArma().getNombre().Equals(armaScript.getArma().getNombre())))
                    {
                        if (!inventario.ObtenerNoEquipada().IsUnityNull())
                        {
                            if (!(inventario.ObtenerNoEquipada().GetComponent<ArmaScript>().getArma().getNombre().Equals(armaScript.getArma().getNombre())))
                            {
                                inventario.EquiparArma(armaGameObject);
                                controladorPartida.restarPuntos(armaScript.getArma().precio);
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
                            controladorPartida.restarPuntos(armaScript.getArma().precio);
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
