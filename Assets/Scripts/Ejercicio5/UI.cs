using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI : MonoBehaviour
{
    static public GameObject numBalasText, numAciertosText, potenciaText, dispararBoton, potenciaSlider;
    static int numBalas = 0;
    static int numAciertos = 0;

    void Start()
    {
        numBalasText = GameObject.Find("NumBalasText");
        numAciertosText = GameObject.Find("NumAciertosText");
        potenciaText = GameObject.Find("PotenciaText");
        dispararBoton = GameObject.Find("DispararBoton");
        potenciaSlider = GameObject.Find("PotenciaSlider");

    }

    static public void IncNumeroBalas()
    {
        numBalas++;

        TextMeshProUGUI balas = numBalasText.GetComponent<TextMeshProUGUI>();
        balas.text = "Balas: " + numBalas.ToString();
    }

    static public void IncNumAciertos() //nuevo
    {
        numAciertos++;
        TextMeshProUGUI aciertos = numAciertosText.GetComponent<TextMeshProUGUI>();
        aciertos.text = "Aciertos: " + numAciertos.ToString();
    }

    static public void NumPotencia() //nuevo
    {
        TextMeshProUGUI potencia = potenciaText.GetComponent<TextMeshProUGUI>();
        potencia.text = "Potencia: " + Mathf.Round(BotonPotencia.numPotencia).ToString(); //Mathf.Round para que no salgan los decimales

        Slider slider = potenciaSlider.GetComponent<Slider>();
        slider.value = BotonPotencia.numPotencia;
    }
}
