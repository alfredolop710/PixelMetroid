using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.U2D;

public class BalaPlayer : MonoBehaviour
{
    public float speed = 5f;
    private Animator animacion;
    private Rigidbody2D balaRB;
    private PlayerController jugador;
    private bool derecha = true;
    private bool golpea = false;
    private Vector2 direccion = Vector2.right;
    // Start is called before the first frame update
    void Start()
    {
        animacion = GetComponent<Animator>();
        balaRB = GetComponent<Rigidbody2D>();
        jugador = FindAnyObjectByType<PlayerController>();
        derecha = jugador.sprite.flipX ? false : true;
        Destroy(gameObject, 3f);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!golpea){
            if (derecha)
            {
                balaRB.velocity = direccion * speed;
            }
            else { balaRB.velocity = -direccion * speed; } 
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Cangrejo"))
        {
            golpea = true;
            balaRB.velocity = new Vector2(0, 0);
            collision.gameObject.GetComponent<CangrejoController>().QuitarVida();
            animacion.Play("balaGolpea");
            Destroy(gameObject, 0.2f);
        }
        if (collision.gameObject.CompareTag("Pulpo"))
        {
            golpea = true;
            balaRB.velocity = new Vector2(0, 0);
            collision.gameObject.GetComponent<PulpoController>().QuitarVida();
            animacion.Play("balaGolpea");
            Destroy(gameObject, 0.2f);
        }
        
        if (collision.gameObject.CompareTag("Boss"))
        {
            golpea = true;
            balaRB.velocity = new Vector2(0, 0);
            collision.gameObject.GetComponent<BossController>().QuitarVida();
            animacion.Play("balaGolpea");
            Destroy(gameObject, 0.2f);
        }
        if (collision.gameObject.CompareTag("Suelo"))
        {
            golpea = true;
            balaRB.velocity = new Vector2(0, 0);
            animacion.Play("balaGolpea");
            Destroy(gameObject, 0.2f);
        }
    }
    
}
