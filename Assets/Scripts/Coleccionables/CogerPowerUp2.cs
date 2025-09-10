using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CogerPowerUp2 : MonoBehaviour
{
    public GameObject flecha1;
    public GameObject flecha2;
    // Start is called before the first frame update
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            flecha1.transform.rotation = Quaternion.Euler(0, 0, 0);
            flecha2.transform.rotation = Quaternion.Euler(0, 0, -90);
        }
    }
}
