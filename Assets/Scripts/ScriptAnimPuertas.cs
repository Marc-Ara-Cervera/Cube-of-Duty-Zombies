using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptAnimPuertas : MonoBehaviour
{
    private Animator animator;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void abrirPuerta()
    {
        animator.SetBool("PuertaAbierta", true);
    }

    public void PermanecerAbierta()
    {
        animator.SetBool("PermanecerAbierta", true);
    }
}
