using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CangrejoController : MonoBehaviour
{
    private Rigidbody2D cangrejoRB;
    private SpriteRenderer sprite;
    private AudioSource audioSource;
    public AudioClip muelteSFX;
    public LayerMask colision;
    public float speed = 2f;
    private bool izquierda = false;
    private bool golpea = false;
    private Vector2 direccion = Vector2.left;
    // Start is called before the first frame update
    void Start()
    {
        cangrejoRB = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!golpea)
        {
            cangrejoRB.velocity = direccion * speed;
        }
        
        /*if (cangrejoRB.position.x <= -3.5)
        {
            izquierda = false;
            sprite.flipX = true;
        }
        if (cangrejoRB.position.x >= 9.5)
        {
            izquierda = true;
            sprite.flipX = false;
        }
        if (izquierda == true)
        {
            cangrejoRB.velocity = Vector2.left * speed;
        }
        else
        {
            cangrejoRB.velocity = Vector2.right * speed;
        }*/
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerController>().QuitarVida();
            collision.gameObject.GetComponent<PlayerController1>().QuitarVida();
        }
        if (((1 << collision.gameObject.layer) & colision) != 0)
        {
            direccion = -direccion;
            if (izquierda)
            {
                sprite.flipX = false;
                izquierda = false;
            }
            else
            {
                sprite.flipX = true;
                izquierda = true;
            }
        }
    }
    public void QuitarVida()
    {
        golpea = true;
        cangrejoRB.velocity = new Vector2(0, 0);
        audioSource.PlayOneShot(muelteSFX);
        gameObject.GetComponent<Animator>().Play("cangrejoMuere");
        Destroy(gameObject, 0.2f);
    }
}
