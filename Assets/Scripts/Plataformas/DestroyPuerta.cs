using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DestroyPuerta : MonoBehaviour
{
    public GameObject puerta;
    public GameObject flecha1;
    public GameObject flecha2;
    public AudioClip puertaSFX;
    private AudioSource audioSource;
    private SpriteRenderer spriteRenderer;
    // Start is called before the first frame update
    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("PowerUp"))
        {
            audioSource.PlayOneShot(puertaSFX);
            Destroy(puerta);
            flecha1.transform.rotation = Quaternion.Euler(0, 0, -90);
            flecha2.transform.rotation = Quaternion.Euler(0, 0, 0);
            
        }

    }
}
