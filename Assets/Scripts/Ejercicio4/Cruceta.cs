using UnityEngine;

public class Cruceta : MonoBehaviour
{
    GameObject cruceta;
    void Start()
    {
        cruceta = GameObject.Find("Cruceta");
    }

    void Update()
    {
        if ((Input.GetKey("a")) && (cruceta.transform.position.x > -7))
        {
            cruceta.transform.position = new Vector3(cruceta.transform.position.x - .1f, cruceta.transform.position.y, cruceta.transform.position.z);
        }
       
        if ((Input.GetKey("d")) && (cruceta.transform.position.x < 7))
        {
            cruceta.transform.position = new Vector3(cruceta.transform.position.x + .1f, cruceta.transform.position.y, cruceta.transform.position.z);
        }           
            
        if ((Input.GetKey("s")) && (cruceta.transform.position.y > 1))
        {
            cruceta.transform.position = new Vector3(cruceta.transform.position.x, cruceta.transform.position.y - .1f, cruceta.transform.position.z);
        }
            
        if ((Input.GetKey("w")) && (cruceta.transform.position.y < 7))
        {
            cruceta.transform.position = new Vector3(cruceta.transform.position.x, cruceta.transform.position.y + .1f, cruceta.transform.position.z);
        }     
    }
}
