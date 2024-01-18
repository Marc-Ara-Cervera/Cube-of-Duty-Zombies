using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EfectoHover : MonoBehaviour
{
    private TextMeshProUGUI tmp;

    void Start()
    {
        Application.targetFrameRate = 60;
        Screen.SetResolution(1920, 1080, Screen.fullScreen);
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
