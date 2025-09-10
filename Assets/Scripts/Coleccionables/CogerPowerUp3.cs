using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CogerPowerUp3 : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.transform.position = new Vector3(83.3f, 7.2f, 0);
        }
    }
}
