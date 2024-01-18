using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscenaPartida : MonoBehaviour
{
    public void cambiarEscena()
    {
        SceneManager.LoadScene("Partida");
    }
}
