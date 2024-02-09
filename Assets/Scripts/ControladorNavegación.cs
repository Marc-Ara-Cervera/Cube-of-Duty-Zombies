using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControladorNavegación : MonoBehaviour
{
    public PlayerInput playerInput;

    public GameObject[] elementosMenu;
    private int seleccionMenu = 0;
    private float tempMenu = 0.2f;

    // Start is called before the first frame update
    void Start()
    {
        if (playerInput.currentControlScheme.Equals("Teclado y ratón"))
        {
            activarCursor(true);
        }

        elementosMenu[seleccionMenu].GetComponent<EfectoHoverTexto>().Hover();
    }

    // Update is called once per frame
    void Update()
    {
        if (tempMenu <= 0)
        {
            if (playerInput.actions["NavegaciónPausa"].ReadValue<float>() > 0)
            {
                elementosMenu[seleccionMenu].GetComponent<EfectoHoverTexto>().OutHover();
                seleccionMenu += 1;
                if (seleccionMenu > 2)
                {
                    seleccionMenu = 0;
                }
                elementosMenu[seleccionMenu].GetComponent<EfectoHoverTexto>().Hover();
                tempMenu = 0.2f;
            }
            else if (playerInput.actions["NavegaciónPausa"].ReadValue<float>() < 0)
            {
                elementosMenu[seleccionMenu].GetComponent<EfectoHoverTexto>().OutHover();
                seleccionMenu -= 1;
                if (seleccionMenu < 0)
                {
                    seleccionMenu = 2;
                }
                elementosMenu[seleccionMenu].GetComponent<EfectoHoverTexto>().Hover();
                tempMenu = 0.2f;
            }

            if (playerInput.actions["NavegaciónPausaID"].ReadValue<float>() > 0)
            {
                if (elementosMenu[seleccionMenu].gameObject.name.Equals("Slider"))
                {
                    elementosMenu[seleccionMenu].GetComponent<clickMenu>().cambiarValor(1);
                    tempMenu = 0.2f;
                }
            }
            else if (playerInput.actions["NavegaciónPausaID"].ReadValue<float>() < 0)
            {
                if (elementosMenu[seleccionMenu].gameObject.name.Equals("Slider"))
                {
                    elementosMenu[seleccionMenu].GetComponent<clickMenu>().cambiarValor(-1);
                    tempMenu = 0.2f;
                }
            }

        }
        else
        {
            tempMenu -= Time.deltaTime;
        }

        if (playerInput.actions["NavegaciónConfirmar"].WasPressedThisFrame())
        {
            elementosMenu[seleccionMenu].SendMessage("accionClick");
        }
    }

    internal void activarCursor(bool activo)
    {
        if (activo)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }
}
