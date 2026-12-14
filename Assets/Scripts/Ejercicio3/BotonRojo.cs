using UnityEngine;

public class BotonRojo : MonoBehaviour
{
    GameObject[] balas;

    void OnMouseDown()
    {
        GameObject[] balas = GameObject.FindGameObjectsWithTag("Bala");

        foreach (GameObject bala in balas)
        {
            Destroy(bala);
        }

        GameManager.ResetearBalas();
    }
}
