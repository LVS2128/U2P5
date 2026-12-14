
using UnityEngine;

public class BotonBlanco : MonoBehaviour
{
    GameObject posInicial, posFinal, canion;
    float fuerza;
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

        float tamanio = Random.Range(.5f, 3f);
        bala.transform.localScale = Vector3.one * tamanio;

        Color[] coloresLista = {Color.red, Color.blue, Color.yellow, Color.black, Color.white};
        Color colorAleatorio = coloresLista[Random.Range(0, coloresLista.Length)];

        bala.GetComponent<Renderer>().material.color = colorAleatorio;

        fuerza = Random.Range(2f, 10f);

        Vector3 direccion = posFinal.transform.position - posInicial.transform.position;
        rb.AddForce(direccion * fuerza, ForceMode.Impulse);

        GameManager.IncNumeroBalas();
    }
}
