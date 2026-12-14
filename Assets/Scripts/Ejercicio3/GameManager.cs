using JetBrains.Annotations;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    static public GameObject numBalasText;
    static int numBalas = 0;

    void Start()
    {
        numBalasText = GameObject.Find("NumBalasText");
    }

    static public void ResetearBalas()
    {
        numBalas = 0;
        TextMeshProUGUI texto = numBalasText.GetComponent<TextMeshProUGUI>();
        texto.text = "0";
    }

    static public void IncNumeroBalas()
    {
        numBalas++;

        TextMeshProUGUI texto = numBalasText.GetComponent<TextMeshProUGUI>();
        texto.text = numBalas.ToString();
    }

    static public void DecNumeroBalas()
    {
        numBalas--;
        TextMeshProUGUI texto = numBalasText.GetComponent<TextMeshProUGUI>();
        texto.text = numBalas.ToString();
    } 

}
