using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaderaScript : MonoBehaviour
{
    private AudioSource audioSource;
    
    public AudioClip[] audiosColocar;
    public AudioClip audioFlotar;

    public bool reparada = true;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void romper()
    {
        reparada = false;
    }

    public string colocarMadera()
    {
        StartCoroutine(CorColocarMadera());
        return null;
    }

    IEnumerator CorColocarMadera()
    {
        audioSource.clip = audioFlotar;
        audioSource.volume = 0.4f;
        audioSource.Play();
        yield return new WaitForSeconds(1.8f);
        
        audioSource.Stop();
        audioSource.clip = audiosColocar[Random.Range(0, audiosColocar.Length)];
        audioSource.volume = 1;
        audioSource.Play();
        yield return new WaitForSeconds(1.5f);
    }
}
