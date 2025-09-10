using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

public class BalaBoss : MonoBehaviour
{
    public float speed = 5f;
    private Animator animacion;
    private Rigidbody2D balaRB;
    private bool golpea = false;
    // Start is called before the first frame update
    void Start()
    {
        animacion = GetComponent<Animator>();
        balaRB = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!golpea)
        {
            balaRB.velocity = Vector2.left * speed;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            golpea = true;
            collision.gameObject.GetComponent<PlayerController>().QuitarVida();
            balaRB.velocity = new Vector2(0, 0);
            animacion.Play("balaGolpea");
            Destroy(gameObject, 0.2f);
        }
        if (collision.gameObject.CompareTag("Suelo"))
        {
            golpea= true;
            balaRB.velocity = new Vector2(0, 0);
            animacion.Play("balaGolpea");
            Destroy(gameObject, 0.2f);
        }
    }
    
}
