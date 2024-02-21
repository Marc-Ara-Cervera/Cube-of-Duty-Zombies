using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class zonaScript : MonoBehaviour
{
    public bool bool_jugadorDentro;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            bool_jugadorDentro = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            bool_jugadorDentro = false;
        }
    }
}
