using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    public float speed = 200f;
    public AudioClip dañoSFX;
    public int contador = 0;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.left * Time.deltaTime * speed);
        if (transform.position.x <= -200)
        {
            Destroy(gameObject);
        }
    }
    public void OnMouseDown()
    {
        Destroy(gameObject, 0.4f);
    }
    public void OnClickPersonajeMenu()
    {
        audioSource.PlayOneShot(dañoSFX);
        contador++;
    }
}
