using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveRight : MonoBehaviour
{
    public float speed = 100f;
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
        transform.Translate(Vector2.right * Time.deltaTime * speed);
        if (transform.position.x >= 2100)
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
