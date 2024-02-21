using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class desactivarDaño : MonoBehaviour
{
    [Header("Animación")]
    Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void desactivarBoolDaño()
    {
        animator.SetBool("Golpeado", false);
    }
}
