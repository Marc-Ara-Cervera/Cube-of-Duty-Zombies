using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class zonaScript : MonoBehaviour
{
    public bool jugadorDentro;

    // Start is called before the first frame update
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorDentro = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorDentro = false;
        }
    }
}
