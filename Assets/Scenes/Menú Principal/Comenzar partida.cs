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
    }

    
}
