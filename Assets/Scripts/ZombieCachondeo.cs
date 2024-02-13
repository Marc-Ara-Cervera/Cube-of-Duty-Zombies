using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ZombieCachondeo : MonoBehaviour
{

    public Sprite[] imagenes;

    // Start is called before the first frame update
    void Start()
    {
        this.GetComponentInChildren<Image>().sprite = imagenes[Random.Range(0, imagenes.Length)];
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
