using UnityEngine;
using UnityEngine.EventSystems;

public class BotonPotencia : MonoBehaviour
{
    GameObject posInicial, cruceta; 
    Rigidbody rb;
    public GameObject prefabBala;
    static public float numPotencia;
    bool botonPulsado = false;

    void Start()
    {
        posInicial = GameObject.Find("PosInicial");
        cruceta = GameObject.Find("Cruceta");
    }

    public void OnMouseDown() //potencia
    {
        Empezar();
    }

    public void Empezar()
    {
        numPotencia = 0; //reiniciar en nueva bala
        botonPulsado = true;
    }

    void Update()
    {
        if (botonPulsado)
        {
            numPotencia += 1 + Time.deltaTime; // * es muy lento
        }

        if (numPotencia > 100) 
        {
            numPotencia = 100;
        }
        UI.NumPotencia();
    }

    void OnMouseUp() //disparo movido aqui
    {
        Disparar();
    }

    public void Disparar()
    {
        botonPulsado = false;
        GameObject bala = Instantiate(prefabBala, posInicial.transform.position, Quaternion.identity);
        rb = bala.GetComponent<Rigidbody>();

        bala.name = "Bala";
        UI.IncNumeroBalas(); //UI
        UI.NumPotencia();

        Vector3 direccion = (cruceta.transform.position - posInicial.transform.position).normalized;
        rb.AddForce(direccion * numPotencia, ForceMode.Impulse);
    }
}

