using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CogerPowerUp4 : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.transform.position = new Vector3(79.7f, -21.9f, 0);
        }
    }
}
