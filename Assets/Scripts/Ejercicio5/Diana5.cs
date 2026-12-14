using Unity.VisualScripting;
using UnityEngine;

public class Diana5 : MonoBehaviour
{
    GameObject diana; 
    GameObject[] posicionesDiana;
    int posicionAnterior = 0;
    int posicionAleatoria;

    void Start()
    {
        posicionesDiana = GameObject.FindGameObjectsWithTag("PosicionDiana");
        diana = GameObject.Find("Diana");
    }

    void OnCollisionEnter(Collision other)
    {
        while (posicionAleatoria == posicionAnterior)
        {
            posicionAleatoria = Random.Range(0, posicionesDiana.Length);
        }
        
        posicionAnterior = posicionAleatoria;

        diana.transform.position = posicionesDiana[posicionAleatoria].transform.position;

        Destroy(other.gameObject);
        UI.IncNumAciertos(); //UI
    }
}
