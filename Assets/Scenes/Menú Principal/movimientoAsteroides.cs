using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movimientoAsteroides : MonoBehaviour
{
    public GameObject GO_punto1;
    public GameObject GO_punto2;
    private Vector3 punto1;
    private Vector3 punto2;

    // Start is called before the first frame update
    void Start()
    {
        punto1 = GO_punto1.transform.position;
        punto2 = GO_punto2.transform.position;
        this.transform.position = punto1;
        MoverObjeto(punto1, punto2, 60);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void MoverObjeto(Vector3 inicio, Vector3 fin, float tiempo)
    {
        StartCoroutine(MoverCoroutine(inicio, fin, tiempo));
    }

    IEnumerator MoverCoroutine(Vector3 inicio, Vector3 fin, float tiempo)
    {
        float tiempoPasado = 0f;

        while (tiempoPasado < tiempo)
        {
            transform.position = Vector3.Lerp(inicio, fin, tiempoPasado / tiempo);
            tiempoPasado += Time.deltaTime;
            yield return null;
        }

        transform.position = fin;
        MoverObjeto(punto1, punto2, 60);
    }

}
