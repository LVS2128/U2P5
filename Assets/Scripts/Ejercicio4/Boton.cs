using UnityEngine;

public class Boton : MonoBehaviour
{
    GameObject posInicial, cruceta; 
    float fuerza = 5f;
    Rigidbody rb;
    public GameObject prefabBala;

    void Start()
    {
        posInicial = GameObject.Find("PosInicial");
        cruceta = GameObject.Find("Cruceta");
    }

    void OnMouseDown()
    {
        GameObject bala = Instantiate(prefabBala, posInicial.transform.position, Quaternion.identity);
        rb = bala.GetComponent<Rigidbody>();

        bala.name = "Bala";

        Vector3 direccion = cruceta.transform.position - posInicial.transform.position;
        rb.AddForce(direccion * fuerza, ForceMode.Impulse);
    }
}

