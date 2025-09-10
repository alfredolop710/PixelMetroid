using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CogerPowerUp1 : MonoBehaviour
{
    public GameObject flecha;
    // Start is called before the first frame update
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            flecha.transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }
}
