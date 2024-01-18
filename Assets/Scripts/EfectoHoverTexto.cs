using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EfectoHoverTexto : MonoBehaviour
{
    private TextMeshProUGUI tmp;

    void Start()
    {
        tmp = GetComponent<TextMeshProUGUI>();
    }

    public void Hover()
    {
        tmp.color = new Color(217 / 255f, 114 / 255f, 28 / 255f);
    }

    public void OutHover()
    {
        if (Cursor.visible)
        {
            tmp.color = new Color(217 / 255f, 207 / 255f, 204 / 255f);
        }
    }
}
