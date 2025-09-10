using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlPowerUp : MonoBehaviour
{
    public int cantidad;
    public AudioClip recolectarSFX;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerController>().IncrementarPuntos(cantidad);
            collision.gameObject.GetComponent<PlayerController1>().IncrementarPuntos(cantidad);
            collision.GetComponent<AudioSource>().PlayOneShot(recolectarSFX);
            Destroy(gameObject);
        }
    }
}
