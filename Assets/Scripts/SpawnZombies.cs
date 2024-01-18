using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SpawnZombies : MonoBehaviour
{
    public GameObject zombie;
    public GameObject barrera;
    public zonaScript zona;
    private ControladorPartida controlador_Partida;
    private float tempSpawn = 4;

    void Start()
    {
        controlador_Partida = GameObject.Find("ControladorPartida").GetComponent<ControladorPartida>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!controlador_Partida.pausa)
        {
            if(tempSpawn > 0)
            {
                tempSpawn -= Time.deltaTime;
            }
            else
            {
                if (controlador_Partida.zombiesSpawneados < controlador_Partida.zombiesRonda)
                {
                    if (zona.jugadorDentro)
                    {
                        tempSpawn = Random.Range(2.5f, 7);
                        spawnear();
                    }
                }
            }
        }
    }

    void spawnear()
    {
        GameObject nuevoZombie = Instantiate(zombie, new Vector3(transform.position.x, transform.position.y + 2, transform.position.z), transform.rotation);
        if (!barrera.IsUnityNull())
        {
            ZombieScript scriptZombie = nuevoZombie.GetComponent<ZombieScript>();
            float distancia = Vector3.Distance(this.transform.position, barrera.transform.position);
            float tiempo = distancia / scriptZombie.getVelocidad();
            StartCoroutine(aparecerZombie(tiempo, scriptZombie, barrera));
        }
        controlador_Partida.zombiesActuales++;
        controlador_Partida.zombiesSpawneados++;

    }

    IEnumerator aparecerZombie(float tiempo, ZombieScript scriptZombie, GameObject barrera)
    {
        yield return new WaitForSeconds(tiempo);
        scriptZombie.configurarBarrera(barrera);
    }
}
