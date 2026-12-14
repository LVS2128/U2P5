using System;
using Unity.VisualScripting;
using UnityEngine;

public class Diana : MonoBehaviour
{
    int colisiones;
    GameObject diana;
    
    void Start()
    {
        colisiones = 0;
        diana = GameObject.Find("Diana");
    }

    void Update()
    {
        if (colisiones == 2)
        {
            transform.Rotate(0f, 0f, 50f * Time.deltaTime);
        }
    }

    void OnCollisionEnter(Collision other)
    {
        colisiones++;
        if (colisiones == 1)
        {
            diana.GetComponent<Renderer>().material.color = UnityEngine.Random.ColorHSV();
        }
        else if (colisiones == 3)
        {
            Destroy(diana);
        }

        Destroy(other.gameObject);
        GameManager.DecNumeroBalas();
    }
}
