using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EfectoHoverTexto : MonoBehaviour
{
    private TextMeshProUGUI TMP_UI;
    private Image img_slider;

    [Header("Variables")]
    private bool bool_esSlider;

    void Start()
    {
        if (this.gameObject.name.Contains("Slider"))
        {
            img_slider = GetComponentInChildren<Image>();
            bool_esSlider = true;
        }
        else
        {
            TMP_UI = GetComponent<TextMeshProUGUI>();
            bool_esSlider = false;
        }
    }

    public void Hover()
    {
        if(!bool_esSlider)
        {
            TMP_UI.color = new Color(217 / 255f, 114 / 255f, 28 / 255f);
        }
        else
        {
            img_slider.color = new Color(217 / 255f, 114 / 255f, 28 / 255f);
        }
    }

    public void OutHover()
    {
        if (!bool_esSlider)
        {
            TMP_UI.color = new Color(217 / 255f, 207 / 255f, 204 / 255f);
        }
        else
        {
            img_slider.color = new Color(217 / 255f, 207 / 255f, 204 / 255f);
        }
    }
}
