using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PulpoController : MonoBehaviour
{
    private Rigidbody2D pulpoRB;
    private SpriteRenderer sprite;
    private AudioSource audioSource;
    public AudioClip muelteSFX;
    public float speed = 2f;
    public float partealta;
    public float partebaja;
    private bool golpea = false;
    private int vidasPulpo = 2;
    private bool sube = true;

    // Start is called before the first frame update
    void Start()
    {
        pulpoRB = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!golpea) {
            if (pulpoRB.position.y >= partealta)
            {
                sube = false;
            }
            if (pulpoRB.position.y <= partebaja)
            {
                sube = true;
            }
            if (sube == true)
            {
                pulpoRB.velocity = Vector2.up * speed;
            }
            else
            {
                pulpoRB.velocity = Vector2.down * speed;
            } 
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) 
        {
            collision.gameObject.GetComponent<PlayerController>().QuitarVida();
            collision.gameObject.GetComponent<PlayerController1>().QuitarVida();
        }

    }
    public void QuitarVida()
    {
        vidasPulpo--;
        if (vidasPulpo < 1)
        {
            sprite.color = Color.white;
            golpea = true;
            pulpoRB.velocity = new Vector2(0, 0);
            audioSource.PlayOneShot(muelteSFX);
            gameObject.GetComponent<Animator>().Play("pulpoMuere");
            Destroy(gameObject, 0.2f);
        }
        if (vidasPulpo < 2)
        {
            sprite.color = Color.red;
            speed = 5f;
        }
    }
}
