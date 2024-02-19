using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EfectoHoverTexto : MonoBehaviour
{
    private TextMeshProUGUI tmp;
    private Image slider;
    private bool esSlider;

    void Start()
    {
        if (this.gameObject.name.Contains("Slider"))
        {
            slider = GetComponentInChildren<Image>();
            esSlider = true;
        }
        else
        {
            tmp = GetComponent<TextMeshProUGUI>();
            esSlider = false;
        }
    }

    public void Hover()
    {
        if(!esSlider)
        {
            tmp.color = new Color(217 / 255f, 114 / 255f, 28 / 255f);
        }
        else
        {
            slider.color = new Color(217 / 255f, 114 / 255f, 28 / 255f);
        }
    }

    public void OutHover()
    {
        if (!esSlider)
        {
            tmp.color = new Color(217 / 255f, 207 / 255f, 204 / 255f);
        }
        else
        {
            slider.color = new Color(217 / 255f, 207 / 255f, 204 / 255f);
        }
    }
}
