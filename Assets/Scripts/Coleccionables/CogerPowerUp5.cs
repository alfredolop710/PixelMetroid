using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CogerPowerUp5 : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.transform.position = new Vector3(120.5f, -21.9f, 0);
        }
    }
}
