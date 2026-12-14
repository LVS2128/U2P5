using Unity.VisualScripting;
using UnityEngine;

public class ComportamientoDiana : MonoBehaviour
{
    GameObject posInicial, diana;
    GameObject[] posicionesDiana;
    int posicionAnterior = 0;
    int posicionAleatoria;

    void Start()
    {
        posInicial = GameObject.Find("PosInicial");
        posicionesDiana = GameObject.FindGameObjectsWithTag("PosicionDiana");
        diana = GameObject.Find("Diana");
    }

    void OnCollisionEnter(Collision other) // other es lo que sea que choque
    {
        while (posicionAleatoria == posicionAnterior)
        {
            posicionAleatoria = Random.Range(0, posicionesDiana.Length);
        }
        
        posicionAnterior = posicionAleatoria;


        diana.transform.position = posicionesDiana[posicionAleatoria].transform.position;

        Destroy(other.gameObject);
    }
}
