using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumperController : MonoBehaviour
{
    private Rigidbody2D jumperRB;
    private Animator animation;
    public float jumpForce = 7f;
    // Start is called before the first frame update
    void Start()
    {
        jumperRB = GetComponent<Rigidbody2D>();
        animation = GetComponent<Animator>();
        Invoke("Salta", 1f);
    }

    // Update is called once per frame
    void Update()
    {
        if (TocarSuelo())
        {
            animation.Play("jumperQuieto");
        }
        else
        {
            animation.Play("jumperSalta");
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerController>().QuitarVida();
            collision.gameObject.GetComponent<PlayerController1>().QuitarVida();
        }
    }
    private bool TocarSuelo()
    {
        RaycastHit2D toca = Physics2D.Raycast(transform.position + new Vector3(0, -2f, 0), Vector2.down, 0.05f);
        return toca.collider != null;
    }
    void Salta()
    {
        jumperRB.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        Invoke("Salta", Random.Range(2f, 5f));
    }
}
