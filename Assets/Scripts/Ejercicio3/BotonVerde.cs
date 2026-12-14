using UnityEngine;

public class BotonVerde : MonoBehaviour
{
    GameObject posInicial, posFinal, canion; // pos son 2 objetos vacios puestos a mano en el cañon ini, y en el aire fin
    float fuerza = 5f;
    Rigidbody rb;
    public GameObject prefabBala;
    int cerca = 10;

    void Start()
    {
        canion = GameObject.Find("Canion");
        posInicial = GameObject.Find("PosInicial");
        posFinal = GameObject.Find("PosFinal");
    }

    void Update()
    {
        if (rb != null && canion != null)
        {
            if (Vector3.Distance(canion.transform.position, rb.transform.position) < cerca)
            {
                canion.GetComponent<Renderer>().material.color = Color.red;
            }
            else
            {
                canion.GetComponent<Renderer>().material.color = Color.white;
            }
        }
    }

    void OnMouseDown()
    {
        GameObject bala = Instantiate(prefabBala, posInicial.transform.position, Quaternion.identity);
        rb = bala.GetComponent<Rigidbody>();

        bala.name = "Bala";

        Vector3 direccion = posFinal.transform.position - posInicial.transform.position;
        rb.AddForce(direccion * fuerza, ForceMode.Impulse);

        GameManager.IncNumeroBalas();
    }
}
