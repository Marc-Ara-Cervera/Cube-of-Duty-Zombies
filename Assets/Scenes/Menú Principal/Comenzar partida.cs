using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Comenzarpartida : MonoBehaviour
{
    public Animator animator;
    public Animator animatorMusica;
    public Animator animatorAsteroides;

    public void Comenzar()
    {
        animator.SetTrigger("FadeIn");
        animatorMusica.SetTrigger("FadeInMusica");
        animatorAsteroides.SetTrigger("FadeInAsteroides");
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        StartCoroutine(CorComenzar(true));
    }

    public void ComenzarCachondeo()
    {
        animator.SetTrigger("FadeIn");
        animatorMusica.SetTrigger("FadeInMusica");
        animatorAsteroides.SetTrigger("FadeInAsteroides");
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        StartCoroutine(CorComenzar(false));
    }

    IEnumerator CorComenzar(bool normal)
    {
        yield return new WaitForSeconds(4);
        if (normal)
        {
            SceneManager.LoadScene("Partida");
        }
        else
        {
            SceneManager.LoadScene("Cachondeo");
        }
    }
}
